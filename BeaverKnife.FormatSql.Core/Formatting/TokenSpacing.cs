namespace BeaverKnife.FormatSql.Core.Formatting;

using BeaverKnife.FormatSql.Core.Syntax;

internal readonly ref struct TokenSpacing
{
    private readonly string source;

    private readonly ReadOnlySpan<SqlToken> tokens;

    private readonly ReadOnlySpan<SqlTokenRoles> roles;

    public TokenSpacing(string source, ReadOnlySpan<SqlToken> tokens, ReadOnlySpan<SqlTokenRoles> roles)
    {
        this.source = source;
        this.tokens = tokens;
        this.roles = roles;
    }

    public TokenGap GetGap(int index) => new(HasSpace(index) ? TokenGapKind.Space : TokenGapKind.None, 0);

    public bool HasSpace(int index)
    {
        var token = tokens[index];
        var previous = tokens[index - 1];
        if (token.Kind == SqlTokenKind.Comma)
        {
            return token.HasLeadingSpace && (previous.Directive != DirectiveKind.None);
        }

        if (token.IsSampleValue || (token.Kind == SqlTokenKind.CloseParenthesis))
        {
            return false;
        }

        if (token.IsAfterSampleValue)
        {
            return true;
        }

        if (token.Kind == SqlTokenKind.Semicolon)
        {
            return false;
        }

        if ((previous.Kind == SqlTokenKind.Comma) || IsLineEndComment(index))
        {
            return true;
        }

        if (previous.Kind == SqlTokenKind.OpenParenthesis)
        {
            return false;
        }

        return token.HasLeadingSpace || (!previous.IsComment && (((roles[index] & (SqlTokenRoles.ColumnList | SqlTokenRoles.Separate)) != SqlTokenRoles.None) || IsBehindKeyword(index) || IsJoinedWord(previous, token) || IsSeparable(previous, token)));
    }

    public bool IsLineEndComment(int index) => tokens[index].Kind switch
    {
        SqlTokenKind.LineComment => true,
        SqlTokenKind.ExcludedRange => (index + 1 == tokens.Length) || (tokens[index + 1].LineBreaks > 0),
        _ => false
    };

    public bool IsAttached(int index) => !tokens[index].HasLeadingSpace || (tokens[index - 1].Kind == SqlTokenKind.ExcludedRange);

    public bool EndsLine(int index)
    {
        if (IsLineEndComment(index))
        {
            return true;
        }

        var next = index + 1;
        if ((next == tokens.Length) || (tokens[next].LineBreaks == 0))
        {
            return false;
        }

        return tokens[index].Kind == SqlTokenKind.StringLiteral ? tokens[next].Kind == SqlTokenKind.StringLiteral : HasNumberSign(index);
    }

    private bool HasNumberSign(int index)
    {
        var code = index;
        while ((code > 0) && (tokens[code].Kind == SqlTokenKind.BlockComment) && (tokens[code].LineBreaks == 0))
        {
            code--;
        }

        return HasNumberSign(tokens[code]);
    }

    public bool HasNumberSign(SqlToken token) => token.Kind switch
    {
        SqlTokenKind.Word or SqlTokenKind.Variable => GetText(token).Contains('#'),
        SqlTokenKind.Name => source[token.Range.Offset] == '#',
        _ => false
    };

    private bool IsBehindKeyword(int index) => roles[index - 1].HasFlag(SqlTokenRoles.Keyword) && tokens[index].Kind switch
    {
        SqlTokenKind.OpenParenthesis => tokens[index - 1].Keyword is not (SqlKeyword.Identity or SqlKeyword.Path or SqlKeyword.Raw or SqlKeyword.Root or SqlKeyword.XmlSchema),
        SqlTokenKind.Name => tokens[index - 1].Keyword != SqlKeyword.Array,
        SqlTokenKind.StringLiteral or SqlTokenKind.Variable => true,
        _ => tokens[index].IsComment
    };

    private bool IsJoinedWord(SqlToken previous, SqlToken token) =>
        (token.Kind == SqlTokenKind.Word) &&
        (previous.Kind is SqlTokenKind.CloseParenthesis or SqlTokenKind.Name or SqlTokenKind.StringLiteral) &&
        (source[token.Range.Offset] != '\u3000');

    private bool IsSeparable(SqlToken previous, SqlToken token)
    {
        if ((previous.Kind == SqlTokenKind.Operator) && (token.Kind == SqlTokenKind.Operator))
        {
            return SqlTokens.IsComparison(source, previous) && (GetText(token) is "+" or "-");
        }

        return (SqlTokens.IsComparison(source, token) || SqlTokens.IsComparison(source, previous)) && !IsJoinedOperator(previous, token);
    }

    private bool IsJoinedOperator(SqlToken previous, SqlToken token) => (source[previous.Range.End - 1], source[token.Range.Offset]) switch
    {
        ('<', '@') => previous.Range.Length == 1,
        ('@' or '#', '>') => true,
        _ => false
    };

    private ReadOnlySpan<char> GetText(SqlToken token) => source.AsSpan(token.Range.Offset, token.Range.Length);
}
