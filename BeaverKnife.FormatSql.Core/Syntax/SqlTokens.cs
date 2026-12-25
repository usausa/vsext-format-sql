namespace BeaverKnife.FormatSql.Core.Syntax;

internal static class SqlTokens
{
    public static int FindCode(ReadOnlySpan<SqlToken> tokens, int start)
    {
        var index = start;
        while ((index < tokens.Length) && tokens[index].IsComment)
        {
            index++;
        }

        return index;
    }

    public static int SkipComments(ReadOnlySpan<SqlToken> tokens, int start)
    {
        var index = start;
        while ((index < tokens.Length) && tokens[index].IsComment && (tokens[index].Directive == DirectiveKind.None))
        {
            index++;
        }

        return index;
    }

    public static int FindNext(SqlNesting nesting, ReadOnlySpan<SqlToken> tokens, int index) =>
        index < tokens.Length ? FindCode(tokens, nesting.GetNext(index)) : tokens.Length;

    public static int SkipSampleValues(SqlNesting nesting, ReadOnlySpan<SqlToken> tokens, int start)
    {
        var index = start;
        while ((index < tokens.Length) && tokens[index].IsSampleValue)
        {
            index = FindNext(nesting, tokens, index);
        }

        return index;
    }

    public static bool IsContinuedValue(ReadOnlySpan<SqlToken> tokens, int index) => tokens[index].IsSampleValue && tokens[index - 1].IsSampleValue;

    public static int FindLastCode(ReadOnlySpan<SqlToken> tokens)
    {
        var index = tokens.Length - 1;
        while ((index >= 0) && tokens[index].IsComment)
        {
            index--;
        }

        return index;
    }

    public static SqlKeyword GetKeyword(ReadOnlySpan<SqlToken> tokens, int index) => (uint)index < (uint)tokens.Length ? tokens[index].Keyword : SqlKeyword.None;

    public static bool HasManyItems(SqlNesting nesting, ReadOnlySpan<SqlToken> tokens, int start) =>
        FindCode(tokens, FindComma(nesting, tokens, start) + 1) < tokens.Length;

    public static int FindComma(SqlNesting nesting, ReadOnlySpan<SqlToken> tokens, int start)
    {
        var index = start;
        while ((index < tokens.Length) && (tokens[index].Kind != SqlTokenKind.Comma))
        {
            index = nesting.GetNext(index);
        }

        return index;
    }

    public static bool HasDirective(ReadOnlySpan<SqlToken> tokens)
    {
        foreach (var token in tokens)
        {
            if (token.Directive != DirectiveKind.None)
            {
                return true;
            }
        }

        return false;
    }

    public static bool HasLineBreak(ReadOnlySpan<SqlToken> tokens)
    {
        foreach (var token in tokens)
        {
            if (token.LineBreaks > 0)
            {
                return true;
            }
        }

        return false;
    }

    public static bool HasMultilineText(string source, SqlToken comment)
    {
        var text = source.AsSpan(comment.Range.Offset, comment.Range.Length);
        if (text[2..].TrimStart() is not ['%' or '#' or '@', ..])
        {
            return false;
        }

        foreach (var line in text.EnumerateLines())
        {
            if (((line.Count('"') % 2) != 0) || line.Contains("\"\"\"", StringComparison.Ordinal))
            {
                return true;
            }
        }

        return false;
    }

    public static bool EndsStatement(string source, SqlToken token) => (token.Kind == SqlTokenKind.ExcludedRange) && (source[token.Range.End - 1] == ';');

    public static bool IsPeriod(string source, SqlToken token) => (token.Kind == SqlTokenKind.Operator) && (source[token.Range.Offset] == '.');

    public static bool IsComparison(string source, SqlToken token) =>
        (token.Kind == SqlTokenKind.Operator) &&
        (source.AsSpan(token.Range.Offset, token.Range.Length) is "=" or "<>" or "!=" or "<" or "<=" or ">" or ">=" or "==" or "<=>" or "!<" or "!>" or "^=" or "~=");

    public static bool IsQuery(ReadOnlySpan<SqlToken> tokens, int open)
    {
        var index = open;
        while ((index < tokens.Length) && (tokens[index].Kind == SqlTokenKind.OpenParenthesis))
        {
            index = FindCode(tokens, index + 1);
        }

        return GetKeyword(tokens, index) is SqlKeyword.Select or SqlKeyword.With;
    }

    public static int FindJoinCondition(SqlNesting nesting, ReadOnlySpan<SqlToken> tokens, int start)
    {
        var index = start;
        while ((index < tokens.Length) && (tokens[index].Keyword is not (SqlKeyword.On or SqlKeyword.Using)))
        {
            index = nesting.GetNext(index);
        }

        return index;
    }
}
