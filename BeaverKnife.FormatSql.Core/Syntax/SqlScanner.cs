namespace BeaverKnife.FormatSql.Core.Syntax;

using System.Buffers;
using System.Collections.Frozen;
using System.Globalization;

using BeaverKnife.FormatSql.Core.Diagnostics;
using BeaverKnife.FormatSql.Core.Options;

public sealed class SqlScanner
{
    private const int CancellationInterval = 1024;

    private const int AverageTokenLength = 4;

    private const int MaxOperatorLength = 5;

    private const string SingleOperators = "+-*/%=<>&|^~!:.@";

    private static readonly FrozenSet<string>.AlternateLookup<ReadOnlySpan<char>> Operators = FrozenSet.Create(
        StringComparer.Ordinal,
        "<<<->",
        "<->>>",
        "<<->",
        "<->>",
        "!~~*",
        "->>",
        "<=>",
        "<->",
        "<#>",
        "<+>",
        "<~>",
        "<%>",
        "<@>",
        "<<=",
        ">>=",
        "<<|",
        "|>>",
        "&<|",
        "|&>",
        "<<%",
        "%>>",
        "||=",
        "!~*",
        "!~~",
        "~~*",
        "<>",
        "!=",
        "<=",
        ">=",
        "==",
        "!<",
        "!>",
        "^=",
        "~=",
        "+=",
        "-=",
        "*=",
        "/=",
        "%=",
        "&=",
        "|=",
        ":=",
        "=>",
        "::",
        "->",
        "||",
        "&&",
        "<<",
        ">>",
        "<@",
        "@>",
        "&<",
        "&>",
        "<^",
        ">^",
        "<%",
        "%>",
        "!~",
        "~*",
        "~~").GetAlternateLookup<ReadOnlySpan<char>>();

    private static readonly SearchValues<char> OperatorParts = SearchValues.Create("<>=!|&+-*/%^~:@#");

    private readonly string source;

    private readonly DirectiveSyntax directiveSyntax;

    private readonly bool escapesQuotes;

    private SqlToken[] tokens;

    private int count;

    private int depth;

    private int statementStart;

    private bool isBeforeData;

    private bool continuesSampleValue;

    private int? escapedQuote;

    private Diagnostic? diagnostic;

    private SqlScanner(string source, DirectiveSyntax directiveSyntax, bool escapesQuotes)
    {
        this.source = source;
        this.directiveSyntax = directiveSyntax;
        this.escapesQuotes = escapesQuotes;
        tokens = new SqlToken[(source.Length / AverageTokenLength) + 1];
    }

    public static SqlScanResult Scan(string source, DirectiveSyntax directiveSyntax, CancellationToken cancellationToken)
    {
        var scanner = new SqlScanner(source, directiveSyntax, false);
        var standard = scanner.Scan(cancellationToken);
        if (scanner.escapedQuote is not { } offset)
        {
            return standard;
        }

        var escaped = new SqlScanner(source, directiveSyntax, true).Scan(cancellationToken);
        if ((standard.Diagnostic is null) && (escaped.Diagnostic is null))
        {
            return standard with { Diagnostic = SyntaxDiagnostic.Create(source, DiagnosticCodes.UnsupportedInput, "A backslash before a quote can be an escape or a part of the text.", offset) };
        }

        return (standard.Diagnostic is null) || (standard.Diagnostic.Offset > escaped.Diagnostic?.Offset) ? standard : escaped;
    }

    public static bool IsWord(string text) => (text.Length > 0) && IsNameStart(text[0]) && text.All(IsNamePart);

