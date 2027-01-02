namespace BeaverKnife.FormatSql.Core.Formatting;

using BeaverKnife.FormatSql.Core.Options;

public sealed class ParenthesisInserterTests
{
    private static readonly FormatterOptions Compact = FormatterOptions.Default with
    {
        MaxLineLength = null,
        BreakStatements = BreakMode.IfLong,
        BreakListItems = BreakMode.IfLong,
        BreakConditions = BreakMode.IfLong,
        BreakJoinConditions = BreakMode.IfLong,
        BreakSubqueries = BreakMode.IfLong,
        BreakCaseExpressions = BreakMode.IfLong,
        BreakParentheses = BreakMode.IfLong,
        BreakDirectives = BreakMode.IfWritten
    };

    [Theory]
    [InlineData("a = 1 AND b = 2", "(a = 1) AND (b = 2)")]
    [InlineData("a = 1 AND (b > 0 OR c > 0)", "(a = 1) AND ((b > 0) OR (c > 0))")]
    [InlineData("a BETWEEN 1 AND 2 AND b NOT BETWEEN 3 AND 4", "(a BETWEEN 1 AND 2) AND (b NOT BETWEEN 3 AND 4)")]
    [InlineData("a IS NOT NULL AND b NOT IN (1, 2)", "(a IS NOT NULL) AND (b NOT IN (1, 2))")]
    [InlineData("a LIKE '%' || b || '%' ESCAPE '$' AND c = 1", "a LIKE '%' || b || '%' ESCAPE '$' AND (c = 1)")]
    [InlineData("a = 1 AND b = 2 || c", "(a = 1) AND b = 2 || c")]
    [InlineData("a = 1 AND b || c = 'x' OR d = 2", "(a = 1) AND b || c = 'x' OR (d = 2)")]
    [InlineData("a = 1 AND b = @c := 2 AND d = 3", "(a = 1) AND b = @c := 2 AND (d = 3)")]
    [InlineData("a = 1 AND @c := b = 2 AND d = 3", "(a = 1) AND @c := b = 2 AND (d = 3)")]
    [InlineData("a = 1 AND f(b || c, @d := 1) = 2", "(a = 1) AND (f(b || c, @d := 1) = 2)")]
    [InlineData("a = 1 AND b BETWEEN SYMMETRIC 1 AND 2", "(a = 1) AND (b BETWEEN SYMMETRIC 1 AND 2)")]
    [InlineData("a = 1 AND b NOT BETWEEN ASYMMETRIC 1 AND 2", "(a = 1) AND (b NOT BETWEEN ASYMMETRIC 1 AND 2)")]
    [InlineData("(a + b) = 3 AND (c) = (d)", "((a + b) = 3) AND ((c) = (d))")]
    [InlineData("a ~ 1 AND b @> c", "(a ~ 1) AND (b @> c)")]
    [InlineData("a IS DISTINCT FROM b AND c = d::int", "(a IS DISTINCT FROM b) AND (c = d::int)")]
    [InlineData("a COLLATE x = 'a' AND b AT TIME ZONE 'UTC' > c", "(a COLLATE x = 'a') AND (b AT TIME ZONE 'UTC' > c)")]
    [InlineData("a = /*@ x */1 AND /*@ y */2 = b", "(a = /*@ x */1) AND (/*@ y */2 = b)")]
    [InlineData("a = 1 /* x */ AND /* y */ b = 2", "(a = 1) /* x */ AND /* y */ (b = 2)")]
    [InlineData("a = 1 AND b = 2 LIMIT 3", "(a = 1) AND (b = 2) LIMIT 3")]
    [InlineData("a = 1 AND b = 2 FOR UPDATE", "(a = 1) AND (b = 2) FOR UPDATE")]
    [InlineData("a = 1 AND f(b = 1, c = 2) = 1", "(a = 1) AND (f(b = 1, c = 2) = 1)")]
    [InlineData("a ILIKE 'x' AND b GLOB 'y'", "(a ILIKE 'x') AND (b GLOB 'y')")]
    [InlineData("a REGEXP 'x' AND b RLIKE 'y'", "(a REGEXP 'x') AND (b RLIKE 'y')")]
    [InlineData("a SIMILAR TO 'x' AND b MATCH 'y'", "(a SIMILAR TO 'x') AND (b MATCH 'y')")]
    [InlineData("(a, b) OVERLAPS (c, d) AND 1 MEMBER OF (e)", "((a, b) OVERLAPS (c, d)) AND (1 MEMBER OF (e))")]
    [InlineData("a DIV 2 = 1 AND b MOD 2 = 0", "(a DIV 2 = 1) AND (b MOD 2 = 0)")]
    [InlineData("SUM(a) OVER (ORDER BY b) > 1 AND c = 2", "(SUM(a) OVER (ORDER BY b) > 1) AND (c = 2)")]
    [InlineData("a = 'x' 'y' AND \"b\" (1) = 2", "(a = 'x' 'y') AND (\"b\" (1) = 2)")]
    [InlineData("a + 1 = 2 = 3 AND b = 1", "(a + 1 = 2 = 3) AND (b = 1)")]
    public void AlwaysAddsParentheses(string source, string expected)
    {
        AssertFormatted(ConditionParentheses.Always, "SELECT a FROM t WHERE " + source, "SELECT a FROM t WHERE " + expected);
    }

