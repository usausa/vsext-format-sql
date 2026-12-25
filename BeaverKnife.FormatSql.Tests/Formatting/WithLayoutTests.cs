namespace BeaverKnife.FormatSql.Core.Formatting;

using BeaverKnife.FormatSql.Core.Options;

public sealed class WithLayoutTests
{
    [Theory]
    [InlineData(LayoutMode.Never, "WITH\nv AS (SELECT 1),\nw AS (SELECT 2)\nSELECT a FROM v", "WITH v AS (\n    SELECT 1\n),\nw AS (\n    SELECT 2\n)\nSELECT a\nFROM v")]
    [InlineData(LayoutMode.Never, "WITH v AS (SELECT 1), w AS (SELECT 2)\nSELECT a FROM v", "WITH v AS (\n    SELECT 1\n),\nw AS (\n    SELECT 2\n)\nSELECT a\nFROM v")]
    [InlineData(LayoutMode.Never, "WITH RECURSIVE\nv (a) AS NOT MATERIALIZED\n(SELECT 1) SELECT a FROM v", "WITH RECURSIVE v (a) AS NOT MATERIALIZED (\n    SELECT 1\n)\nSELECT a\nFROM v")]
    [InlineData(LayoutMode.Always, "WITH v AS (SELECT 1), w AS (SELECT 2)\nSELECT a FROM v", "WITH\n    v AS (\n        SELECT 1\n    ),\n    w AS (\n        SELECT 2\n    )\nSELECT a\nFROM v")]
    [InlineData(LayoutMode.Always, "WITH RECURSIVE v AS (SELECT 1)\nSELECT a FROM v", "WITH RECURSIVE\n    v AS (\n        SELECT 1\n    )\nSELECT a\nFROM v")]
    [InlineData(LayoutMode.Preserve, "WITH v AS (SELECT 1),\nw AS (SELECT 2)\nSELECT a FROM v", "WITH v AS (\n    SELECT 1\n),\nw AS (\n    SELECT 2\n)\nSELECT a\nFROM v")]
    [InlineData(LayoutMode.Preserve, "WITH\nv AS (SELECT 1), w AS (SELECT 2)\nSELECT a FROM v", "WITH\n    v AS (\n        SELECT 1\n    ),\n    w AS (\n        SELECT 2\n    )\nSELECT a\nFROM v")]
    [InlineData(LayoutMode.Preserve, "WITH v\nAS\n(\nSELECT 1) SELECT a FROM v", "WITH v AS (\n    SELECT 1\n)\nSELECT a\nFROM v")]
    [InlineData(LayoutMode.Preserve, "WITH\nRECURSIVE v AS (SELECT 1) SELECT a FROM v", "WITH RECURSIVE v AS (\n    SELECT 1\n)\nSELECT a\nFROM v")]
    public void NamesAreBroken(LayoutMode mode, string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default with { BreakWithNames = mode }));
    }

    [Theory]
    [InlineData(LayoutMode.Never, "WITH v AS (SELECT 1), w AS (SELECT 2)\nSELECT a FROM v", "WITH v AS (\n    SELECT 1\n),\nw AS (\n    SELECT 2\n)\nSELECT a\nFROM v")]
    [InlineData(LayoutMode.Always, "WITH v AS (SELECT 1), w AS (SELECT 2)\nSELECT a FROM v", "WITH\nv AS (\n    SELECT 1\n),\nw AS (\n    SELECT 2\n)\nSELECT a\nFROM v")]
    [InlineData(LayoutMode.Preserve, "WITH\nv AS (SELECT 1), w AS (SELECT 2)\nSELECT a FROM v", "WITH\nv AS (\n    SELECT 1\n),\nw AS (\n    SELECT 2\n)\nSELECT a\nFROM v")]
    public void NamesAreNotIndented(LayoutMode mode, string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default with { BreakWithNames = mode, IndentWithNames = false }));
    }

    [Theory]
    [InlineData(LayoutMode.Never, "WITH v AS (SELECT a, b FROM t), w AS (SELECT 2)\nSELECT a FROM (SELECT b FROM v) x", "WITH v AS (\nSELECT\n    a,\n    b\nFROM t\n),\nw AS (\nSELECT 2\n)\nSELECT a\nFROM (\n    SELECT b\n    FROM v\n) x")]
    [InlineData(LayoutMode.Always, "WITH v AS (SELECT a, b FROM t WHERE a IN (SELECT c FROM u))\nSELECT a FROM v", "WITH\n    v AS (\n    SELECT\n        a,\n        b\n    FROM t\n    WHERE a IN (\n        SELECT c\n        FROM u\n    )\n    )\nSELECT a\nFROM v")]
    [InlineData(LayoutMode.Never, "WITH v AS (WITH w AS (SELECT 1) SELECT a FROM w)\nSELECT a FROM v", "WITH v AS (\nWITH w AS (\nSELECT 1\n)\nSELECT a\nFROM w\n)\nSELECT a\nFROM v")]
    public void QueriesAreNotIndented(LayoutMode mode, string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default with { BreakWithNames = mode, IndentWithQueries = false }));
    }

    [Theory]
    [InlineData(LayoutMode.Always, TokenPosition.Leading, "WITH v AS (SELECT 1), w AS (SELECT 2)\nSELECT a FROM v", "WITH v AS (\n    SELECT 1\n)\n, w AS (\n    SELECT 2\n)\nSELECT a\nFROM v")]
    [InlineData(LayoutMode.Never, TokenPosition.Trailing, "WITH v AS (SELECT 1),\nw AS (SELECT 2)\nSELECT a FROM v", "WITH v AS (\n    SELECT 1\n),\nw AS (\n    SELECT 2\n)\nSELECT a\nFROM v")]
    [InlineData(LayoutMode.Preserve, TokenPosition.Trailing, "WITH v AS (SELECT 1),\nw AS (SELECT 2), x AS (SELECT 3)\nSELECT a FROM v", "WITH v AS (\n    SELECT 1\n),\nw AS (\n    SELECT 2\n),\nx AS (\n    SELECT 3\n)\nSELECT a\nFROM v")]
    [InlineData(LayoutMode.Preserve, TokenPosition.Trailing, "WITH v AS (SELECT 1), w AS (SELECT 2)\nSELECT a FROM v", "WITH v AS (\n    SELECT 1\n), w AS (\n    SELECT 2\n)\nSELECT a\nFROM v")]
    public void NamesAreListed(LayoutMode items, TokenPosition comma, string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default with { BreakListItems = items, CommaPosition = comma }));
    }

    [Theory]
    [InlineData(LayoutMode.Never, "WITH v AS (SELECT 1), w AS (\nSELECT 2)\nSELECT a FROM v", "WITH v AS (SELECT 1),\nw AS (SELECT 2)\nSELECT a\nFROM v")]
    [InlineData(LayoutMode.Always, "WITH v AS (SELECT 1) SELECT a FROM v", "WITH v AS (SELECT 1) SELECT a FROM v")]
    [InlineData(LayoutMode.Multiline, "WITH v AS (SELECT 1)\nSELECT a FROM v WHERE a IN (SELECT 1)", "WITH v AS (\n    SELECT 1\n)\nSELECT a\nFROM v\nWHERE a IN (SELECT 1)")]
    [InlineData(LayoutMode.Preserve, "WITH v AS (SELECT 1), w AS (SELECT 2\n)\nSELECT a FROM v", "WITH v AS (SELECT 1),\nw AS (\n    SELECT 2\n)\nSELECT a\nFROM v")]
    [InlineData(LayoutMode.Multiline, "WITH v AS MATERIALIZED (SELECT 1)\nSELECT a FROM v WHERE a IN (SELECT 1)", "WITH v AS MATERIALIZED (\n    SELECT 1\n)\nSELECT a\nFROM v\nWHERE a IN (SELECT 1)")]
    public void QueriesAreBroken(LayoutMode mode, string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default with { BreakSubqueries = mode }));
    }

    [Theory]
    [InlineData("WITH v AS (SELECT 1\n) INSERT INTO t (a) SELECT a FROM v", "WITH v AS (\n    SELECT 1\n)\nINSERT INTO t (a)\nSELECT a\nFROM v")]
    [InlineData("WITH v AS (SELECT 1\n) UPDATE t SET a = 1 FROM v", "WITH v AS (\n    SELECT 1\n)\nUPDATE t\nSET a = 1\nFROM v")]
    [InlineData("WITH v AS (SELECT 1\n) DELETE FROM t WHERE a = 1", "WITH v AS (\n    SELECT 1\n)\nDELETE FROM t\nWHERE a = 1")]
    [InlineData("WITH v AS (SELECT 1\n) VALUES (1)", "WITH v AS (\n    SELECT 1\n)\nVALUES (1)")]
    [InlineData("WITH v AS (SELECT 1\n) (SELECT a FROM v)", "WITH v AS (\n    SELECT 1\n)\n(\n    SELECT a\n    FROM v\n)")]
    [InlineData("WITH v AS (SELECT 1\n) SELECT a FROM v UNION SELECT 2", "WITH v AS (\n    SELECT 1\n)\nSELECT a\nFROM v\nUNION\nSELECT 2")]
    [InlineData("WITH v AS (INSERT INTO t (a) VALUES (1) RETURNING a), w AS (DELETE FROM t RETURNING a), x AS (VALUES (1), (2))\nSELECT a FROM v", "WITH v AS (\n    INSERT INTO t (a)\n    VALUES (1)\n    RETURNING a\n),\nw AS (\n    DELETE FROM t\n    RETURNING a\n),\nx AS (\n    VALUES\n        (1),\n        (2)\n)\nSELECT a\nFROM v")]
    [InlineData("WITH v AS (MERGE INTO t USING u ON a = 1 WHEN MATCHED THEN UPDATE SET a = 1 RETURNING a)\nSELECT a FROM v", "WITH v AS (\n    MERGE INTO t\n    USING u ON a = 1\n    WHEN MATCHED THEN\n        UPDATE SET a = 1\n    RETURNING a\n)\nSELECT a\nFROM v")]
    [InlineData("WITH v AS (SELECT 1 UNION ALL SELECT a + 1 FROM v)\nSELECT a FROM v", "WITH v AS (\n    SELECT 1\n    UNION ALL\n    SELECT a + 1\n    FROM v\n)\nSELECT a\nFROM v")]
    [InlineData("WITH v AS (SELECT 1) SEARCH DEPTH FIRST BY a SET b CYCLE a SET c USING d, w AS (SELECT 2)\nSELECT a FROM v", "WITH v AS (\n    SELECT 1\n) SEARCH DEPTH FIRST BY a SET b CYCLE a SET c USING d,\nw AS (\n    SELECT 2\n)\nSELECT a\nFROM v")]
    [InlineData("WITH XMLNAMESPACES ('b' AS c), v AS (SELECT 1)\nSELECT a FROM v", "WITH XMLNAMESPACES ('b' AS c),\nv AS (\n    SELECT 1\n)\nSELECT a\nFROM v")]
    [InlineData("SELECT a FROM (WITH v AS (SELECT 1) SELECT a FROM v) w\nORDER BY a", "SELECT a\nFROM (\n    WITH v AS (\n        SELECT 1\n    )\n    SELECT a\n    FROM v\n) w\nORDER BY a")]
    [InlineData(";WITH v AS (SELECT 1\n) SELECT a FROM v", ";WITH v AS (\n    SELECT 1\n)\nSELECT a\nFROM v")]
    public void StatementsFollowNames(string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default));
    }

    [Theory]
    [InlineData("WITH -- b\nv AS (SELECT 1)\nSELECT a FROM v", "WITH -- b\nv AS (\n    SELECT 1\n)\nSELECT a\nFROM v")]
    [InlineData("WITH\n-- b\nv AS (SELECT 1)\nSELECT a FROM v", "WITH\n-- b\nv AS (\n    SELECT 1\n)\nSELECT a\nFROM v")]
    [InlineData("WITH /* b */ v AS (SELECT 1)\nSELECT a FROM v", "WITH /* b */ v AS (\n    SELECT 1\n)\nSELECT a\nFROM v")]
    [InlineData("WITH v AS ( -- b\nSELECT 1)\nSELECT a FROM v", "WITH v AS ( -- b\n    SELECT 1\n)\nSELECT a\nFROM v")]
    [InlineData("WITH v AS (SELECT 1 -- b\n)\nSELECT a FROM v", "WITH v AS (\n    SELECT 1 -- b\n)\nSELECT a\nFROM v")]
    [InlineData("WITH v AS (SELECT 1), -- b\nw AS (SELECT 2)\nSELECT a FROM v", "WITH v AS (\n    SELECT 1\n), -- b\nw AS (\n    SELECT 2\n)\nSELECT a\nFROM v")]
    [InlineData("WITH v AS (SELECT 1),\n-- b\nw AS (SELECT 2)\nSELECT a FROM v", "WITH v AS (\n    SELECT 1\n),\n-- b\nw AS (\n    SELECT 2\n)\nSELECT a\nFROM v")]
    [InlineData("WITH v AS (SELECT 1)\n-- b\n, w AS (SELECT 2)\nSELECT a FROM v", "WITH v AS (\n    SELECT 1\n)\n-- b\n, w AS (\n    SELECT 2\n)\nSELECT a\nFROM v")]
    [InlineData("WITH v AS (SELECT 1)\n-- b\nSELECT a FROM v", "WITH v AS (\n    SELECT 1\n)\n-- b\nSELECT a\nFROM v")]
    [InlineData("WITH v AS (SELECT 1) -- b\nSELECT a FROM v", "WITH v AS (\n    SELECT 1\n) -- b\nSELECT a\nFROM v")]
    [InlineData("WITH v AS (SELECT 1),\n\nw AS (SELECT 2)\n\nSELECT a FROM v", "WITH v AS (\n    SELECT 1\n),\n\nw AS (\n    SELECT 2\n)\n\nSELECT a\nFROM v")]
    public void CommentsAreKeptInWith(string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default));
    }

    [Theory]
    [InlineData(LayoutMode.Always, "WITH -- b\nv AS (SELECT 1),\n-- c\nw AS (SELECT 2)\nSELECT a FROM v", "WITH -- b\n    v AS (\n        SELECT 1\n    ),\n    -- c\n    w AS (\n        SELECT 2\n    )\nSELECT a\nFROM v")]
    [InlineData(LayoutMode.Always, "WITH\n-- b\nv AS (SELECT 1)\n-- c\nSELECT a FROM v", "WITH\n    -- b\n    v AS (\n        SELECT 1\n    )\n-- c\nSELECT a\nFROM v")]
    [InlineData(LayoutMode.Preserve, "WITH -- b\nv AS (SELECT 1)\nSELECT a FROM v", "WITH -- b\n    v AS (\n        SELECT 1\n    )\nSELECT a\nFROM v")]
    [InlineData(LayoutMode.Preserve, "WITH /* b */\nv AS (SELECT 1)\nSELECT a FROM v", "WITH /* b */\n    v AS (\n        SELECT 1\n    )\nSELECT a\nFROM v")]
    public void CommentsAreIndentedInWith(LayoutMode mode, string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default with { BreakWithNames = mode }));
    }

    [Theory]
    [InlineData(37, "WITH v AS (SELECT 1), w AS (SELECT 2)\nSELECT a FROM v", "WITH v AS (SELECT 1), w AS (SELECT 2)\nSELECT a\nFROM v")]
    [InlineData(36, "WITH v AS (SELECT 1), w AS (SELECT 2)\nSELECT a FROM v", "WITH v AS (SELECT 1),\nw AS (SELECT 2)\nSELECT a\nFROM v")]
    [InlineData(30, "WITH v AS (SELECT 1), w AS (SELECT 2) SELECT a FROM v", "WITH v AS (SELECT 1),\nw AS (SELECT 2)\nSELECT a\nFROM v")]
    [InlineData(30, "WITH v AS (SELECT aaaaaaaa, bbbbbbbb FROM t)\nSELECT a FROM v", "WITH v AS (\n    SELECT aaaaaaaa, bbbbbbbb\n    FROM t\n)\nSELECT a\nFROM v")]
    [InlineData(20, "WITH v (aaaaaaaa, bbbbbbbb) AS (SELECT 1)\nSELECT a FROM v", "WITH v (\n    aaaaaaaa,\n    bbbbbbbb\n) AS (SELECT 1)\nSELECT a\nFROM v")]
    public void LongNamesAreSplit(int maxLineLength, string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default with { MaxLineLength = maxLineLength, BreakListItems = LayoutMode.Never, BreakSubqueries = LayoutMode.Never }));
    }

    [Theory]
    [InlineData("SELECT a FROM t WITH (NOLOCK)\nWHERE b = 1", "SELECT a\nFROM t WITH (NOLOCK)\nWHERE b = 1")]
    [InlineData("SELECT TOP (1) WITH TIES a\nFROM t", "SELECT TOP (1) WITH TIES a\nFROM t")]
    [InlineData("WITH v\nSELECT a", "WITH v\nSELECT a")]
    [InlineData("with Ordinality\nselect a", "WITH Ordinality\nSELECT a")]
    [InlineData("select 1; with Ordinality as", "SELECT 1;\nWITH Ordinality AS")]
    [InlineData("WITH v AS (SELECT 1\n)", "WITH v AS (\n    SELECT 1\n)")]
    [InlineData("WITH v AS (SELECT 1\n),\nSELECT a FROM v", "WITH v AS (\n    SELECT 1\n),\nSELECT a\nFROM v")]
    public void OtherWithIsKept(string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default));
    }
}