    private SqlScanResult Scan(CancellationToken cancellationToken)
    {
        var position = 0;
        while (true)
        {
            if ((count % CancellationInterval) == 0)
            {
                cancellationToken.ThrowIfCancellationRequested();
            }

            var start = SkipSpace(position, out var lineBreaks);
            var isData = isBeforeData && (lineBreaks > 0);
            if (isData)
            {
                start = SkipLineBreak(FindLineEnd(position));
                lineBreaks = 1;
            }

            if (start == source.Length)
            {
                break;
            }

            var hasSpace = start > position;
            var end = isData ? ToolLineReader.FindDataEnd(source, start) : ReadToolLine(start, lineBreaks);
            var kind = SqlTokenKind.ToolLine;
            if (end == start)
            {
                (kind, end) = Read(start, hasSpace);
            }

            if (diagnostic is not null)
            {
                break;
            }

            Add(new SqlToken(kind, new TextRange(start, end - start)) { LineBreaks = lineBreaks, HasLeadingSpace = hasSpace });
            Track();
            position = end;
        }

        return new SqlScanResult(tokens.AsMemory(0, count), diagnostic);
    }

    private int ReadToolLine(int start, int lineBreaks) =>
        (depth == 0) && ((lineBreaks > 0) || (count == 0)) ? ToolLineReader.Read(source, start, tokens.AsSpan(0, count)) : start;

    private void Add(SqlToken token)
    {
        var directive = FindDirective(token);
        var isValue = false;
        var isAfterValue = false;
        var isContinued = false;
        if (directive != DirectiveKind.None)
        {
            continuesSampleValue = false;
        }
        else if (token.HasLeadingSpace)
        {
            isAfterValue = continuesSampleValue
                ? token.Kind is not (SqlTokenKind.Comma or SqlTokenKind.OpenParenthesis or SqlTokenKind.CloseParenthesis)
                : (token.Kind == SqlTokenKind.Semicolon) && IsBehindSeparateValue();
            continuesSampleValue = false;
        }
        else if (token.Kind is SqlTokenKind.Comma or SqlTokenKind.Semicolon or SqlTokenKind.OpenParenthesis or SqlTokenKind.CloseParenthesis)
        {
            continuesSampleValue = false;
        }
        else if (continuesSampleValue)
        {
            isValue = true;
            isContinued = true;
        }
        else if (IsBehindBind())
        {
            isValue = true;
            continuesSampleValue = (token.Kind != SqlTokenKind.StringLiteral) || (source[token.Range.Offset] == '$');
        }

        if (count == tokens.Length)
        {
            Array.Resize(ref tokens, tokens.Length * 2);
        }

        var added = token with
        {
            Keyword = FindKeyword(token, isContinued),
            Directive = directive,
            IsSampleValue = isValue,
            IsAfterSampleValue = isAfterValue
        };
        tokens[count] = added with { ExpectsOperand = OperandPosition.IsNext(source, tokens.AsSpan(0, count), added) };
        count++;
    }

    private bool IsBehindSeparateValue()
    {
        var index = count - 1;
        while ((index > 0) && !tokens[index].HasLeadingSpace && IsJoinedValue(tokens[index - 1], tokens[index]))
        {
            index--;
        }

        return (index > 0) && tokens[index].HasLeadingSpace && IsValue(tokens[index].Kind) && (tokens[index - 1].Kind == SqlTokenKind.BlockComment) && DirectiveReader.IsParameter(GetText(tokens[index - 1]), directiveSyntax);
    }

    private static bool IsValue(SqlTokenKind kind) => kind is SqlTokenKind.Word or SqlTokenKind.Name or SqlTokenKind.Variable or SqlTokenKind.Number or SqlTokenKind.Operator;

    private bool IsJoinedValue(SqlToken previous, SqlToken token) =>
        ((previous.Kind == SqlTokenKind.Operator) || (token.Kind == SqlTokenKind.Operator)) && IsValuePart(previous) && IsValuePart(token);

    private bool IsValuePart(SqlToken token) =>
        IsValue(token.Kind) && (token.Keyword is SqlKeyword.None or SqlKeyword.Null or SqlKeyword.Time or SqlKeyword.Timestamp) && !SqlTokens.IsComparison(source, token);

    private bool IsBehindBind()
    {
        if (count == 0)
        {
            return false;
        }

        var token = tokens[count - 1];
        return (token.Kind == SqlTokenKind.BlockComment) && (token.Directive == DirectiveKind.None);
    }