    [Theory]
    [InlineData("a = 1")]
    [InlineData("(a = 1) AND (b = 2)")]
    [InlineData("NOT a = 1 AND NOT (b = 2)")]
    [InlineData("EXISTS (SELECT 1 FROM u) OR f(a) OR b")]
    [InlineData("a = 1 || b = 2 OR c")]
    [InlineData("a = 1 || b OR c")]
    [InlineData("a = 1 XOR b = 2 OR c")]
    [InlineData("a > INTERVAL 1 DAY OR c")]
    [InlineData("a = 1 /*# raw */ OR c")]
    [InlineData("a = 1 /*@ x */ OR c")]
    [InlineData("a = /*% if (x) { */ 1 /*% } */ OR c")]
    [InlineData("= 1 OR c")]
    [InlineData("c OR a =")]
    [InlineData("a BETWEEN 1 OR c")]
    [InlineData("a = ALL OR c")]
    [InlineData("a = ANY OR c")]
    [InlineData("a = SOME OR c")]
    [InlineData("a = b COLLATE OR c")]
    [InlineData("a = SELECT OR c")]
    public void OtherConditionsAreKept(string source)
    {
        AssertFormatted(ConditionParentheses.Always, "SELECT a FROM t WHERE " + source, "SELECT a FROM t WHERE " + source);
    }

    [Theory]
    [InlineData("a = 1 AND b = 2", "a = 1 AND b = 2")]
    [InlineData("a = 1 AND (b > 0 OR c > 0)", "a = 1 AND ((b > 0) OR (c > 0))")]
    [InlineData("a = 1 OR (b > 0 AND c > 0)", "(a = 1) OR (b > 0 AND c > 0)")]
    [InlineData("a = 1 AND b = 2 OR c = 3", "(a = 1) AND (b = 2) OR (c = 3)")]
    [InlineData("a = 1 OR EXISTS (SELECT 1 FROM u WHERE b = 1 AND c = 2)", "(a = 1) OR EXISTS (SELECT 1 FROM u WHERE b = 1 AND c = 2)")]
    public void IfOrAddsParenthesesBesideOr(string source, string expected)
    {
        AssertFormatted(ConditionParentheses.IfOr, "SELECT a FROM t WHERE " + source, "SELECT a FROM t WHERE " + expected);
    }

