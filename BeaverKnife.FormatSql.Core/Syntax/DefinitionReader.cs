namespace BeaverKnife.FormatSql.Core.Syntax;

internal readonly ref struct DefinitionReader
{
    private readonly SqlNesting nesting;

    private readonly ReadOnlySpan<SqlToken> tokens;

    private DefinitionReader(SqlNesting nesting, ReadOnlySpan<SqlToken> tokens)
    {
        this.nesting = nesting;
        this.tokens = tokens;
    }

    public static SqlDefinition? Read(SqlNesting nesting, ReadOnlySpan<SqlToken> tokens, int start)
    {
        var first = SqlTokens.FindCode(tokens, start);
        return SqlTokens.GetKeyword(tokens, first) == SqlKeyword.Create ? new DefinitionReader(nesting, tokens).Read(first) : null;
    }

    private SqlDefinition? Read(int start)
    {
        var target = start;
        while ((target < tokens.Length) && (tokens[target].Keyword is not (SqlKeyword.Table or SqlKeyword.View or SqlKeyword.Index)))
        {
            target = FindNext(target);
        }

        if (target == tokens.Length)
        {
            return null;
        }

        var query = tokens[target].Keyword == SqlKeyword.Index ? null : FindQuery(target);
        var list = tokens[target].Keyword == SqlKeyword.Table ? FindList(target) : null;
        return new SqlDefinition(start, target, list > query ? null : list, query);
    }

    private int? FindQuery(int start)
    {
        for (var index = start; index < tokens.Length; index = FindNext(index))
        {
            var next = FindNext(index);
            if ((tokens[index].Keyword == SqlKeyword.As) && (SqlTokens.IsQuery(tokens, next) || (GetKeyword(next) == SqlKeyword.Values)))
            {
                return index + 1;
            }
        }

        return null;
    }

    private int? FindList(int target)
    {
        var index = SkipName(SkipExists(FindNext(target)));
        if (GetKeyword(index) == SqlKeyword.Of)
        {
            index = SkipName(FindNext(index));
        }
        else if ((GetKeyword(index) == SqlKeyword.Partition) && (GetKeyword(FindNext(index)) == SqlKeyword.Of))
        {
            index = SkipName(FindNext(FindNext(index)));
        }

        return (index < tokens.Length) && (tokens[index].Kind == SqlTokenKind.OpenParenthesis) && !SqlTokens.IsQuery(tokens, index) ? index : null;
    }

    private int SkipExists(int index)
    {
        var not = FindNext(index);
        var exists = FindNext(not);
        return (GetKeyword(index) == SqlKeyword.If) && (GetKeyword(not) == SqlKeyword.Not) && (GetKeyword(exists) == SqlKeyword.Exists) ? FindNext(exists) : index;
    }

    private int SkipName(int start)
    {
        if (!IsName(start))
        {
            return tokens.Length;
        }

        var index = FindNext(start);
        while ((index < tokens.Length) && SqlTokens.IsPeriod(nesting.Source, tokens[index]) && IsName(FindNext(index)))
        {
            index = FindNext(FindNext(index));
        }

        return SqlTokens.SkipSampleValues(nesting, tokens, index);
    }

    private bool IsName(int index) => (index < tokens.Length) && (tokens[index].Kind is SqlTokenKind.Word or SqlTokenKind.Name or SqlTokenKind.Variable);

    private int FindNext(int index) => SqlTokens.FindNext(nesting, tokens, index);

    private SqlKeyword GetKeyword(int index) => SqlTokens.GetKeyword(tokens, index);
}