    private SqlKeyword FindKeyword(SqlToken token, bool isContinued)
    {
        if (SqlTokens.IsPeriod(source, token) && (count > 0))
        {
            tokens[count - 1] = tokens[count - 1] with { Keyword = SqlKeyword.None };
        }

        return isContinued || (token.Kind != SqlTokenKind.Word) || ((count > 0) && SqlTokens.IsPeriod(source, tokens[count - 1])) ? SqlKeyword.None : SqlKeywords.Find(GetText(token));
    }

    private DirectiveKind FindDirective(SqlToken token) =>
        token.Kind == SqlTokenKind.BlockComment ? DirectiveReader.Read(GetText(token), directiveSyntax) : DirectiveKind.None;

    private ReadOnlySpan<char> GetText(SqlToken token) => source.AsSpan(token.Range.Offset, token.Range.Length);

    private void Track()
    {
        var token = tokens[count - 1];
        isBeforeData &= token.IsComment;
        switch (token.Kind)
        {
            case SqlTokenKind.OpenParenthesis:
                depth++;
                break;
            case SqlTokenKind.CloseParenthesis:
                depth = Math.Max(depth - 1, 0);
                break;
            case SqlTokenKind.Semicolon or SqlTokenKind.ToolLine:
                isBeforeData = (token.Kind == SqlTokenKind.Semicolon) && (depth == 0) && ToolLineReader.IsBeforeData(tokens.AsSpan(statementStart, count - statementStart));
                tokens[count - 1] = token with { IsBeforeData = isBeforeData };
                statementStart = count;
                break;
            case SqlTokenKind.ExcludedRange when (depth == 0) && SqlTokens.EndsStatement(source, token):
                statementStart = count;
                break;
        }
    }

    private int SkipSpace(int index, out int lineBreaks)
    {
        lineBreaks = 0;
        while (index < source.Length)
        {
            var c = source[index];
            if (c is '\r' or '\n')
            {
                lineBreaks++;
                index = SkipLineBreak(index);
            }
            else if (c is ' ' or '\t')
            {
                index++;
            }
            else
            {
                break;
            }
        }

        return index;
    }

    private int SkipLineBreak(int index) => (source[index] == '\r') && (CharAt(index + 1) == '\n') ? index + 2 : index + 1;

    private (SqlTokenKind Kind, int End) Read(int start, bool hasSpace)
    {
        var c = source[start];
        var next = CharAt(start + 1);
        switch (c)
        {
            case ',':
                return (SqlTokenKind.Comma, start + 1);
            case ';':
                return (SqlTokenKind.Semicolon, start + 1);
            case '(':
                return (SqlTokenKind.OpenParenthesis, start + 1);
            case ')':
                return (SqlTokenKind.CloseParenthesis, start + 1);
            case '-' when next == '-':
                return ReadComment(SqlTokenKind.LineComment, start, FindLineEnd(start));
            case '/' when next == '*':
                return ReadComment(SqlTokenKind.BlockComment, start, ReadBlockComment(start));
            case '\'':
                return (SqlTokenKind.StringLiteral, ReadQuoted(start, start, escapesQuotes));
            case '"':
                return (SqlTokenKind.Name, ReadQuoted(start, start, escapesQuotes));
            case '`':
                return (SqlTokenKind.Name, ReadName(start, '`'));
            case '[':
                return (SqlTokenKind.Name, IsSubscriptStart(next, hasSpace) && IsSubscript(start, out var close) ? close : ReadName(start, ']'));
            case '#':
                return (SqlTokenKind.Name, ReadTemporaryName(start));
            case '$':
                return ReadDollar(start);
            case '?':
                return (SqlTokenKind.Variable, SkipDigits(start + 1));
            case '@' or ':' when IsNamedVariable(start, out var end):
                return (SqlTokenKind.Variable, end);
            case '%' when IsPlaceholder(start, out var end):
                return (SqlTokenKind.Variable, end);
            case '.' when Char.IsAsciiDigit(next) && IsNumberStart(start, hasSpace):
                return (SqlTokenKind.Number, ReadNumber(start));
            default:
                if (Char.IsAsciiDigit(c))
                {
                    return ReadNumberOrName(start);
                }

                return IsNameStart(c) ? ReadWord(start) : (SqlTokenKind.Operator, ReadOperator(start));
        }
    }

