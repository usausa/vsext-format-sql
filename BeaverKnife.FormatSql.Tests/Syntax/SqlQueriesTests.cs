namespace BeaverKnife.FormatSql.Core.Syntax;

public sealed class SqlQueriesTests
{
    [Theory]
    [InlineData("SELECT a FROM (SELECT b FROM t) u", "SELECT b FROM t")]
    [InlineData("SELECT a FROM (/* b */ SELECT c) u", "/* b */ SELECT c")]
    [InlineData("SELECT a FROM t WHERE b IN (SELECT c FROM u WHERE d = (SELECT 1))", "SELECT 1|SELECT c FROM u WHERE d = (SELECT 1)")]
    [InlineData("SELECT a FROM (VALUES (1), (2)) t", "VALUES (1), (2)")]
    [InlineData("SELECT a FROM (VALUES ROW(1), b) t", "VALUES ROW(1), b")]
    [InlineData("SELECT a FROM (VALUES @b) t", "VALUES @b")]
    [InlineData("SELECT a FROM (VALUES /* b */) t", "VALUES /* b */")]
    [InlineData("SELECT a FROM (WITH t AS (SELECT 1) SELECT b FROM t) u", "SELECT 1|WITH t AS (SELECT 1) SELECT b FROM t")]
    [InlineData("SELECT a FROM ((SELECT 1)) t", "SELECT 1|(SELECT 1)")]
    [InlineData("SELECT a FROM ((SELECT 1) UNION SELECT 2) t", "SELECT 1|(SELECT 1) UNION SELECT 2")]
    [InlineData("SELECT a FROM ((SELECT 1) EXCEPT (SELECT 2)) t", "SELECT 2|SELECT 1|(SELECT 1) EXCEPT (SELECT 2)")]
    [InlineData("SELECT a FROM ((SELECT 1) INTERSECT (SELECT 2)) t", "SELECT 2|SELECT 1|(SELECT 1) INTERSECT (SELECT 2)")]
    [InlineData("SELECT a FROM ((SELECT 1) MINUS (SELECT 2)) t", "SELECT 2|SELECT 1|(SELECT 1) MINUS (SELECT 2)")]
    [InlineData("SELECT a FROM ((SELECT 1) ORDER BY b) t", "SELECT 1|(SELECT 1) ORDER BY b")]
    [InlineData("SELECT a FROM ((SELECT 1) LIMIT 1) t", "SELECT 1|(SELECT 1) LIMIT 1")]
    [InlineData("SELECT a FROM ((SELECT 1) OFFSET 1) t", "SELECT 1|(SELECT 1) OFFSET 1")]
    [InlineData("SELECT a FROM ((SELECT 1) FETCH FIRST 1 ROWS ONLY) t", "SELECT 1|(SELECT 1) FETCH FIRST 1 ROWS ONLY")]
    [InlineData("SELECT CASE WHEN a = 1 THEN (SELECT 2) END", "SELECT 2")]
    [InlineData("SELECT a FROM (UPDATE t SET b = 1 RETURNING b) u", "UPDATE t SET b = 1 RETURNING b")]
    [InlineData("SELECT a FROM (DELETE FROM t RETURNING b) u", "DELETE FROM t RETURNING b")]
    [InlineData("SELECT a FROM (INSERT INTO t VALUES (1) RETURNING b) u", "INSERT INTO t VALUES (1) RETURNING b")]
    [InlineData("SELECT a FROM (MERGE INTO t USING u ON b = c WHEN MATCHED THEN DELETE) v", "MERGE INTO t USING u ON b = c WHEN MATCHED THEN DELETE")]
    [InlineData("SELECT a FROM FINAL TABLE (INSERT INTO t VALUES (1))", "INSERT INTO t VALUES (1)")]
    [InlineData("WITH t AS (UPDATE u SET b = 1) SELECT a FROM t", "UPDATE u SET b = 1")]
    [InlineData("WITH t AS /* a */ MATERIALIZED /* b */ (DELETE FROM u) SELECT a FROM t", "DELETE FROM u")]
    public void SubqueriesAreFound(string source, string expected)
    {
        Assert.Equal(expected, ReadQueries(source, true));
        Assert.Empty(ReadQueries(source, false));
    }

    [Theory]
    [InlineData("SELECT a FROM (t JOIN u ON b = 1) v", "t JOIN u ON b = 1")]
    [InlineData("SELECT a FROM (t STRAIGHT_JOIN u ON b = 1) v", "t STRAIGHT_JOIN u ON b = 1")]
    [InlineData("SELECT a FROM (t CROSS APPLY f(b) u)", "t CROSS APPLY f(b) u")]
    [InlineData("SELECT a FROM (FROM t JOIN u ON b = 1) v", "FROM t JOIN u ON b = 1")]
    [InlineData("SELECT a FROM (t JOIN (u JOIN v ON b = 1) ON c = 1)", "u JOIN v ON b = 1|t JOIN (u JOIN v ON b = 1) ON c = 1")]
    public void JoinedTablesAreFound(string source, string expected)
    {
        Assert.Equal(expected, ReadQueries(source, false));
        Assert.Empty(ReadQueries(source, true));
    }

