namespace BeaverKnife.FormatSql.Core.Formatting;

using BeaverKnife.FormatSql.Core.Options;
using BeaverKnife.FormatSql.Core.Syntax;

internal readonly ref struct OutputVerifier
{
    private const string Spaces = " \t";

    private readonly string source;

    private readonly string output;

    private readonly ReadOnlySpan<SqlToken> tokens;

    private readonly ReadOnlySpan<SqlToken> outputTokens;

    private readonly ReadOnlySpan<SqlTokenRoles> roles;

    private readonly TokenSpacing spacing;

    private readonly FormatterOptions options;

    private OutputVerifier(string source, string output, ReadOnlySpan<SqlToken> tokens, ReadOnlySpan<SqlToken> outputTokens, ReadOnlySpan<SqlTokenRoles> roles, FormatterOptions options)
    {
        this.source = source;
        this.output = output;
        this.tokens = tokens;
        this.outputTokens = outputTokens;
        this.roles = roles;
        this.options = options;
        spacing = new TokenSpacing(source, tokens, roles);
    }

    public static bool IsValid(string source, ReadOnlySpan<SqlToken> tokens, ScriptLayout layout, IReadOnlyList<TextEdit> edits, FormatterOptions options, CancellationToken cancellationToken)
    {
        if (!TextEdits.IsValid(source, edits))
        {
            return false;
        }

        if (edits.Count == 0)
        {
            return true;
        }

        var output = TextEdits.Apply(source, edits);
        var scan = SqlScanner.Scan(output, options.DirectiveSyntax, cancellationToken);
        return (scan.Diagnostic is null) &&
            (scan.Tokens.Length == tokens.Length) &&
            new OutputVerifier(source, output, tokens, scan.Tokens.Span, layout.Roles, options).IsValid(layout.KeptStatements);
    }

    private bool IsValid(IEnumerable<SqlStatement> keptStatements)
    {
        for (var i = 0; i < tokens.Length; i++)
        {
            if (!IsSameToken(i) || ((i > 0) && !IsSameGap(i)))
            {
                return false;
            }
        }

        foreach (var statement in keptStatements)
        {
            if (!AreEqual(GetText(source, tokens, statement), GetText(output, outputTokens, statement), options.EndOfLine is not null, false))
            {
                return false;
            }
        }

        return true;
    }

    private bool IsSameToken(int index)
    {
        var before = tokens[index];
        var after = outputTokens[index];
        if ((before.Kind != after.Kind) || (before.IsSampleValue != after.IsSampleValue) || (before.IsAfterSampleValue != after.IsAfterSampleValue))
        {
            return false;
        }

        var beforeText = source.AsSpan(before.Range.Offset, before.Range.Length);
        var afterText = output.AsSpan(after.Range.Offset, after.Range.Length);
        if (WordCase.Get(roles[index], options) != LetterCase.Preserve)
        {
            return beforeText.Equals(afterText, StringComparison.OrdinalIgnoreCase);
        }

        return (before.Kind == SqlTokenKind.BlockComment) && !SqlTokens.HasMultilineText(source, before)
            ? AreEqual(beforeText, afterText, options.EndOfLine is not null, options.IndentComments)
            : beforeText.SequenceEqual(afterText);
    }

    private bool IsSameGap(int index)
    {
        var before = tokens[index];
        var after = outputTokens[index];
        if (before.HasLeadingSpace != after.HasLeadingSpace)
        {
            return after.HasLeadingSpace ? CanSeparate(index) : CanJoin(index);
        }

        return !spacing.EndsLine(index - 1) || (after.LineBreaks > 0);
    }

    private bool CanSeparate(int index)
    {
        var token = tokens[index];
        var previous = tokens[index - 1];
        if (previous.Directive != DirectiveKind.None)
        {
            return token.IsComment || ((outputTokens[index].LineBreaks > 0) && !IsPrefix(previous, token));
        }

        return token.IsComment ||
            (token.Kind == SqlTokenKind.Comma) ||
            (previous.Kind is SqlTokenKind.Comma or SqlTokenKind.Semicolon or SqlTokenKind.CloseParenthesis or SqlTokenKind.Number or SqlTokenKind.Variable) ||
            (!previous.IsComment && (roles[index].HasFlag(SqlTokenRoles.Keyword) || roles[index - 1].HasFlag(SqlTokenRoles.Keyword) || spacing.HasSpace(index))) ||
            ((outputTokens[index].LineBreaks > 0) && (IsGroupEdge(previous, token) || ((token.Kind == SqlTokenKind.OpenParenthesis) && SqlTokens.IsQuery(tokens, index))));
    }

    private bool IsPrefix(SqlToken previous, SqlToken token) =>
        (options.DirectiveSyntax == DirectiveSyntax.S2Dao) && (previous.Directive is DirectiveKind.Open or DirectiveKind.Middle) && (token.Kind == SqlTokenKind.Comma);

    private static bool IsGroupEdge(SqlToken previous, SqlToken next) =>
        (previous.Kind == SqlTokenKind.OpenParenthesis) ||
        (next.Kind == SqlTokenKind.CloseParenthesis) ||
        ((next.Kind == SqlTokenKind.OpenParenthesis) && ((previous.Kind == SqlTokenKind.Operator) || (previous.Keyword is SqlKeyword.All or SqlKeyword.Any or SqlKeyword.Some)));

    private bool CanJoin(int index) =>
        ((tokens[index].Kind == SqlTokenKind.Comma) && (tokens[index - 1].Directive == DirectiveKind.None)) ||
        (tokens[index].Kind is SqlTokenKind.Semicolon or SqlTokenKind.CloseParenthesis) ||
        (tokens[index - 1].Kind == SqlTokenKind.OpenParenthesis);

    private static ReadOnlySpan<char> GetText(string text, ReadOnlySpan<SqlToken> tokens, SqlStatement statement) =>
        text.AsSpan(tokens[statement.BodyStart].Range.Offset, tokens[statement.End - 1].Range.End - tokens[statement.BodyStart].Range.Offset);

    private static bool AreEqual(ReadOnlySpan<char> x, ReadOnlySpan<char> y, bool ignoresLineBreaks, bool ignoresIndent)
    {
        if (x.SequenceEqual(y))
        {
            return true;
        }

        while (true)
        {
            var i = x.IndexOfAny('\r', '\n');
            if ((i < 0) || (i >= y.Length) || !x[..i].SequenceEqual(y[..i]))
            {
                return x.SequenceEqual(y);
            }

            var xLength = GetLineBreakLength(x, i);
            var yLength = GetLineBreakLength(y, i);
            if ((yLength == 0) || (!ignoresLineBreaks && !x.Slice(i, xLength).SequenceEqual(y.Slice(i, yLength))))
            {
                return false;
            }

            x = ignoresIndent ? x[(i + xLength)..].TrimStart(Spaces) : x[(i + xLength)..];
            y = ignoresIndent ? y[(i + yLength)..].TrimStart(Spaces) : y[(i + yLength)..];
        }
    }

    private static int GetLineBreakLength(ReadOnlySpan<char> text, int index)
    {
        if (text[index] is not ('\r' or '\n'))
        {
            return 0;
        }

        return (text[index] == '\r') && (index + 1 < text.Length) && (text[index + 1] == '\n') ? 2 : 1;
    }
}