    private (SqlTokenKind Kind, int End) ReadComment(SqlTokenKind kind, int start, int end) =>
        FormatterMarker.IsOff(source.AsSpan(start, end - start)) ? (SqlTokenKind.ExcludedRange, FormatterMarker.FindEnd(source, end)) : (kind, end);

    private int FindLineEnd(int start)
    {
        var length = source.AsSpan(start).IndexOfAny('\r', '\n');
        return length < 0 ? source.Length : start + length;
    }

    private int ReadBlockComment(int start)
    {
        var body = source.AsSpan(start + 2);
        var length = body.IndexOf("*/");
        if (length < 0)
        {
            return Fail(DiagnosticCodes.InvalidStructure, "The comment is not closed.", start);
        }

        var nested = body[..(length + 1)].IndexOf("/*");
        return nested < 0 ? start + length + 4 : Fail(DiagnosticCodes.UnsupportedInput, "'/*' in a comment can start a nested comment.", start + 2 + nested);
    }

    private (SqlTokenKind Kind, int End) ReadWord(int start)
    {
        var end = SkipName(start);
        if (CharAt(end) != '\'')
        {
            return (SqlTokenKind.Word, end);
        }

        return source.AsSpan(start, end - start) switch
        {
            "E" or "e" => (SqlTokenKind.StringLiteral, ReadQuoted(start, end, true)),
            "N" or "n" or "B" or "b" or "X" or "x" => (SqlTokenKind.StringLiteral, ReadQuoted(start, end, escapesQuotes)),
            "Q" or "q" or "NQ" or "Nq" or "nQ" or "nq" when CharAt(end + 1) is not (' ' or '\t' or '\r' or '\n') => (SqlTokenKind.StringLiteral, ReadAlternativeQuoted(start, end)),
            _ => (SqlTokenKind.Word, end)
        };
    }

    private int ReadQuoted(int start, int open, bool escapes)
    {
        if (IsEscapeCharacter(open))
        {
            return open + 3;
        }

        var quote = source[open];
        var index = open + 1;
        while (true)
        {
            var offset = source.AsSpan(index).IndexOfAny(quote, '\\');
            if (offset < 0)
            {
                return Fail(DiagnosticCodes.InvalidStructure, quote == '\'' ? "The string is not closed." : "The quoted name is not closed.", start);
            }

            index += offset;
            var next = CharAt(index + 1);
            if (source[index] == quote)
            {
                if (next != quote)
                {
                    return index + 1;
                }

                index += 2;
            }
            else if ((next == quote) && !escapes)
            {
                escapedQuote ??= index;
                index++;
            }
            else
            {
                index = Math.Min(index + 2, source.Length);
            }
        }
    }

    private int ReadAlternativeQuoted(int start, int open)
    {
        var delimiter = CharAt(open + 1) switch
        {
            '[' => ']',
            '{' => '}',
            '(' => ')',
            '<' => '>',
            var c => c
        };
        var body = Math.Min(open + 2, source.Length);
        var length = source.AsSpan(body).IndexOf([delimiter, '\'']);
        return length < 0 ? Fail(DiagnosticCodes.InvalidStructure, "The string is not closed.", start) : body + length + 2;
    }

    private bool IsEscapeCharacter(int open) =>
        (CharAt(open + 1) == '\\') && (CharAt(open + 2) == '\'') && (CharAt(open + 3) != '\'') && (count > 0) && (tokens[count - 1].Keyword == SqlKeyword.Escape);

    private int ReadName(int start, char close)
    {
        var index = start + 1;
        while (true)
        {
            var offset = source.AsSpan(index).IndexOf(close);
            if (offset < 0)
            {
                return Fail(DiagnosticCodes.InvalidStructure, "The quoted name is not closed.", start);
            }

            index += offset + 1;
            if (CharAt(index) != close)
            {
                return index;
            }

            index++;
        }
    }

