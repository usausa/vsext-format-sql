namespace BeaverKnife.FormatSql.Core.Formatting;

using BeaverKnife.FormatSql.Core.Options;

public sealed class MergeLayoutTests
{
    [Theory]
    [InlineData("MERGE INTO t USING u ON a = 1 WHEN MATCHED THEN DELETE", "MERGE INTO t USING u ON a = 1 WHEN MATCHED THEN DELETE")]
    [InlineData("MERGE INTO t USING u ON a = 1\nWHEN MATCHED THEN DELETE", "MERGE INTO t\nUSING u ON a = 1\nWHEN MATCHED THEN\n    DELETE")]
    [InlineData("MERGE t\nUSING u ON a = 1 WHEN MATCHED THEN DELETE;", "MERGE t\nUSING u ON a = 1\nWHEN MATCHED THEN\n    DELETE;")]
    [InlineData("MERGE TOP (1) PERCENT INTO t AS v WITH (HOLDLOCK)\nUSING u ON a = 1 WHEN MATCHED THEN DELETE", "MERGE TOP (1) PERCENT INTO t AS v WITH (HOLDLOCK)\nUSING u ON a = 1\nWHEN MATCHED THEN\n    DELETE")]
    [InlineData("MERGE INTO t\nUSING u ON a = 1 WHEN NOT MATCHED BY TARGET THEN INSERT DEFAULT VALUES WHEN NOT MATCHED BY SOURCE THEN DO NOTHING", "MERGE INTO t\nUSING u ON a = 1\nWHEN NOT MATCHED BY TARGET THEN\n    INSERT DEFAULT VALUES\nWHEN NOT MATCHED BY SOURCE THEN\n    DO NOTHING")]
    [InlineData("MERGE INTO t\nUSING u ON a = 1 WHEN MATCHED AND b = 1 THEN DELETE OUTPUT $action, inserted.a INTO v OPTION (RECOMPILE)", "MERGE INTO t\nUSING u ON a = 1\nWHEN MATCHED AND b = 1 THEN\n    DELETE\nOUTPUT\n    $action,\n    inserted.a\nINTO v\nOPTION (RECOMPILE)")]
    [InlineData("MERGE INTO t\nUSING u ON a = 1 WHEN MATCHED THEN DELETE RETURNING merge_action(), a", "MERGE INTO t\nUSING u ON a = 1\nWHEN MATCHED THEN\n    DELETE\nRETURNING\n    merge_action(),\n    a")]
    [InlineData("WITH v AS (SELECT 1\n) MERGE INTO t USING v ON a = 1 WHEN MATCHED THEN DELETE", "WITH v AS (\n    SELECT 1\n)\nMERGE INTO t\nUSING v ON a = 1\nWHEN MATCHED THEN\n    DELETE")]
    public void ClausesAreBroken(string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default));
    }

    [Theory]
    [InlineData("MERGE INTO t\nUSING (SELECT a FROM u) v ON a = 1\nWHEN MATCHED THEN DELETE", "MERGE INTO t\nUSING (\n    SELECT a\n    FROM u\n) v ON a = 1\nWHEN MATCHED THEN\n    DELETE")]
    [InlineData("MERGE INTO t\nUSING (VALUES (1), (2)) v (a) ON a = 1\nWHEN MATCHED THEN DELETE", "MERGE INTO t\nUSING (\n    VALUES\n        (1),\n        (2)\n) v (a) ON a = 1\nWHEN MATCHED THEN\n    DELETE")]
    [InlineData("MERGE INTO t\nUSING u ON a = 1 AND b = 2\nWHEN MATCHED THEN DELETE", "MERGE INTO t\nUSING u\n    ON a = 1\n    AND b = 2\nWHEN MATCHED THEN\n    DELETE")]
    [InlineData("MERGE INTO t\nUSING u ON (a = 1)\nWHEN MATCHED THEN DELETE", "MERGE INTO t\nUSING u ON (a = 1)\nWHEN MATCHED THEN\n    DELETE")]
    [InlineData("MERGE INTO t\nUSING u ON (a = 1 AND b = 2)\nWHEN MATCHED THEN DELETE", "MERGE INTO t\nUSING u\n    ON (\n        a = 1\n        AND b = 2\n    )\nWHEN MATCHED THEN\n    DELETE")]
    public void TablesAreJoined(string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default));
    }

    [Theory]
    [InlineData(LayoutMode.Multiline, ClosePosition.Outer, "MERGE INTO t\nUSING (SELECT b) v ON a IN (SELECT 1)\nWHEN MATCHED THEN DELETE", "MERGE INTO t\nUSING (\n    SELECT b\n) v ON a IN (SELECT 1)\nWHEN MATCHED THEN\n    DELETE")]
    [InlineData(LayoutMode.Always, ClosePosition.Inner, "MERGE INTO t\nUSING (SELECT b) v ON a = 1\nWHEN MATCHED THEN DELETE", "MERGE INTO t\nUSING (\n    SELECT b\n    ) v ON a = 1\nWHEN MATCHED THEN\n    DELETE")]
    public void TablesAreQueries(LayoutMode mode, ClosePosition close, string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default with { BreakSubqueries = mode, DerivedTableClosePosition = close }));
    }

    [Theory]
    [InlineData(LayoutMode.Never, "MERGE INTO t\nUSING u ON a = 1\nWHEN MATCHED THEN\nUPDATE SET a = 1,\nb = 2", "MERGE INTO t USING u ON a = 1 WHEN MATCHED THEN UPDATE SET a = 1, b = 2")]
    [InlineData(LayoutMode.Always, "MERGE INTO t USING u ON a = 1 WHEN MATCHED THEN UPDATE SET a = 1, b = 2 WHEN NOT MATCHED THEN INSERT (a) VALUES (1)", "MERGE INTO t\nUSING u ON a = 1\nWHEN MATCHED THEN\n    UPDATE\n    SET\n        a = 1,\n        b = 2\nWHEN NOT MATCHED THEN\n    INSERT (a)\n    VALUES (1)")]
    [InlineData(LayoutMode.Always, "MERGE INTO t USING u ON a = 1 WHEN MATCHED THEN DELETE", "MERGE INTO t\nUSING u ON a = 1\nWHEN MATCHED THEN\n    DELETE")]
    [InlineData(LayoutMode.Preserve, "MERGE INTO t\nUSING u ON a = 1\nWHEN MATCHED\nTHEN\nUPDATE SET a = 1, b = 2", "MERGE INTO t\nUSING u ON a = 1\nWHEN MATCHED THEN\n    UPDATE SET a = 1, b = 2")]
    [InlineData(LayoutMode.Preserve, "MERGE INTO t\nUSING u ON a = 1\nWHEN MATCHED THEN UPDATE\nSET a = 1, b = 2", "MERGE INTO t\nUSING u ON a = 1\nWHEN MATCHED THEN\n    UPDATE\n    SET\n        a = 1,\n        b = 2")]
    [InlineData(LayoutMode.Preserve, "MERGE INTO t\nUSING u ON a = 1\nWHEN MATCHED THEN UPDATE SET a = 1,\nb = 2", "MERGE INTO t\nUSING u ON a = 1\nWHEN MATCHED THEN\n    UPDATE\n    SET\n        a = 1,\n        b = 2")]
    [InlineData(LayoutMode.Preserve, "MERGE INTO t\nUSING u ON a = 1\nWHEN MATCHED THEN UPDATE SET a = (SELECT b\nFROM v)", "MERGE INTO t\nUSING u ON a = 1\nWHEN MATCHED THEN\n    UPDATE\n    SET a = (\n        SELECT b\n        FROM v\n    )")]
    [InlineData(LayoutMode.Preserve, "MERGE INTO t\nUSING u ON a = 1\nWHEN NOT MATCHED THEN INSERT (a) VALUES (1)", "MERGE INTO t\nUSING u ON a = 1\nWHEN NOT MATCHED THEN\n    INSERT (a) VALUES (1)")]
    [InlineData(LayoutMode.Preserve, "MERGE INTO t\nUSING u ON a = 1\nWHEN NOT MATCHED THEN INSERT\nVALUES (1)", "MERGE INTO t\nUSING u ON a = 1\nWHEN NOT MATCHED THEN\n    INSERT\n    VALUES (1)")]
    [InlineData(LayoutMode.Preserve, "MERGE INTO t\nUSING u ON a = 1\nWHEN NOT MATCHED THEN INSERT (a)\nVALUES (1), (2)", "MERGE INTO t\nUSING u ON a = 1\nWHEN NOT MATCHED THEN\n    INSERT (a)\n    VALUES\n        (1),\n        (2)")]
    [InlineData(LayoutMode.Preserve, "MERGE INTO t\nUSING u ON (a = 1)\nWHEN MATCHED THEN UPDATE SET a = 1\nWHERE b = 1 AND c = 2 DELETE WHERE d = 1\nWHEN NOT MATCHED THEN INSERT (a)\nVALUES (1) WHERE b = 1", "MERGE INTO t\nUSING u ON (a = 1)\nWHEN MATCHED THEN\n    UPDATE\n    SET a = 1\n    WHERE\n        b = 1\n        AND c = 2\n    DELETE\n    WHERE d = 1\nWHEN NOT MATCHED THEN\n    INSERT (a)\n    VALUES (1)\n    WHERE b = 1")]
    [InlineData(LayoutMode.Preserve, "MERGE INTO t\nUSING u ON a = 1\nWHEN MATCHED THEN\nDELETE\nOUTPUT $action", "MERGE INTO t\nUSING u ON a = 1\nWHEN MATCHED THEN\n    DELETE\nOUTPUT $action")]
    [InlineData(LayoutMode.Never, "MERGE INTO t USING u ON a = 1 WHEN NOT MATCHED THEN INSERT (b) VALUES (1) WHERE c IN (1111111111, 2222222222, 3333333333, 4444444444)", "MERGE INTO t\nUSING u ON a = 1\nWHEN NOT MATCHED THEN\n    INSERT (b) VALUES (1) WHERE c IN (1111111111, 2222222222, 3333333333, 4444444444)")]
    public void ActionsAreBroken(LayoutMode mode, string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default with { BreakStatements = mode }));
    }

    [Theory]
    [InlineData(LayoutMode.Always, "MERGE INTO t\nUSING u ON a = 1\nWHEN MATCHED\nAND b = 1 AND c = 2\nTHEN DELETE", "MERGE INTO t\nUSING u ON a = 1\nWHEN MATCHED AND b = 1 AND c = 2 THEN\n    DELETE")]
    [InlineData(LayoutMode.Always, "MERGE INTO t\nUSING u ON a = 1\nWHEN MATCHED AND (b = 1 OR c = 2) THEN DELETE", "MERGE INTO t\nUSING u ON a = 1\nWHEN MATCHED AND (b = 1 OR c = 2) THEN\n    DELETE")]
    [InlineData(LayoutMode.Always, "MERGE INTO t\nUSING u ON a = 1\nWHEN MATCHED AND b IN (SELECT 1\nFROM v) AND c = 2 THEN DELETE", "MERGE INTO t\nUSING u ON a = 1\nWHEN MATCHED\n    AND b IN (\n        SELECT 1\n        FROM v\n    )\n    AND c = 2\nTHEN\n    DELETE")]
    [InlineData(LayoutMode.Always, "MERGE INTO t\nUSING u ON a = 1\nWHEN MATCHED AND b = CASE WHEN c = 1 THEN 2 WHEN c = 2 THEN 3 END THEN DELETE", "MERGE INTO t\nUSING u ON a = 1\nWHEN MATCHED\n    AND b = CASE\n        WHEN c = 1 THEN 2\n        WHEN c = 2 THEN 3\n    END\nTHEN\n    DELETE")]
    [InlineData(LayoutMode.Never, "MERGE INTO t\nUSING u ON a = 1\nWHEN MATCHED\nAND b = 1\nTHEN DELETE", "MERGE INTO t\nUSING u ON a = 1\nWHEN MATCHED AND b = 1 THEN\n    DELETE")]
    [InlineData(LayoutMode.Never, "MERGE INTO t\nUSING u ON a = 1\nWHEN MATCHED AND b IN (SELECT 1\nFROM v) AND c = 2 THEN DELETE", "MERGE INTO t\nUSING u ON a = 1\nWHEN MATCHED\n    AND b IN (\n        SELECT 1\n        FROM v\n    )\n    AND c = 2\nTHEN\n    DELETE")]
    [InlineData(LayoutMode.Preserve, "MERGE INTO t\nUSING u ON a = 1\nWHEN MATCHED\nAND b = 1 AND c = 2 THEN DELETE", "MERGE INTO t\nUSING u ON a = 1\nWHEN MATCHED\n    AND b = 1\n    AND c = 2\nTHEN\n    DELETE")]
    [InlineData(LayoutMode.Preserve, "MERGE INTO t\nUSING u ON a = 1\nWHEN MATCHED AND b = 1\nAND c = 2 THEN DELETE", "MERGE INTO t\nUSING u ON a = 1\nWHEN MATCHED\n    AND b = 1\n    AND c = 2\nTHEN\n    DELETE")]
    [InlineData(LayoutMode.Preserve, "MERGE INTO t\nUSING u ON a = 1\nWHEN MATCHED AND b = 1 AND c = 2\nTHEN DELETE", "MERGE INTO t\nUSING u ON a = 1\nWHEN MATCHED AND b = 1 AND c = 2 THEN\n    DELETE")]
    [InlineData(LayoutMode.Preserve, "MERGE INTO t\nUSING u ON a = 1\nWHEN MATCHED AND b IN (SELECT 1\nFROM v) AND c = 2 THEN DELETE", "MERGE INTO t\nUSING u ON a = 1\nWHEN MATCHED\n    AND b IN (\n        SELECT 1\n        FROM v\n    )\n    AND c = 2\nTHEN\n    DELETE")]
    [InlineData(LayoutMode.Preserve, "MERGE INTO t\nUSING u ON a = 1\nWHEN MATCHED AND b IN (SELECT 1) AND c = 2\nTHEN DELETE", "MERGE INTO t\nUSING u ON a = 1\nWHEN MATCHED\n    AND b IN (\n        SELECT 1\n    )\n    AND c = 2\nTHEN\n    DELETE")]
    [InlineData(LayoutMode.Preserve, "MERGE INTO t\nUSING u ON a = 1\nWHEN MATCHED AND b =\n1 AND c = 2 THEN DELETE", "MERGE INTO t\nUSING u ON a = 1\nWHEN MATCHED AND b = 1 AND c = 2 THEN\n    DELETE")]
    [InlineData(LayoutMode.Preserve, "MERGE INTO t\nUSING u ON a = 1\nWHEN NOT\nMATCHED BY\nSOURCE THEN DELETE", "MERGE INTO t\nUSING u ON a = 1\nWHEN NOT MATCHED BY SOURCE THEN\n    DELETE")]
    [InlineData(LayoutMode.Preserve, "MERGE INTO t\nUSING u ON a = 1\nWHEN MATCHED\nAND b = 1 AND c = 2\n;", "MERGE INTO t\nUSING u ON a = 1\nWHEN MATCHED\n    AND b = 1\n    AND c = 2;")]
    [InlineData(LayoutMode.Preserve, "MERGE INTO t\nUSING u ON a = 1\nWHEN MATCHED\nAND b = 1 -- b\n;", "MERGE INTO t\nUSING u ON a = 1\nWHEN MATCHED\n    AND b = 1 -- b\n;")]
    public void ConditionsAreBroken(LayoutMode mode, string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default with { BreakConditions = mode }));
    }

    [Theory]
    [InlineData("MERGE INTO t\nUSING u ON a = 1\nWHEN MATCHED\nAND b = 1 AND c = 2 THEN DELETE", "MERGE INTO t\nUSING u ON a = 1\nWHEN MATCHED AND\n    b = 1 AND\n    c = 2\nTHEN\n    DELETE")]
    [InlineData("MERGE INTO t\nUSING u ON a = 1\nWHEN MATCHED AND b = 1 AND c = 2 THEN DELETE", "MERGE INTO t\nUSING u ON a = 1\nWHEN MATCHED AND b = 1 AND c = 2 THEN\n    DELETE")]
    public void OperatorsEndConditions(string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default with { BreakConditions = LayoutMode.Preserve, LogicalOperatorPosition = TokenPosition.Trailing }));
    }

    [Theory]
    [InlineData(43, "MERGE INTO t\nUSING u ON a = 1\nWHEN MATCHED AND bbbbbb = 1 AND cc = 2 THEN\nDELETE", "MERGE INTO t\nUSING u ON a = 1\nWHEN MATCHED AND bbbbbb = 1 AND cc = 2 THEN\n    DELETE")]
    [InlineData(42, "MERGE INTO t\nUSING u ON a = 1\nWHEN MATCHED AND bbbbbb = 1 AND cc = 2 THEN\nDELETE", "MERGE INTO t\nUSING u ON a = 1\nWHEN MATCHED\n    AND bbbbbb = 1\n    AND cc = 2\nTHEN\n    DELETE")]
    [InlineData(30, "MERGE INTO t\nUSING u ON a = 1\nWHEN NOT MATCHED BY SOURCE AND a = 1 THEN\nDELETE", "MERGE INTO t\nUSING u ON a = 1\nWHEN NOT MATCHED BY SOURCE\n    AND a = 1\nTHEN\n    DELETE")]
    [InlineData(20, "MERGE INTO t\nUSING u ON a = 1\nWHEN NOT MATCHED BY SOURCE THEN\nDELETE", "MERGE INTO t\nUSING u ON a = 1\nWHEN NOT MATCHED BY SOURCE THEN\n    DELETE")]
    [InlineData(30, "MERGE INTO t\nUSING u ON a = 1\nWHEN MATCHED AND b IN (111111, 222222, 333333) THEN\nDELETE", "MERGE INTO t\nUSING u ON a = 1\nWHEN MATCHED\n    AND b IN (\n        111111,\n        222222,\n        333333\n    )\nTHEN\n    DELETE")]
    [InlineData(30, "MERGE INTO t\nUSING u ON a = 1\nWHEN MATCHED THEN UPDATE SET a = 1111, b = 22", "MERGE INTO t\nUSING u ON a = 1\nWHEN MATCHED THEN\n    UPDATE\n    SET\n        a = 1111,\n        b = 22")]
    [InlineData(31, "MERGE INTO t\nUSING u ON a = 1\nWHEN MATCHED THEN UPDATE SET a = 1111, b = 22", "MERGE INTO t\nUSING u ON a = 1\nWHEN MATCHED THEN\n    UPDATE SET a = 1111, b = 22")]
    [InlineData(30, "MERGE INTO t\nUSING u ON a = 1\nWHEN NOT MATCHED THEN INSERT (aaaaaaaa, bbbbbbbb) VALUES (1, 2)", "MERGE INTO t\nUSING u ON a = 1\nWHEN NOT MATCHED THEN\n    INSERT (aaaaaaaa, bbbbbbbb) VALUES (1, 2)")]
    [InlineData(24, "MERGE INTO t\nUSING u ON aaaaa = 1 AND bbbbb = 2\nWHEN MATCHED THEN DELETE", "MERGE INTO t\nUSING u\n    ON aaaaa = 1\n    AND bbbbb = 2\nWHEN MATCHED THEN\n    DELETE")]
    [InlineData(30, "MERGE INTO t USING u ON a = 1 WHEN NOT MATCHED THEN INSERT (b) VALUES (1)", "MERGE INTO t\nUSING u ON a = 1\nWHEN NOT MATCHED THEN\n    INSERT (b) VALUES (1)")]
    [InlineData(30, "MERGE INTO t\nUSING u ON a = 1\nWHEN NOT MATCHED THEN INSERT (b) VALUES (f(11111111, 22222222))", "MERGE INTO t\nUSING u ON a = 1\nWHEN NOT MATCHED THEN\n    INSERT (b) VALUES (f(11111111, 22222222))")]
    [InlineData(30, "MERGE INTO t\nUSING u ON a = 1\nWHEN NOT MATCHED THEN INSERT (b) VALUES (1) WHERE c IN (111111, 222222)", "MERGE INTO t\nUSING u ON a = 1\nWHEN NOT MATCHED THEN\n    INSERT (b) VALUES (1) WHERE c IN (111111, 222222)")]
    public void LongConditionsAreSplit(int maxLineLength, string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default with { MaxLineLength = maxLineLength }));
    }

    [Theory]
    [InlineData("MERGE INTO t\nUSING u ON a = 1\nWHEN NOT MATCHED AND bbbbb = 1 AND cc = 2 THEN INSERT\nVALUES (1)", "MERGE INTO t\nUSING u ON a = 1\nWHEN NOT MATCHED\n    AND bbbbb = 1\n    AND cc = 2\nTHEN\n    INSERT\n    VALUES (1)")]
    [InlineData("MERGE INTO t\nUSING u ON a = 1\nWHEN NOT MATCHED AND bbbbb = 1 AND cc = 2 THEN INSERT VALUES (1\n)", "MERGE INTO t\nUSING u ON a = 1\nWHEN NOT MATCHED\n    AND bbbbb = 1\n    AND cc = 2\nTHEN\n    INSERT\n    VALUES (1)")]
    [InlineData("MERGE INTO t\nUSING u ON a = 1\nWHEN NOT MATCHED AND bbbbb = 1 AND cc = 2 THEN\nINSERT VALUES (1)", "MERGE INTO t\nUSING u ON a = 1\nWHEN NOT MATCHED\n    AND bbbbb = 1\n    AND cc = 2\nTHEN\n    INSERT VALUES (1)")]
    public void ValuesStayBehindLongConditions(string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default with { MaxLineLength = 30, BreakInsertTables = LayoutMode.Preserve }));
    }

    [Theory]
    [InlineData("MERGE INTO t -- b\nUSING u ON a = 1\nWHEN MATCHED THEN\nDELETE", "MERGE INTO t -- b\nUSING u ON a = 1\nWHEN MATCHED THEN\n    DELETE")]
    [InlineData("MERGE INTO -- b\nt\nUSING -- c\nu ON a = 1\nWHEN MATCHED THEN\nDELETE", "MERGE INTO -- b\n    t\nUSING -- c\n    u ON a = 1\nWHEN MATCHED THEN\n    DELETE")]
    [InlineData("MERGE INTO t\nUSING u ON a = 1\n-- b\nWHEN MATCHED THEN\nDELETE", "MERGE INTO t\nUSING u ON a = 1\n-- b\nWHEN MATCHED THEN\n    DELETE")]
    [InlineData("MERGE INTO t\nUSING u ON a = 1\nWHEN -- b\nMATCHED THEN\nDELETE", "MERGE INTO t\nUSING u ON a = 1\nWHEN -- b\n    MATCHED THEN\n    DELETE")]
    [InlineData("MERGE INTO t\nUSING u ON a = 1\nWHEN MATCHED -- b\nTHEN\nDELETE", "MERGE INTO t\nUSING u ON a = 1\nWHEN MATCHED -- b\nTHEN\n    DELETE")]
    [InlineData("MERGE INTO t\nUSING u ON a = 1\nWHEN MATCHED -- b\nAND b = 1 -- c\nTHEN\nDELETE", "MERGE INTO t\nUSING u ON a = 1\nWHEN MATCHED -- b\n    AND b = 1 -- c\nTHEN\n    DELETE")]
    [InlineData("MERGE INTO t\nUSING u ON a = 1\nWHEN MATCHED\n-- b\nAND b = 1 THEN\nDELETE", "MERGE INTO t\nUSING u ON a = 1\nWHEN MATCHED\n    -- b\n    AND b = 1\nTHEN\n    DELETE")]
    [InlineData("MERGE INTO t\nUSING u ON a = 1\nWHEN MATCHED AND b = 1 /* b */ AND c = 1 THEN\nDELETE", "MERGE INTO t\nUSING u ON a = 1\nWHEN MATCHED AND b = 1 /* b */ AND c = 1 THEN\n    DELETE")]
    [InlineData("MERGE INTO t\nUSING u ON a = 1\nWHEN MATCHED THEN -- b\nDELETE", "MERGE INTO t\nUSING u ON a = 1\nWHEN MATCHED THEN -- b\n    DELETE")]
    [InlineData("MERGE INTO t\nUSING u ON a = 1\nWHEN MATCHED THEN /* b */ DELETE", "MERGE INTO t\nUSING u ON a = 1\nWHEN MATCHED THEN /* b */\n    DELETE")]
    [InlineData("MERGE INTO t\nUSING u ON a = 1\nWHEN MATCHED THEN\n-- b\nDELETE", "MERGE INTO t\nUSING u ON a = 1\nWHEN MATCHED THEN\n    -- b\n    DELETE")]
    [InlineData("MERGE INTO t\nUSING u ON a = 1\nWHEN MATCHED THEN\nDELETE -- b\nWHEN NOT MATCHED THEN\nINSERT VALUES (1)", "MERGE INTO t\nUSING u ON a = 1\nWHEN MATCHED THEN\n    DELETE -- b\nWHEN NOT MATCHED THEN\n    INSERT VALUES (1)")]
    [InlineData("MERGE INTO t\nUSING u ON a = 1\nWHEN MATCHED THEN\n    DELETE\n-- b\nWHEN NOT MATCHED THEN\n    INSERT VALUES (1)", "MERGE INTO t\nUSING u ON a = 1\nWHEN MATCHED THEN\n    DELETE\n-- b\nWHEN NOT MATCHED THEN\n    INSERT VALUES (1)")]
    [InlineData("MERGE INTO t\nUSING u ON a = 1\nWHEN MATCHED THEN\n    DELETE\n    -- b\nWHEN NOT MATCHED THEN\n    INSERT VALUES (1)", "MERGE INTO t\nUSING u ON a = 1\nWHEN MATCHED THEN\n    DELETE\n    -- b\nWHEN NOT MATCHED THEN\n    INSERT VALUES (1)")]
    [InlineData("MERGE INTO t\nUSING u ON a = 1\nWHEN MATCHED THEN\n    UPDATE\n    SET\n        a = 1\n        -- b\nWHEN NOT MATCHED THEN\n    INSERT VALUES (1)", "MERGE INTO t\nUSING u ON a = 1\nWHEN MATCHED THEN\n    UPDATE\n    SET a = 1\n        -- b\nWHEN NOT MATCHED THEN\n    INSERT VALUES (1)")]
    [InlineData("MERGE INTO t\nUSING u ON a = 1\nWHEN MATCHED THEN\nDELETE\n-- b\n;", "MERGE INTO t\nUSING u ON a = 1\nWHEN MATCHED THEN\n    DELETE\n-- b\n;")]
    public void CommentsAreKeptInMerges(string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default));
    }

    [Theory]
    [InlineData(LayoutMode.Always, "MERGE INTO t\nUSING u ON a = 1\n/*% if (b) { */ WHEN MATCHED THEN\nDELETE /*% } */\nWHEN NOT MATCHED THEN\nINSERT VALUES (1)", "MERGE INTO t\nUSING u ON a = 1\n/*% if (b) { */\nWHEN MATCHED THEN\n    DELETE\n/*% } */\nWHEN NOT MATCHED THEN\n    INSERT VALUES (1)")]
    [InlineData(LayoutMode.Always, "MERGE INTO t\nUSING u ON a = 1\nWHEN MATCHED /*% if (b) { */ AND b = 1 /*% } */ THEN\nDELETE", "MERGE INTO t\nUSING u ON a = 1\nWHEN MATCHED\n/*% if (b) { */\n    AND b = 1\n/*% } */\nTHEN\n    DELETE")]
    [InlineData(LayoutMode.Always, "MERGE INTO t\nUSING u ON a = 1\nWHEN MATCHED THEN /*% if (b) { */ DELETE /*% } */", "MERGE INTO t\nUSING u ON a = 1\nWHEN MATCHED THEN\n/*% if (b) { */\n    DELETE\n/*% } */")]
    [InlineData(LayoutMode.Always, "MERGE INTO t\nUSING u ON a = 1\n/*% if (b) { */ WHEN MATCHED THEN DELETE /*% } else { */ WHEN MATCHED THEN UPDATE SET a = 1 /*% } */", "MERGE INTO t\nUSING u ON a = 1\n/*% if (b) { */\nWHEN MATCHED THEN\n    DELETE\n/*% } else { */\nWHEN MATCHED THEN\n    UPDATE SET a = 1\n/*% } */")]
    [InlineData(LayoutMode.Preserve, "MERGE INTO t\nUSING u ON a = 1\nWHEN MATCHED THEN /*% if (b) { */\nINSERT VALUES (1) /*% } */", "MERGE INTO t\nUSING u ON a = 1\nWHEN MATCHED THEN\n    /*% if (b) { */ INSERT VALUES (1) /*% } */")]
    [InlineData(LayoutMode.Preserve, "MERGE INTO t\nUSING u ON a = 1\nWHEN MATCHED /*% if (b) { */ AND b = 1 /*% } */ THEN\nDELETE", "MERGE INTO t\nUSING u ON a = 1\nWHEN MATCHED /*% if (b) { */ AND b = 1 /*% } */ THEN\n    DELETE")]
    public void DirectivesAreKeptInMerges(LayoutMode mode, string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default with { BreakDirectives = mode }));
    }

    [Theory]
    [InlineData("MERGE", "MERGE")]
    [InlineData("MERGE INTO\nt", "MERGE INTO t")]
    [InlineData("MERGE INTO t\nUSING", "MERGE INTO t\nUSING")]
    [InlineData("MERGE INTO t\nUSING u ON", "MERGE INTO t\nUSING u ON")]
    [InlineData("MERGE INTO t\nUSING u ON a = 1 WHEN", "MERGE INTO t\nUSING u ON a = 1 WHEN")]
    [InlineData("MERGE INTO t\nUSING u ON a = 1 WHEN MATCHED", "MERGE INTO t\nUSING u ON a = 1\nWHEN MATCHED")]
    [InlineData("MERGE INTO t\nUSING u ON a = 1 WHEN MATCHED THEN", "MERGE INTO t\nUSING u ON a = 1\nWHEN MATCHED THEN")]
    [InlineData("MERGE INTO t\nUSING u ON a = 1 WHEN MATCHED THEN\n-- b", "MERGE INTO t\nUSING u ON a = 1\nWHEN MATCHED THEN\n-- b")]
    [InlineData("MERGE INTO t\nUSING u ON a = 1 WHEN MATCHED THEN\n  -- b", "MERGE INTO t\nUSING u ON a = 1\nWHEN MATCHED THEN\n    -- b")]
    [InlineData("MERGE INTO t\nUSING u ON a = 1 WHEN MATCHED THEN\n-- b\n  -- c", "MERGE INTO t\nUSING u ON a = 1\nWHEN MATCHED THEN\n-- b\n    -- c")]
    [InlineData("MERGE INTO t\nUSING u ON a = 1 WHEN MATCHED THEN\n/*% } */\n  -- b\nWHEN NOT MATCHED THEN DELETE", "MERGE INTO t\nUSING u ON a = 1\nWHEN MATCHED THEN\n/*% } */\n    -- b\nWHEN NOT MATCHED THEN\n    DELETE")]
    [InlineData("MERGE INTO t\nUSING u ON a = 1 WHEN NOT MATCHED THEN VALUES (1)", "MERGE INTO t\nUSING u ON a = 1\nWHEN NOT MATCHED THEN\n    VALUES (1)")]
    [InlineData("MERGE INTO t\nUSING u ON a = 1 WHEN MATCHED THEN\nOUTPUT $action", "MERGE INTO t\nUSING u ON a = 1\nWHEN MATCHED THEN\nOUTPUT $action")]
    [InlineData("MERGE INTO t\nUSING u ON a = 1 WHEN MATCHED THEN\nWHEN NOT MATCHED THEN DELETE", "MERGE INTO t\nUSING u ON a = 1\nWHEN MATCHED THEN\nWHEN NOT MATCHED THEN\n    DELETE")]
    [InlineData("MERGE INTO t\nWHEN MATCHED THEN DELETE", "MERGE INTO t\nWHEN MATCHED THEN\n    DELETE")]
    [InlineData("MERGE INTO t\nUSING u ON a = 1\nWHEN NOT MATCHED THEN\nVALUES (\n1\n)", "MERGE INTO t\nUSING u ON a = 1\nWHEN NOT MATCHED THEN\n    VALUES (1)")]
    [InlineData("MERGE INTO t\nUSING u ON a = 1 WHEN MATCHED AND THEN DELETE", "MERGE INTO t\nUSING u ON a = 1\nWHEN MATCHED AND THEN\n    DELETE")]
    [InlineData("MERGE INTO t\nUSING u ON a = 1 WHEN MATCHED THEN UPDATE\nSET", "MERGE INTO t\nUSING u ON a = 1\nWHEN MATCHED THEN\n    UPDATE\n    SET")]
    [InlineData("MERGE INTO t\nUSING u ON a = 1 WHEN MATCHED AND b = 1", "MERGE INTO t\nUSING u ON a = 1\nWHEN MATCHED AND b = 1")]
    [InlineData("MERGE INTO t\nUSING u ON a = 1\nWHEN MATCHED AND c#\nOUTPUT $action", "MERGE INTO t\nUSING u ON a = 1\nWHEN MATCHED AND c#\nOUTPUT $action")]
    [InlineData("MERGE INTO t\nUSING u ON a = 1\nWHEN MATCHED AND c#\nTHEN DELETE", "MERGE INTO t\nUSING u ON a = 1\nWHEN MATCHED\n    AND c#\nTHEN\n    DELETE")]
    public void UnfinishedMergesAreFormatted(string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default));
    }
}
