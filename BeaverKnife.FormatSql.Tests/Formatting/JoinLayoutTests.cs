namespace BeaverKnife.FormatSql.Core.Formatting;

using BeaverKnife.FormatSql.Core.Options;

public sealed class JoinLayoutTests
{
    [Theory]
    [InlineData(LayoutMode.Never, "SELECT a\nFROM t\nJOIN\nu ON a = 1", "SELECT a\nFROM t\nJOIN u ON a = 1")]
    [InlineData(LayoutMode.Never, "SELECT a\nFROM t\nJOIN u v\nCROSS APPLY\nf(a) w", "SELECT a\nFROM t\nJOIN u v\nCROSS APPLY f(a) w")]
    [InlineData(LayoutMode.Never, "SELECT a\nFROM t\nCROSS JOIN u, v", "SELECT a\nFROM t\nCROSS JOIN u, v")]
    [InlineData(LayoutMode.Never, "SELECT a\nFROM t\nCROSS JOIN u,\nv", "SELECT a\nFROM t\nCROSS JOIN u,\n    v")]
    [InlineData(LayoutMode.Always, "SELECT a\nFROM t JOIN u ON a = 1 LEFT OUTER JOIN v ON b = 1 AND c = 2", "SELECT a\nFROM t\nJOIN\n    u ON a = 1\nLEFT OUTER JOIN\n    v\n    ON b = 1\n    AND c = 2")]
    [InlineData(LayoutMode.Always, "SELECT a\nFROM t\nCROSS APPLY f(a) u", "SELECT a\nFROM t\nCROSS APPLY\n    f(a) u")]
    [InlineData(LayoutMode.Always, "SELECT a\nFROM t\nJOIN (u) ON a = 1", "SELECT a\nFROM t\nJOIN (u) ON a = 1")]
    [InlineData(LayoutMode.Always, "SELECT a\nFROM t\nJOIN\n(SELECT 1) u ON a = 1", "SELECT a\nFROM t\nJOIN (\n    SELECT 1\n) u ON a = 1")]
    [InlineData(LayoutMode.Always, "SELECT a\nFROM t\nJOIN u USING (a)", "SELECT a\nFROM t\nJOIN\n    u USING (a)")]
    [InlineData(LayoutMode.Always, "SELECT a\nFROM t\nJOIN /* b */ u ON a = 1", "SELECT a\nFROM t\nJOIN /* b */\n    u ON a = 1")]
    [InlineData(LayoutMode.Always, "SELECT a\nFROM t\nJOIN -- b\nu ON a = 1", "SELECT a\nFROM t\nJOIN -- b\n    u ON a = 1")]
    [InlineData(LayoutMode.Preserve, "SELECT a\nFROM t\nJOIN\nu ON a = 1\nJOIN v ON b = 1", "SELECT a\nFROM t\nJOIN\n    u ON a = 1\nJOIN v ON b = 1")]
    [InlineData(LayoutMode.Preserve, "SELECT a\nFROM t\nJOIN\n(u) ON a = 1", "SELECT a\nFROM t\nJOIN\n    (u) ON a = 1")]
    [InlineData(LayoutMode.Preserve, "SELECT a\nFROM t\nJOIN\nu ON a = 1 AND b = 2", "SELECT a\nFROM t\nJOIN\n    u\n    ON a = 1\n    AND b = 2")]
    public void TablesAreBroken(LayoutMode mode, string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default with { BreakJoinTables = mode }));
    }

    [Theory]
    [InlineData(LayoutMode.Multiline, "SELECT a\nFROM t\nJOIN u\nON a = 1\nJOIN v ON a = 1 AND b = 2", "SELECT a\nFROM t\nJOIN u ON a = 1\nJOIN v\n    ON a = 1\n    AND b = 2")]
    [InlineData(LayoutMode.Multiline, "SELECT a\nFROM t\nJOIN u ON a = CASE WHEN b = 1 THEN 2 END", "SELECT a\nFROM t\nJOIN u\n    ON a = CASE\n        WHEN b = 1 THEN 2\n    END")]
    [InlineData(LayoutMode.Multiline, "SELECT a\nFROM t\nJOIN u ON a = (SELECT 1)", "SELECT a\nFROM t\nJOIN u ON a = (\n    SELECT 1\n)")]
    [InlineData(LayoutMode.Multiline, "SELECT a\nFROM t\nJOIN u ON a\n= 1", "SELECT a\nFROM t\nJOIN u\n    ON a\n        = 1")]
    [InlineData(LayoutMode.Multiline, "SELECT a\nFROM t\nJOIN u ON a BETWEEN 1 AND 2", "SELECT a\nFROM t\nJOIN u ON a BETWEEN 1 AND 2")]
    [InlineData(LayoutMode.Multiline, "SELECT a\nFROM t\nJOIN u ON (a = 1)", "SELECT a\nFROM t\nJOIN u ON (a = 1)")]
    [InlineData(LayoutMode.Multiline, "SELECT a\nFROM t\nJOIN u ON (a = 1 AND b = 2)", "SELECT a\nFROM t\nJOIN u\n    ON (\n        a = 1\n        AND b = 2\n    )")]
    [InlineData(LayoutMode.Multiline, "SELECT a\nFROM t\nJOIN u ON (a = 1 AND b = 2) AND c = 3", "SELECT a\nFROM t\nJOIN u\n    ON (a = 1 AND b = 2)\n    AND c = 3")]
    [InlineData(LayoutMode.Multiline, "SELECT a\nFROM t\nJOIN u\nUSING (a, b)", "SELECT a\nFROM t\nJOIN u USING (a, b)")]
    [InlineData(LayoutMode.Always, "SELECT a\nFROM t\nJOIN u ON a = 1 JOIN v USING (b) CROSS JOIN w", "SELECT a\nFROM t\nJOIN u\n    ON a = 1\nJOIN v\n    USING (b)\nCROSS JOIN w")]
    [InlineData(LayoutMode.Always, "SELECT a\nFROM t\nJOIN u ON (a = 1)", "SELECT a\nFROM t\nJOIN u\n    ON (a = 1)")]
    [InlineData(LayoutMode.Always, "SELECT a\nFROM t\nJOIN u ON (a = 1 AND b = 2)", "SELECT a\nFROM t\nJOIN u\n    ON (\n        a = 1\n        AND b = 2\n    )")]
    [InlineData(LayoutMode.Never, "SELECT a\nFROM t\nJOIN u\nON a = 1\nAND b = 2", "SELECT a\nFROM t\nJOIN u ON a = 1\n    AND b = 2")]
    [InlineData(LayoutMode.Never, "SELECT a\nFROM t\nJOIN u\nON (a = 1 AND b = 2)", "SELECT a\nFROM t\nJOIN u ON (\n    a = 1\n    AND b = 2\n)")]
    [InlineData(LayoutMode.Never, "SELECT a\nFROM t\nJOIN u\nUSING (a)", "SELECT a\nFROM t\nJOIN u USING (a)")]
    [InlineData(LayoutMode.Preserve, "SELECT a\nFROM t\nJOIN u ON a = 1 AND b = 2\nJOIN v\nON c = 1", "SELECT a\nFROM t\nJOIN u ON a = 1\n    AND b = 2\nJOIN v\n    ON c = 1")]
    [InlineData(LayoutMode.Preserve, "SELECT a\nFROM t\nJOIN u ON\na = 1", "SELECT a\nFROM t\nJOIN u\n    ON a = 1")]
    [InlineData(LayoutMode.Preserve, "SELECT a\nFROM t\nJOIN u ON (\na = 1)", "SELECT a\nFROM t\nJOIN u ON (a = 1)")]
    [InlineData(LayoutMode.Preserve, "SELECT a\nFROM t\nJOIN u ON a = 1\nAND b = 2", "SELECT a\nFROM t\nJOIN u ON a = 1\n    AND b = 2")]
    [InlineData(LayoutMode.Preserve, "SELECT a\nFROM t\nJOIN u\nUSING (a)\nJOIN v USING\n(b)", "SELECT a\nFROM t\nJOIN u\n    USING (a)\nJOIN v USING (b)")]
    public void ConditionsAreBroken(LayoutMode mode, string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default with { BreakJoinConditions = mode }));
    }

    [Theory]
    [InlineData(LayoutMode.Multiline, "SELECT a\nFROM t\nJOIN u\nON a = 1\nJOIN v\nON a = 1 AND b = 2", "SELECT a\nFROM t\nJOIN u ON a = 1\nJOIN v ON\n    a = 1\n    AND b = 2")]
    [InlineData(LayoutMode.Multiline, "SELECT a\nFROM t\nJOIN u ON (a = 1)\nJOIN v ON (a = 1 AND b = 2)", "SELECT a\nFROM t\nJOIN u ON (a = 1)\nJOIN v ON (\n    a = 1\n    AND b = 2\n)")]
    [InlineData(LayoutMode.Multiline, "SELECT a\nFROM t\nJOIN u ON (a = 1 AND b = 2) AND c = 3", "SELECT a\nFROM t\nJOIN u ON\n    (a = 1 AND b = 2)\n    AND c = 3")]
    [InlineData(LayoutMode.Multiline, "SELECT a\nFROM t\nJOIN u\nUSING (a, b)", "SELECT a\nFROM t\nJOIN u USING (a, b)")]
    [InlineData(LayoutMode.Multiline, "SELECT a\nFROM t\nJOIN u ON /* b */ a = 1 AND b = 2", "SELECT a\nFROM t\nJOIN u ON /* b */\n    a = 1\n    AND b = 2")]
    [InlineData(LayoutMode.Multiline, "SELECT a\nFROM t\nJOIN u ON /* b */ (a = 1 AND b = 2)", "SELECT a\nFROM t\nJOIN u ON /* b */ (\n    a = 1\n    AND b = 2\n)")]
    [InlineData(LayoutMode.Multiline, "SELECT a\nFROM t\nJOIN u ON -- b\na = 1 AND b = 2", "SELECT a\nFROM t\nJOIN u ON -- b\n    a = 1\n    AND b = 2")]
    [InlineData(LayoutMode.Multiline, "SELECT a\nFROM t\nJOIN u\n-- b\nON a = 1 AND b = 2", "SELECT a\nFROM t\nJOIN u\n    -- b\n    ON a = 1\n    AND b = 2")]
    [InlineData(LayoutMode.Multiline, "SELECT a\nFROM t\nJOIN u ON a = (SELECT 1)", "SELECT a\nFROM t\nJOIN u ON a = (\n    SELECT 1\n)")]
    [InlineData(LayoutMode.Always, "SELECT a\nFROM t\nJOIN u ON a = 1 JOIN v ON (b = 1) JOIN w USING (c)", "SELECT a\nFROM t\nJOIN u ON\n    a = 1\nJOIN v ON (\n    b = 1\n)\nJOIN w USING (c)")]
    [InlineData(LayoutMode.Never, "SELECT a\nFROM t\nJOIN u\nON a = 1\nAND b = 2", "SELECT a\nFROM t\nJOIN u ON a = 1\n    AND b = 2")]
    [InlineData(LayoutMode.Preserve, "SELECT a\nFROM t\nJOIN u ON a = 1 AND b = 2\nJOIN v\nON c = 1\nJOIN w ON\nd = 1", "SELECT a\nFROM t\nJOIN u ON a = 1\n    AND b = 2\nJOIN v ON\n    c = 1\nJOIN w ON\n    d = 1")]
    [InlineData(LayoutMode.Preserve, "SELECT a\nFROM t\nJOIN u ON (a = 1 AND b = 2)\nJOIN v ON (\nc = 1)", "SELECT a\nFROM t\nJOIN u ON (\n    a = 1\n    AND b = 2\n)\nJOIN v ON (\n    c = 1\n)")]
    [InlineData(LayoutMode.Preserve, "SELECT a\nFROM t\nJOIN u ON (a = 1)", "SELECT a\nFROM t\nJOIN u ON (a = 1)")]
    [InlineData(LayoutMode.Always, "SELECT a\nFROM t\nJOIN (VALUES (1)) (b) ON (c)", "SELECT a\nFROM t\nJOIN (\n    VALUES (1)\n) (b) ON (\n    c\n)")]
    public void ConditionsFollowOn(LayoutMode mode, string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default with { BreakJoinConditions = mode, JoinOnPosition = TokenPosition.Trailing }));
    }

    [Fact]
    public void ConditionFollowsBrokenSubquery()
    {
        const string source = "SELECT a\nFROM t\nJOIN (VALUES (1)) (b) ON (c)";
        const string expected = "SELECT a\nFROM t\nJOIN (\n    VALUES (1)\n) (b) ON (\n    c\n)";
        var options = FormatterOptions.Default with
        {
            BreakJoinConditions = LayoutMode.Always,
            BreakSubqueries = LayoutMode.Never,
            JoinOnPosition = TokenPosition.Trailing,
            MaxLineLength = 24
        };

        Assert.Equal(expected, FormattingSource.Format(source, options));
    }

    [Theory]
    [InlineData("SELECT a\nFROM t JOIN u ON a = 1 LEFT JOIN v ON b = 1 AND c = 2\nWHERE d = 1", "SELECT a\nFROM t\n    JOIN u ON a = 1\n    LEFT JOIN v\n        ON b = 1\n        AND c = 2\nWHERE d = 1")]
    [InlineData("SELECT a\nFROM t\n  -- b\n  JOIN u ON a = 1", "SELECT a\nFROM t\n    -- b\n    JOIN u ON a = 1")]
    [InlineData("SELECT a\nFROM t\nJOIN u ON a = 1\n  -- b\nWHERE c = 1", "SELECT a\nFROM t\n    JOIN u ON a = 1\n        -- b\nWHERE c = 1")]
    [InlineData("SELECT a\nFROM t\nJOIN u ON a = 1\n-- b\nWHERE c = 1", "SELECT a\nFROM t\n    JOIN u ON a = 1\n-- b\nWHERE c = 1")]
    [InlineData("SELECT a\nFROM t\nJOIN u ON a = 1\n  -- b\nJOIN v ON c = 1", "SELECT a\nFROM t\n    JOIN u ON a = 1\n        -- b\n    JOIN v ON c = 1")]
    [InlineData("SELECT a\nFROM (t JOIN u ON a = 1\nJOIN v ON a = 1 AND b = 2) w", "SELECT a\nFROM (t JOIN u ON a = 1 JOIN v ON a = 1 AND b = 2) w")]
    [InlineData("SELECT a\nFROM t, u\nJOIN v ON a = 1", "SELECT a\nFROM\n    t,\n    u\n    JOIN v ON a = 1")]
    public void JoinsAreIndented(string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default with { IndentJoins = true }));
    }

    [Theory]
    [InlineData("SELECT a\nFROM t\nJOIN u -- b\nON a = 1", "SELECT a\nFROM t\nJOIN u -- b\n    ON a = 1")]
    [InlineData("SELECT a\nFROM t\nJOIN u /* b */\nON a = 1", "SELECT a\nFROM t\nJOIN u /* b */ ON a = 1")]
    [InlineData("SELECT a\nFROM t\nJOIN u\n-- b\nON a = 1", "SELECT a\nFROM t\nJOIN u\n    -- b\n    ON a = 1")]
    [InlineData("SELECT a\nFROM t\nJOIN u\n  -- b\n  c\nON a = 1", "SELECT a\nFROM t\nJOIN u\n        -- b\n        c ON a = 1")]
    [InlineData("SELECT a\nFROM t\nJOIN -- b\nu ON a = 1", "SELECT a\nFROM t\nJOIN -- b\n    u ON a = 1")]
    [InlineData("SELECT a\nFROM t\nJOIN\n-- b\nu ON a = 1", "SELECT a\nFROM t\nJOIN\n    -- b\n    u ON a = 1")]
    [InlineData("SELECT a\nFROM t\nJOIN u ON\n-- b\na = 1", "SELECT a\nFROM t\nJOIN u\n    ON\n        -- b\n        a = 1")]
    [InlineData("SELECT a\nFROM t\nJOIN u ON -- b\na = 1", "SELECT a\nFROM t\nJOIN u\n    ON -- b\n        a = 1")]
    [InlineData("SELECT a\nFROM t\nJOIN u ON -- b\na = 1 AND c = 2", "SELECT a\nFROM t\nJOIN u\n    ON -- b\n        a = 1\n    AND c = 2")]
    [InlineData("SELECT a\nFROM t\nJOIN u ON a = 1 -- b\nAND c = 2", "SELECT a\nFROM t\nJOIN u\n    ON a = 1 -- b\n    AND c = 2")]
    [InlineData("SELECT a\nFROM t\nJOIN u ON a = 1\n-- b\nAND c = 2", "SELECT a\nFROM t\nJOIN u\n    ON a = 1\n    -- b\n    AND c = 2")]
    [InlineData("SELECT a\nFROM t\nLEFT -- b\nJOIN u ON a = 1", "SELECT a\nFROM t\nLEFT -- b\n    JOIN u ON a = 1")]
    [InlineData("SELECT a\nFROM t\nLEFT\n-- b\nJOIN u ON a = 1", "SELECT a\nFROM t\nLEFT\n    -- b\n    JOIN u ON a = 1")]
    [InlineData("SELECT a\nFROM t\n-- b\nJOIN u ON a = 1", "SELECT a\nFROM t\n-- b\nJOIN u ON a = 1")]
    [InlineData("SELECT a\nFROM t\n  -- b\nJOIN u ON a = 1", "SELECT a\nFROM t\n    -- b\nJOIN u ON a = 1")]
    [InlineData("SELECT a\nFROM t\nJOIN u ON a = 1\n    -- b\nJOIN v ON c = 1\n-- d\nWHERE e = 1", "SELECT a\nFROM t\nJOIN u ON a = 1\n    -- b\nJOIN v ON c = 1\n-- d\nWHERE e = 1")]
    [InlineData("SELECT a\nFROM t\nJOIN u ON ( -- b\na = 1 AND c = 2)", "SELECT a\nFROM t\nJOIN u\n    ON ( -- b\n        a = 1\n        AND c = 2\n    )")]
    [InlineData("SELECT a\nFROM t\nJOIN u ON (a = 1 -- b\n)", "SELECT a\nFROM t\nJOIN u ON (\n    a = 1 -- b\n)")]
    [InlineData("SELECT a\nFROM t\nJOIN u ON (a = 1\n-- b\n)", "SELECT a\nFROM t\nJOIN u ON (\n    a = 1\n    -- b\n)")]
    [InlineData("SELECT a\nFROM t\nJOIN u ON ( -- b\na = 1\n)", "SELECT a\nFROM t\nJOIN u ON ( -- b\n    a = 1\n)")]
    public void CommentsAreKeptInJoins(string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default));
    }

    [Theory]
    [InlineData(LayoutMode.Never, "SELECT a\nFROM (t\nJOIN u ON a = 1) v", "SELECT a\nFROM (t JOIN u ON a = 1) v")]
    [InlineData(LayoutMode.Preserve, "SELECT a\nFROM (t JOIN u ON a = 1) v", "SELECT a\nFROM (t JOIN u ON a = 1) v")]
    [InlineData(LayoutMode.Preserve, "SELECT a\nFROM (\nt JOIN u ON a = 1 JOIN v ON a = 1 AND b = 2) w", "SELECT a\nFROM (\n    t\n    JOIN u ON a = 1\n    JOIN v\n        ON a = 1\n        AND b = 2\n) w")]
    [InlineData(LayoutMode.Preserve, "SELECT a\nFROM (\nt, u CROSS JOIN v)", "SELECT a\nFROM (\n    t, u\n    CROSS JOIN v\n)")]
    [InlineData(LayoutMode.Never, "SELECT a\nFROM ((SELECT 1) t JOIN u ON a = 1) v", "SELECT a\nFROM (\n    (\n        SELECT 1\n    ) t\n    JOIN u ON a = 1\n) v")]
    [InlineData(LayoutMode.Never, "SELECT a\nFROM (t JOIN (SELECT 1) u ON a = 1) v", "SELECT a\nFROM (\n    t\n    JOIN (\n        SELECT 1\n    ) u ON a = 1\n) v")]
    [InlineData(LayoutMode.Never, "SELECT a\nFROM t\nJOIN (u JOIN v -- b\nON a = 1) ON c = 1", "SELECT a\nFROM t\nJOIN (\n    u\n    JOIN v -- b\n        ON a = 1\n) ON c = 1")]
    public void JoinedTablesAreBroken(LayoutMode mode, string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default with { BreakParentheses = mode }));
    }

    [Theory]
    [InlineData("SELECT a\nFROM t\nJOIN u JOIN v ON a = 1 ON b = 1", "SELECT a\nFROM t\nJOIN u\nJOIN v ON a = 1 ON b = 1")]
    [InlineData("SELECT a\nFROM t\nJOIN u\nJOIN v\nON a = 1\nON b = 1", "SELECT a\nFROM t\nJOIN u\nJOIN v\n    ON a = 1\n        ON b = 1")]
    [InlineData("SELECT a\nFROM t\nJOIN u ON a = 1, v", "SELECT a\nFROM t\nJOIN u ON a = 1, v")]
    [InlineData("SELECT a\nFROM t\nJOIN u ON a = 1,\nv", "SELECT a\nFROM t\nJOIN u ON a = 1,\n        v")]
    [InlineData("UPDATE t\nSET a = 1\nFROM t\nJOIN u ON b = 1 AND c = 2", "UPDATE t\nSET a = 1\nFROM t\nJOIN u\n    ON b = 1\n    AND c = 2")]
    [InlineData("UPDATE t JOIN u ON b = 1\nSET a = 1", "UPDATE t\nJOIN u ON b = 1\nSET a = 1")]
    [InlineData("DELETE t\nFROM t\nJOIN u ON b = 1 AND c = 2", "DELETE t\nFROM t\nJOIN u\n    ON b = 1\n    AND c = 2")]
    public void NestedConditionsAreKept(string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default));
    }

    [Theory]
    [InlineData(LayoutMode.Always, TokenPosition.Leading, "SELECT a\nFROM t\nJOIN u ON OR a = 1 OR b = 2", "SELECT a\nFROM t\nJOIN u\n    ON OR a = 1 OR b = 2")]
    [InlineData(LayoutMode.Always, TokenPosition.Trailing, "SELECT a\nFROM t\nJOIN u ON OR a = 1 OR b = 2", "SELECT a\nFROM t\nJOIN u ON\n    OR a = 1 OR b = 2")]
    [InlineData(LayoutMode.Preserve, TokenPosition.Leading, "SELECT a\nFROM t\nJOIN\nu ON AND a = 1", "SELECT a\nFROM t\nJOIN u ON AND a = 1")]
    [InlineData(LayoutMode.Preserve, TokenPosition.Leading, "SELECT a\nFROM t\nJOIN u ON OR\na = 1\nOR b = 2", "SELECT a\nFROM t\nJOIN u ON\n    OR a = 1\n    OR b = 2")]
    [InlineData(LayoutMode.Preserve, TokenPosition.Leading, "SELECT a\nFROM t\nJOIN u\nON\nOR a = 1", "SELECT a\nFROM t\nJOIN u\n    ON OR a = 1")]
    [InlineData(LayoutMode.Preserve, TokenPosition.Trailing, "SELECT a\nFROM t\nJOIN u ON\nOR a = 1", "SELECT a\nFROM t\nJOIN u ON\n    OR a = 1")]
    [InlineData(LayoutMode.Preserve, TokenPosition.Trailing, "SELECT a\nFROM t\nJOIN u\nON OR a = 1", "SELECT a\nFROM t\nJOIN u ON\n    OR a = 1")]
    [InlineData(LayoutMode.Preserve, TokenPosition.Leading, "SELECT a\nFROM t\nJOIN u ON AND a = 1\nAND b = 2", "SELECT a\nFROM t\nJOIN u ON\n    AND a = 1\n    AND b = 2")]
    public void ConditionsBehindOperatorAreKept(LayoutMode mode, TokenPosition position, string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default with { BreakJoinConditions = mode, BreakConditions = LayoutMode.Preserve, JoinOnPosition = position }));
    }

    [Theory]
    [InlineData(LayoutMode.Always, TokenPosition.Leading, "SELECT a\nFROM t\nJOIN u ON ()", "SELECT a\nFROM t\nJOIN u\n    ON ()")]
    [InlineData(LayoutMode.Always, TokenPosition.Trailing, "SELECT a\nFROM t\nJOIN u ON ()", "SELECT a\nFROM t\nJOIN u ON\n    ()")]
    [InlineData(LayoutMode.Always, TokenPosition.Leading, "SELECT a\nFROM t\nJOIN u ON\nWHERE a = 1", "SELECT a\nFROM t\nJOIN u\n    ON\nWHERE a = 1")]
    [InlineData(LayoutMode.Always, TokenPosition.Trailing, "SELECT a\nFROM t\nJOIN u ON\nWHERE a = 1", "SELECT a\nFROM t\nJOIN u\n    ON\nWHERE a = 1")]
    [InlineData(LayoutMode.Preserve, TokenPosition.Trailing, "SELECT a\nFROM t\nJOIN u\nON\nWHERE a = 1", "SELECT a\nFROM t\nJOIN u\n    ON\nWHERE a = 1")]
    public void ConditionsAreEmpty(LayoutMode mode, TokenPosition position, string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default with { BreakJoinConditions = mode, JoinOnPosition = position }));
    }

    [Theory]
    [InlineData(LayoutMode.Never, "SELECT a\nFROM t\nJOIN u ON (b AND\n, c)", "SELECT a\nFROM t\nJOIN u ON (b AND, c)")]
    [InlineData(LayoutMode.Never, "SELECT a\nFROM t\nJOIN u ON (b = 1\nAND c = 2,)", "SELECT a\nFROM t\nJOIN u ON (b = 1 AND c = 2,)")]
    [InlineData(LayoutMode.Preserve, "SELECT a\nFROM t\nJOIN u ON (b AND\n, c)", "SELECT a\nFROM t\nJOIN u ON (\n    b AND,\n    c\n)")]
    [InlineData(LayoutMode.Preserve, "SELECT a\nFROM t\nJOIN u ON (b = 1 AND c = 2, d)", "SELECT a\nFROM t\nJOIN u ON (b = 1 AND c = 2, d)")]
    [InlineData(LayoutMode.Preserve, "SELECT a\nFROM t\nJOIN u ON (\nb = 1 AND c = 2, d)", "SELECT a\nFROM t\nJOIN u ON (\n    b = 1 AND c = 2,\n    d\n)")]
    public void ParenthesesWithCommaAreLists(LayoutMode mode, string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default with { BreakParentheses = mode }));
    }
}