    private bool IsSubscriptStart(char next, bool hasSpace) =>
        (next == '[') || (!hasSpace && (count > 0) && (tokens[count - 1].Kind is SqlTokenKind.Word or SqlTokenKind.Name or SqlTokenKind.Variable or SqlTokenKind.CloseParenthesis));

    private bool IsSubscript(int start, out int end)
    {
        var level = 0;
        end = start;
        while (end < source.Length)
        {
            var c = source[end];
            end++;
            if (c is '\'' or '"')
            {
                var offset = source.AsSpan(end).IndexOf(c);
                if (offset < 0)
                {
                    return false;
                }

                end += offset + 1;
            }
            else if (c == '[')
            {
                level++;
            }
            else if ((c == ']') && (--level == 0))
            {
                return true;
            }
        }

        return false;
    }

    private int ReadTemporaryName(int start)
    {
        var next = CharAt(start + 1);
        if (next == '{')
        {
            return FailCharacter(start);
        }

        var name = next == '#' ? start + 2 : start + 1;
        var end = SkipName(name);
        if ((end > name) && (source[name] != '#') && (IsQualifier(end) || TablePosition.IsNext(source, tokens.AsSpan(0, count))))
        {
            return end;
        }

        return Fail(DiagnosticCodes.UnsupportedInput, "'#' can start a comment or a temporary table name.", start);
    }

    private bool IsQualifier(int end) =>
        (CharAt(end) == '.') && (IsNameStart(CharAt(end + 1)) || (CharAt(end + 1) is '[' or '"' or '*'));

    private (SqlTokenKind Kind, int End) ReadDollar(int start)
    {
        var next = CharAt(start + 1);
        if (Char.IsAsciiDigit(next))
        {
            return (SqlTokenKind.Variable, SkipDigits(start + 1));
        }

        if (IsCommandVariable(start, out var variableEnd))
        {
            return (SqlTokenKind.Variable, variableEnd);
        }

        var tagEnd = start + 1;
        while (IsTagPart(CharAt(tagEnd)))
        {
            tagEnd++;
        }

        if (CharAt(tagEnd) == '$')
        {
            var tag = source.AsSpan(start, tagEnd - start + 1);
            var length = source.AsSpan(tagEnd + 1).IndexOf(tag);
            return (SqlTokenKind.StringLiteral, length < 0 ? Fail(DiagnosticCodes.InvalidStructure, "The string is not closed.", start) : tagEnd + 1 + length + tag.Length);
        }

        return (SqlTokenKind.Variable, IsNameStart(next) ? SkipName(start + 1) : FailCharacter(start));
    }

    private bool IsNamedVariable(int start, out int end)
    {
        var name = (source[start] == '@') && (CharAt(start + 1) == '@') ? start + 2 : start + 1;
        end = SkipName(name);
        return (end > name) && (source[start] == '@' ? source[name] != '@' : IsTagPart(source[name]));
    }

    private bool IsCommandVariable(int start, out int end)
    {
        end = start + 2;
        if (CharAt(start + 1) != '(')
        {
            return false;
        }

        while (IsTagPart(CharAt(end)) || (CharAt(end) is '.' or '-'))
        {
            end++;
        }

        end++;
        return (end > start + 3) && (CharAt(end - 1) == ')');
    }

    private bool IsPlaceholder(int start, out int end)
    {
        var letter = IsCommandVariable(start, out var close) ? close : start + 1;
        end = letter + 1;
        return (CharAt(letter) is 'b' or 'd' or 'f' or 'i' or 's' or 't') && IsNameEnd(end) && (CharAt(end) != '\'') && ((start == 0) || (source[start - 1] != '%'));
    }

    private bool IsNumberStart(int start, bool hasSpace) =>
        hasSpace || (count == 0) || tokens[count - 1].Kind switch
        {
            SqlTokenKind.Operator => source[start - 1] != '.',
            SqlTokenKind.Comma or SqlTokenKind.Semicolon or SqlTokenKind.OpenParenthesis or SqlTokenKind.BlockComment => true,
            _ => false
        };

