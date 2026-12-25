namespace BeaverKnife.FormatSql.Core.Syntax;

internal static class OperandPosition
{
    private static readonly KeywordSet ClauseKeywords = new(
        SqlKeyword.Apply,
        SqlKeyword.Limit,
        SqlKeyword.Offset,
        SqlKeyword.Output,
        SqlKeyword.Returning,
        SqlKeyword.Set);

    private static readonly KeywordSet OperandKeywords = new(
        SqlKeyword.And,
        SqlKeyword.As,
        SqlKeyword.Between,
        SqlKeyword.By,
        SqlKeyword.Case,
        SqlKeyword.Distinct,
        SqlKeyword.Else,
        SqlKeyword.Exists,
        SqlKeyword.From,
        SqlKeyword.Having,
        SqlKeyword.In,
        SqlKeyword.Into,
        SqlKeyword.Is,
        SqlKeyword.Join,
        SqlKeyword.Like,
        SqlKeyword.Not,
        SqlKeyword.Or,
        SqlKeyword.Recursive,
        SqlKeyword.Select,
        SqlKeyword.StraightJoin,
        SqlKeyword.Table,
        SqlKeyword.Then,
        SqlKeyword.Using,
        SqlKeyword.When,
        SqlKeyword.Where,
        SqlKeyword.With);

    public static bool IsNext(string source, ReadOnlySpan<SqlToken> tokens, SqlToken token) => token.Kind switch
    {
        SqlTokenKind.Comma or SqlTokenKind.OpenParenthesis => true,
        SqlTokenKind.Operator => !IsAsterisk(source, token) || !IsExpected(tokens),
        SqlTokenKind.Word => ClauseKeywords.Contains(token.Keyword) ? !IsName(tokens, token.Keyword) : OperandKeywords.Contains(token.Keyword),
        SqlTokenKind.LineComment or SqlTokenKind.BlockComment => IsExpected(tokens),
        _ => false
    };

    public static bool IsExpected(ReadOnlySpan<SqlToken> tokens) => !tokens.IsEmpty && tokens[^1].ExpectsOperand;

    public static bool IsName(ReadOnlySpan<SqlToken> tokens, SqlKeyword keyword)
    {
        var last = SqlTokens.FindLastCode(tokens);
        return (last >= 0) && tokens[last].Keyword switch
        {
            SqlKeyword.On => true,
            SqlKeyword.Update => keyword != SqlKeyword.Set,
            _ => IsExpected(tokens)
        };
    }

    private static bool IsAsterisk(string source, SqlToken token) => (token.Range.Length == 1) && (source[token.Range.Offset] == '*');
}