    [Theory]
    [InlineData("SELECT a FROM t JOIN u ON a = b AND c = d LEFT JOIN v ON e = f WHERE g = 1", "SELECT a FROM t JOIN u ON (a = b) AND (c = d) LEFT JOIN v ON e = f WHERE g = 1")]
    [InlineData("SELECT a FROM t GROUP BY a HAVING COUNT(*) > 1 AND SUM(b) < 3 ORDER BY a", "SELECT a FROM t GROUP BY a HAVING (COUNT(*) > 1) AND (SUM(b) < 3) ORDER BY a")]
    [InlineData("SELECT CASE WHEN a = 1 AND b = 2 THEN 3 WHEN c = 1 THEN 4 END FROM t", "SELECT CASE WHEN (a = 1) AND (b = 2) THEN 3 WHEN c = 1 THEN 4 END FROM t")]
    [InlineData("SELECT COUNT(*) FILTER (WHERE a = 1 AND b = 2) FROM t", "SELECT COUNT(*) FILTER (WHERE (a = 1) AND (b = 2)) FROM t")]
    [InlineData("SELECT a = 1 AND b = 2 FROM t", "SELECT a = 1 AND b = 2 FROM t")]
    [InlineData("UPDATE t SET a = b = 1 AND c = 2 WHERE d = 1 AND e = 2", "UPDATE t SET a = b = 1 AND c = 2 WHERE (d = 1) AND (e = 2)")]
    [InlineData("DELETE FROM t WHERE a = 1 AND b = 2;", "DELETE FROM t WHERE (a = 1) AND (b = 2);")]
    [InlineData("INSERT INTO t (a) VALUES (1) ON CONFLICT (a) WHERE a > 0 AND b > 0 DO UPDATE SET b = 1 WHERE c > 0 AND d > 0", "INSERT INTO t (a) VALUES (1) ON CONFLICT (a) WHERE (a > 0) AND (b > 0) DO UPDATE SET b = 1 WHERE (c > 0) AND (d > 0)")]
    [InlineData("INSERT INTO t (a) VALUES (1) ON CONFLICT (a) WHERE a > 0 AND b > 0 DO NOTHING", "INSERT INTO t (a) VALUES (1) ON CONFLICT (a) WHERE (a > 0) AND (b > 0) DO NOTHING")]
    [InlineData("MERGE INTO t USING u ON a = b AND c = d WHEN MATCHED AND e = 1 AND f = 2 THEN DELETE;", "MERGE INTO t USING u ON (a = b) AND (c = d) WHEN MATCHED AND (e = 1) AND (f = 2) THEN DELETE;")]
    [InlineData("MERGE INTO t USING u ON a = b WHEN MATCHED THEN UPDATE SET c = 1 WHERE d = 1 AND e = 2;", "MERGE INTO t USING u ON a = b WHEN MATCHED THEN UPDATE SET c = 1 WHERE (d = 1) AND (e = 2);")]
    [InlineData("SELECT a FROM t START WITH a = 1 AND b = 2 CONNECT BY PRIOR a = b AND c = 3", "SELECT a FROM t START WITH (a = 1) AND (b = 2) CONNECT BY (PRIOR a = b) AND (c = 3)")]
    [InlineData("SELECT a FROM t WHERE a = 1 AND b = 2 UNION ALL SELECT a FROM u WHERE c = 3 AND d = 4", "SELECT a FROM t WHERE (a = 1) AND (b = 2) UNION ALL SELECT a FROM u WHERE (c = 3) AND (d = 4)")]
    [InlineData("CREATE TABLE t (a int CHECK (a > 0 AND a < 3))", "CREATE TABLE t (a int CHECK (a > 0 AND a < 3))")]
    [InlineData("IF @a = 1 AND @b = 2 SELECT 1", "IF @a = 1 AND @b = 2 SELECT 1")]
    [InlineData("IF @a = 1 AND @b = 2 SELECT 1;\nSELECT a FROM t WHERE a = 1 AND b = 2;\nIF @a = 1 AND @b = 2 SELECT 1", "IF @a = 1 AND @b = 2 SELECT 1;\nSELECT a FROM t WHERE (a = 1) AND (b = 2);\nIF @a = 1 AND @b = 2 SELECT 1")]
    public void StatementsHaveConditions(string source, string expected)
    {
        AssertFormatted(ConditionParentheses.Always, source, expected);
    }