    private (SqlTokenKind Kind, int End) ReadNumberOrName(int start)
    {
        var end = ReadNumber(start);
        if (!IsNameStart(CharAt(end)) || source.AsSpan(start, end - start).ContainsAny('.', '+', '-'))
        {
            return (SqlTokenKind.Number, end);
        }

        var nameEnd = SkipName(end);
        return SqlKeywords.Find(source.AsSpan(end, nameEnd - end)) == SqlKeyword.None ? (SqlTokenKind.Word, nameEnd) : (SqlTokenKind.Number, end);
    }

    private int ReadNumber(int start)
    {
        if (IsRadixPrefix(start))
        {
            return SkipName(start + 1);
        }

        var index = SkipDigits(start);
        if ((CharAt(index) == '.') && (CharAt(index + 1) != '.'))
        {
            index = SkipDigits(index + 1);
        }

        if (CharAt(index) is 'e' or 'E')
        {
            var exponent = CharAt(index + 1) is '+' or '-' ? index + 2 : index + 1;
            index = Char.IsAsciiDigit(CharAt(exponent)) ? SkipDigits(exponent) : index;
        }

        return (CharAt(index) is 'f' or 'F' or 'd' or 'D') && IsNameEnd(index + 1) ? index + 1 : index;
    }

    private bool IsRadixPrefix(int start)
    {
        var digit = CharAt(start + 2);
        return (source[start] == '0') && CharAt(start + 1) switch
        {
            'x' or 'X' => Char.IsAsciiHexDigit(digit) || (digit == '_') || IsNameEnd(start + 2),
            'b' or 'B' or 'o' or 'O' => Char.IsAsciiDigit(digit) || (digit == '_'),
            _ => false
        };
    }

    private int ReadOperator(int start)
    {
        var length = 1;
        while ((length < MaxOperatorLength) && OperatorParts.Contains(CharAt(start + length)))
        {
            length++;
        }

        for (; length > 1; length--)
        {
            var end = start + length;
            if (Operators.Contains(source.AsSpan(start, length)) && !IsVariable(end - 1))
            {
                return end;
            }
        }

        return SingleOperators.Contains(source[start], StringComparison.Ordinal) ? start + 1 : FailCharacter(start);
    }

    private bool IsVariable(int start) => source[start] switch
    {
        '@' => IsNamePart(CharAt(start + 1)),
        '%' => (CharAt(start + 1) == '(') && IsPlaceholder(start, out _),
        _ => false
    };

    private int SkipName(int index)
    {
        while (IsNamePart(CharAt(index)) && !IsCommandVariable(index))
        {
            index++;
        }

        return index;
    }

    private bool IsCommandVariable(int index) => (source[index] == '$') && IsCommandVariable(index, out _);

    private bool IsNameEnd(int index) => SkipName(index) == index;

    private int SkipDigits(int index)
    {
        while (Char.IsAsciiDigit(CharAt(index)) || ((CharAt(index) == '_') && Char.IsAsciiDigit(CharAt(index + 1))))
        {
            index++;
        }

        return index;
    }

    private char CharAt(int index) => index < source.Length ? source[index] : '\0';

    private int FailCharacter(int offset)
    {
        var c = source[offset];
        var name = Char.IsControl(c) ? String.Format(CultureInfo.InvariantCulture, "U+{0:X4}", (int)c) : $"'{c}'";
        return Fail(DiagnosticCodes.InvalidStructure, $"Unexpected character {name}.", offset);
    }

    private int Fail(string code, string message, int offset)
    {
        diagnostic = SyntaxDiagnostic.Create(source, code, message, offset);
        return source.Length;
    }

    private static bool IsNameStart(char c) => Char.IsAsciiLetter(c) || (c is '_' or >= '\u0080');

    private static bool IsNamePart(char c) => IsNameStart(c) || Char.IsAsciiDigit(c) || (c is '$' or '#' or '@');

    private static bool IsTagPart(char c) => IsNameStart(c) || Char.IsAsciiDigit(c);
}
