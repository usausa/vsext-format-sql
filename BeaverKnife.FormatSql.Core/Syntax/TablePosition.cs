namespace BeaverKnife.FormatSql.Core.Syntax;

internal static class TablePosition
{
    private const string IdentityInsert = "IDENTITY_INSERT";

    private static readonly KeywordSet TableKeywords = new(
        SqlKeyword.From,
        SqlKeyword.Join,
        SqlKeyword.Using,
        SqlKeyword.Into,
        SqlKeyword.Insert,
        SqlKeyword.Update,
        SqlKeyword.Delete,
        SqlKeyword.Merge,
        SqlKeyword.Table,
        SqlKeyword.Statistics,
        SqlKeyword.Proc,
        SqlKeyword.Procedure,
        SqlKeyword.Exec,
        SqlKeyword.Execute);

    private static readonly KeywordSet ListKeywords = new(
        SqlKeyword.Select,
        SqlKeyword.Set,
        SqlKeyword.Where,
        SqlKeyword.On,
        SqlKeyword.By,
        SqlKeyword.Having,
        SqlKeyword.Values,
        SqlKeyword.Output,
        SqlKeyword.Returning);

    public static bool IsNext(string source, ReadOnlySpan<SqlToken> tokens)
    {
        var last = SqlTokens.FindLastCode(tokens);
        if (last < 0)
        {
            return false;
        }

        return tokens[last].Kind switch
        {
            SqlTokenKind.Word => IsTableWord(tokens, last) || IsIdentityInsert(source, tokens[last]),
            SqlTokenKind.Operator => SqlTokens.IsPeriod(source, tokens[last]),
            SqlTokenKind.Comma => IsTableList(source, tokens[..last]),
            SqlTokenKind.CloseParenthesis => SqlTokens.GetKeyword(tokens, FindOpenParenthesis(tokens, last) - 1) == SqlKeyword.Top,
            _ => false
        };
    }

    private static bool IsTableWord(ReadOnlySpan<SqlToken> tokens, int index) => tokens[index].Keyword switch
    {
        SqlKeyword.On => SqlTokens.GetKeyword(tokens, index - 2) is SqlKeyword.Index or SqlKeyword.Statistics,
        SqlKeyword.Exists => SqlTokens.GetKeyword(tokens, index - 1) == SqlKeyword.If,
        var keyword => TableKeywords.Contains(keyword)
    };

    private static bool IsIdentityInsert(string source, SqlToken token) =>
        source.AsSpan(token.Range.Offset, token.Range.Length).Equals(IdentityInsert, StringComparison.OrdinalIgnoreCase);

    private static bool IsTableList(string source, ReadOnlySpan<SqlToken> tokens)
    {
        for (var i = tokens.Length - 1; i >= 0; i--)
        {
            var token = tokens[i];
            switch (token.Kind)
            {
                case SqlTokenKind.Word when TableKeywords.Contains(token.Keyword):
                    return true;
                case SqlTokenKind.Word when ListKeywords.Contains(token.Keyword):
                    return false;
                case SqlTokenKind.Name when (source[token.Range.Offset] == '#') && !SqlTokens.IsPeriod(source, tokens[Math.Min(i + 1, tokens.Length - 1)]):
                    return true;
                case SqlTokenKind.CloseParenthesis:
                    i = FindOpenParenthesis(tokens, i);
                    break;
                case SqlTokenKind.Word or SqlTokenKind.Name or SqlTokenKind.Variable or SqlTokenKind.Comma:
                case SqlTokenKind.LineComment or SqlTokenKind.BlockComment or SqlTokenKind.ExcludedRange:
                    break;
                default:
                    if (!SqlTokens.IsPeriod(source, token))
                    {
                        return false;
                    }

                    break;
            }
        }

        return false;
    }

    private static int FindOpenParenthesis(ReadOnlySpan<SqlToken> tokens, int close)
    {
        var depth = 0;
        for (var i = close; i >= 0; i--)
        {
            if (tokens[i].Kind == SqlTokenKind.CloseParenthesis)
            {
                depth++;
            }
            else if ((tokens[i].Kind == SqlTokenKind.OpenParenthesis) && (--depth == 0))
            {
                return i;
            }
        }

        return -1;
    }
}