    [Theory]
    [InlineData("SELECT a FROM t WHERE\n/*% if (x) { */\na = 1 AND\n/*% } */\nb = 2", "SELECT a FROM t WHERE\n/*% if (x) { */\n    (a = 1) AND\n/*% } */\n    (b = 2)")]
    [InlineData("SELECT a FROM t WHERE a = 1 -- x\nAND b = 2 -- y", "SELECT a FROM t WHERE\n    (a = 1) -- x\n    AND (b = 2) -- y")]
    [InlineData("SELECT a FROM t WHERE\n    a = 1 OR\n-- @formatter:off\nb  =  2\n-- @formatter:on\n    OR c = 3", "SELECT a FROM t WHERE\n    a = 1 OR\n-- @formatter:off\nb  =  2\n-- @formatter:on\n    OR c = 3")]
    public void CommentsStayOutside(string source, string expected)
    {
        var output = FormattingSource.Format(source, Compact with { AddConditionParentheses = ConditionParentheses.Always });

        Assert.Equal(Compress(expected), Compress(output));
    }

    [Fact]
    public void LongConditionsAreBrokenWithParentheses()
    {
        const string source = "SELECT a FROM t WHERE aaaa = 1 AND (bbbb = 2 OR cccc = 3)";
        var options = FormatterOptions.Default with { MaxLineLength = 24, AddConditionParentheses = ConditionParentheses.IfOr };

        Assert.Equal("SELECT a\nFROM t\nWHERE\n    aaaa = 1\n    AND (\n        (bbbb = 2)\n        OR (cccc = 3)\n    )", FormattingSource.Format(source, options));
    }

    [Theory]
    [InlineData("SELECT 1 SELECT a FROM t WHERE a\n= 1 OR d = 3")]
    [InlineData("SELECT 1 SELECT a FROM t WHERE a = 1 AND b =\n2 OR d = 3")]
    [InlineData("SELECT 1 SELECT a FROM t WHERE a = 1 OR d =\n3")]
    public void StatementKeptWithParenthesesIsNotChanged(string statement)
    {
        var source = $"SELECT x FROM y WHERE p = 1 OR q = 2;\n{statement};\nSELECT x FROM y WHERE p = 1 OR q = 2";
        var options = Compact with { BreakParentheses = BreakMode.IfWritten, AddConditionParentheses = ConditionParentheses.IfOr };

        var output = FormattingSource.Format(source, options);

        Assert.Equal($"SELECT x FROM y WHERE (p = 1) OR (q = 2);\n{statement};\nSELECT x FROM y WHERE (p = 1) OR (q = 2)", output);
        Assert.Equal(output, FormattingSource.Format(output, options));
    }

    [Fact]
    public void TooDeepParenthesesAreNotAdded()
    {
        const int depth = 256;
        var source = $"SELECT a FROM t WHERE b = 1 AND f{new string('(', depth)}c = 2 OR d = 3{new string(')', depth)}";
        var result = SqlFormatter.Format(source, Compact, TestContext.Current.CancellationToken);
        Assert.Equal(FormatStatus.Success, result.Status);

        var output = SqlFormatter.Format(source, Compact with { AddConditionParentheses = ConditionParentheses.Always }, TestContext.Current.CancellationToken);

        Assert.Equal(FormatStatus.Success, output.Status);
        Assert.Equal(result.Edits, output.Edits);
    }

    private static string Compress(string text) => String.Join(' ', text.Split([' ', '\n'], StringSplitOptions.RemoveEmptyEntries));

    private static void AssertFormatted(ConditionParentheses mode, string source, string expected)
    {
        Assert.Equal(source, FormattingSource.Format(source, Compact));
        Assert.Equal(expected, FormattingSource.Format(source, Compact with { AddConditionParentheses = mode }));
    }
}
