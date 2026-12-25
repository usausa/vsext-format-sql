namespace BeaverKnife.FormatSql.Core.Syntax;

using System.Runtime.InteropServices;

public sealed class SqlQueries
{
    private readonly SqlNesting nesting;

    private readonly int[] numbers;

    private readonly List<SqlClause> clauses = [];

    private readonly List<SqlQuery> queries = [];

    public SqlQueries(SqlNesting nesting)
    {
        this.nesting = nesting;
        numbers = new int[nesting.Tokens.Length];
    }

    public SqlQuery Statement => queries[^1];

    public SqlDefinition? Definition { get; private set; }

    public ReadOnlySpan<SqlClause> AllClauses => CollectionsMarshal.AsSpan(clauses);

    public void Read(SqlStatement statement)
    {
        clauses.Clear();
        queries.Clear();
        var tokens = nesting.Tokens.Span;
        Definition = DefinitionReader.Read(nesting, tokens[..statement.End], statement.BodyStart);
        for (var i = statement.End - 1; i >= statement.BodyStart; i--)
        {
            if ((tokens[i].Kind == SqlTokenKind.OpenParenthesis) && (i != Definition?.List))
            {
                ReadParenthesis(tokens[..nesting.GetPartner(i)!.Value], i);
            }
        }

        var offset = clauses.Count;
        ClauseReader.Read(nesting, statement.BodyStart, statement.End, clauses);
        queries.Add(new SqlQuery(statement.BodyStart, statement.End, offset, clauses.Count - offset, false));
    }

    public SqlQuery? Find(int open) => numbers[open] == 0 ? null : queries[numbers[open] - 1];

    public ReadOnlySpan<SqlClause> GetClauses(SqlQuery query) => AllClauses.Slice(query.ClauseOffset, query.ClauseCount);

    private void ReadParenthesis(ReadOnlySpan<SqlToken> tokens, int open)
    {
        var start = open + 1;
        var first = SqlTokens.FindCode(tokens, start);
        var isSubquery = IsNested(tokens, first);
        var isVerb = IsVerb(tokens, open, first);
        if (!isSubquery && !isVerb && (!HasJoin(tokens, start) || IsBehindOption(tokens[..open])))
        {
            return;
        }

        var offset = clauses.Count;
        ClauseReader.Read(nesting, start, tokens.Length, clauses);
        isSubquery |= isVerb && IsClause(first, offset);
        if (!isSubquery && !HasJoinClause(offset))
        {
            clauses.RemoveRange(offset, clauses.Count - offset);
            return;
        }

        queries.Add(new SqlQuery(start, tokens.Length, offset, clauses.Count - offset, isSubquery));
        numbers[open] = queries.Count;
    }

    private bool IsNested(ReadOnlySpan<SqlToken> tokens, int first)
    {
        if (Find(first) is not { IsSubquery: true })
        {
            return false;
        }

        var next = SqlTokens.FindNext(nesting, tokens, first);
        return (next == tokens.Length) || (tokens[next].Keyword is
            SqlKeyword.Union or
            SqlKeyword.Except or
            SqlKeyword.Intersect or
            SqlKeyword.Minus or
            SqlKeyword.Order or
            SqlKeyword.Limit or
            SqlKeyword.Offset or
            SqlKeyword.Fetch);
    }

    private bool IsVerb(ReadOnlySpan<SqlToken> tokens, int open, int index)
    {
        var next = SqlTokens.FindNext(nesting, tokens, index);
        return SqlTokens.GetKeyword(tokens, index) switch
        {
            SqlKeyword.Select or SqlKeyword.With => true,
            SqlKeyword.Values => !IsBehindColumn(tokens, next),
            SqlKeyword.Insert or SqlKeyword.Update or SqlKeyword.Delete or SqlKeyword.Merge => IsStatementPlace(tokens[..open]) && (next < tokens.Length) && !IsBehindColumn(tokens, next),
            _ => false
        };
    }

    private static bool IsBehindColumn(ReadOnlySpan<SqlToken> tokens, int index) =>
        (index < tokens.Length) &&
        ((tokens[index].Kind is SqlTokenKind.Operator or SqlTokenKind.Comma) || (tokens[index].Keyword is SqlKeyword.Asc or SqlKeyword.Desc or SqlKeyword.Collate or SqlKeyword.Nulls));

    private static bool IsStatementPlace(ReadOnlySpan<SqlToken> tokens) =>
        SqlTokens.GetKeyword(tokens, SqlTokens.FindLastCode(tokens)) is SqlKeyword.As or SqlKeyword.Materialized or SqlKeyword.From or SqlKeyword.Table;

    private static bool IsBehindOption(ReadOnlySpan<SqlToken> tokens) => SqlTokens.GetKeyword(tokens, SqlTokens.FindLastCode(tokens)) == SqlKeyword.Option;

    private bool HasJoin(ReadOnlySpan<SqlToken> tokens, int start)
    {
        for (var i = start; i < tokens.Length; i = nesting.GetNext(i))
        {
            if (tokens[i].Keyword is SqlKeyword.Join or SqlKeyword.StraightJoin or SqlKeyword.Apply)
            {
                return true;
            }
        }

        return false;
    }

    private bool IsClause(int index, int offset)
    {
        foreach (var clause in AllClauses[offset..])
        {
            if (clause.Kind != SqlClauseKind.None)
            {
                return clause.Start == index;
            }
        }

        return false;
    }

    private bool HasJoinClause(int offset)
    {
        foreach (var clause in AllClauses[offset..])
        {
            if (clause.Kind == SqlClauseKind.Join)
            {
                return true;
            }
        }

        return false;
    }
}