    [Theory]
    [InlineData("SELECT f(a, (b)), (c + d), CASE WHEN (e = 1) THEN 2 END FROM (t)")]
    [InlineData("SELECT a FROM t WHERE (Values = 1) AND (Merge = 1 OR Insert = 2) AND (Update /* b */ = 1)")]
    [InlineData("SELECT f(Delete), f(Insert, Update) FROM t")]
    [InlineData("SELECT (Values + 1), (Values, 2), (Values ASC), (Values DESC), (Values COLLATE a), (Values NULLS FIRST) FROM t")]
    [InlineData("SELECT CAST(Update AS int) FROM t WHERE (Delete IS NULL) AND (Insert IN (1)) AND (Merge a)")]
    [InlineData("SELECT a FROM f() AS (Update = 1), g() AS (Delete, b), h() AS (Merge)")]
    [InlineData("SELECT f(a Apply, Outer) FROM t")]
    [InlineData("SELECT (With) FROM t")]
    [InlineData("SELECT a FROM t OPTION (LOOP JOIN, HASH JOIN)")]
    [InlineData("SELECT a FROM t OPTION /* b */ (HASH GROUP, MERGE JOIN)")]
    [InlineData("SELECT ((a) ORDER BY b) FROM t")]
    [InlineData("SELECT f() FROM t")]
    public void OtherParenthesesAreNoQueries(string source)
    {
        var queries = Read(source, out _);

        Assert.Empty(ReadQueries(source, true));
        Assert.Empty(ReadQueries(source, false));
        Assert.Equal(queries.Statement.ClauseCount, queries.AllClauses.Length);
    }

    [Fact]
    public void NestedSubqueryWithOtherTextIsNoQuery()
    {
        Assert.Equal("SELECT 1", ReadQueries("SELECT ((SELECT 1) + 2) FROM t", true));
    }

    [Fact]
    public void ClausesBelongToTheirQuery()
    {
        var queries = Read("SELECT a FROM (SELECT b FROM t WHERE c = 1) u WHERE d = 1 ORDER BY e", out var nesting);
        var nested = queries.Find(FindOpen(nesting, 0));

        Assert.NotNull(nested);
        Assert.Equal([SqlClauseKind.List, SqlClauseKind.From, SqlClauseKind.Condition], GetKinds(queries, nested.Value));
        Assert.Equal([SqlClauseKind.List, SqlClauseKind.From, SqlClauseKind.Condition, SqlClauseKind.List], GetKinds(queries, queries.Statement));
        Assert.False(queries.Statement.IsSubquery);
        Assert.Equal(7, queries.AllClauses.Length);
    }

    [Fact]
    public void NextStatementReplacesQueries()
    {
        var nesting = SyntaxSource.Read("SELECT a FROM (SELECT b) t; SELECT c FROM (u) WHERE d IN (SELECT 1)");
        var statements = StatementReader.Read(nesting, TestContext.Current.CancellationToken);
        var queries = new SqlQueries(nesting);

        queries.Read(statements[0]);
        Assert.Equal(statements[0].End, queries.Statement.End);
        Assert.Equal(3, queries.AllClauses.Length);

        queries.Read(statements[1]);
        Assert.Equal(statements[1].BodyStart, queries.Statement.Start);
        Assert.Equal(4, queries.AllClauses.Length);
        Assert.Null(queries.Find(FindOpen(nesting, 1)));
        Assert.Equal("SELECT 1", GetText(nesting, queries.Find(FindOpen(nesting, 2))));
    }

    private static SqlQueries Read(string source, out SqlNesting nesting)
    {
        nesting = SyntaxSource.Read(source);
        var queries = new SqlQueries(nesting);
        queries.Read(Assert.Single(StatementReader.Read(nesting, TestContext.Current.CancellationToken)));
        return queries;
    }

    private static string ReadQueries(string source, bool isSubquery)
    {
        var queries = Read(source, out var nesting);
        return String.Join('|', Enumerable.Range(0, nesting.Tokens.Length)
            .Select(queries.Find)
            .OfType<SqlQuery>()
            .Where(x => x.IsSubquery == isSubquery)
            .OrderBy(static x => x.ClauseOffset)
            .Select(x => GetText(nesting, x)));
    }

    private static string GetText(SqlNesting nesting, SqlQuery? query) => query is { } value ? SyntaxSource.GetText(nesting, value.Start, value.End) : string.Empty;

    private static int FindOpen(SqlNesting nesting, int number) =>
        Enumerable.Range(0, nesting.Tokens.Length).Where(x => nesting.Tokens.Span[x].Kind == SqlTokenKind.OpenParenthesis).ElementAt(number);

    private static SqlClauseKind[] GetKinds(SqlQueries queries, SqlQuery query)
    {
        var clauses = queries.GetClauses(query);
        var kinds = new SqlClauseKind[clauses.Length];
        for (var i = 0; i < clauses.Length; i++)
        {
            kinds[i] = clauses[i].Kind;
        }

        return kinds;
    }
}
