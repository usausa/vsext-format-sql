namespace BeaverKnife.FormatSql.Core.Formatting;

using BeaverKnife.FormatSql.Core.Options;

public sealed class InsertLayoutTests
{
    [Theory]
    [InlineData(LayoutMode.Never, "INSERT INTO\nt\n(a)\nVALUES\n(1)", "INSERT INTO t (a)\nVALUES (1)")]
    [InlineData(LayoutMode.Never, "INSERT INTO t (a) VALUES (1),\n(2)", "INSERT INTO t (a)\nVALUES\n    (1),\n    (2)")]
    [InlineData(LayoutMode.Never, "INSERT t\nVALUES (1)", "INSERT t\nVALUES (1)")]
    [InlineData(LayoutMode.Never, "INSERT INTO t\nDEFAULT VALUES\nRETURNING a", "INSERT INTO t DEFAULT VALUES\nRETURNING a")]
    [InlineData(LayoutMode.Never, "INSERT OR REPLACE INTO t AS u\n(a) VALUES (1)", "INSERT OR REPLACE INTO t AS u (a)\nVALUES (1)")]
    [InlineData(LayoutMode.Never, "INSERT TOP (1) PERCENT INTO t WITH (TABLOCK)(a) OUTPUT inserted.a\nVALUES (1)", "INSERT TOP (1) PERCENT INTO t WITH (TABLOCK) (a)\nOUTPUT inserted.a\nVALUES (1)")]
    [InlineData(LayoutMode.Never, "INSERT INTO t PARTITION (p) (a) OVERRIDING SYSTEM VALUE\nVALUES (1)", "INSERT INTO t PARTITION (p) (a) OVERRIDING SYSTEM VALUE\nVALUES (1)")]
    [InlineData(LayoutMode.Never, "INSERT INTO (SELECT a\nFROM t) VALUES (1)", "INSERT INTO (\n    SELECT a\n    FROM t\n)\nVALUES (1)")]
    [InlineData(LayoutMode.Always, "INSERT INTO t (a)\nVALUES (1)", "INSERT INTO\n    t (a)\nVALUES\n    (1)")]
    [InlineData(LayoutMode.Always, "INSERT INTO t (a) VALUES (1),\n(2)", "INSERT INTO\n    t (a)\nVALUES\n    (1),\n    (2)")]
    [InlineData(LayoutMode.Always, "INSERT INTO t\nDEFAULT VALUES", "INSERT INTO\n    t DEFAULT VALUES")]
    [InlineData(LayoutMode.Always, "INSERT INTO t (a)\nOUTPUT inserted.a\nVALUES (1)", "INSERT INTO\n    t (a)\nOUTPUT inserted.a\nVALUES\n    (1)")]
    [InlineData(LayoutMode.Always, "INSERT INTO t\nSELECT a\nFROM u", "INSERT INTO\n    t\nSELECT a\nFROM u")]
    [InlineData(LayoutMode.Always, "INSERT INTO (SELECT a\nFROM t) VALUES (1)", "INSERT INTO (\n    SELECT a\n    FROM t\n)\nVALUES\n    (1)")]
    [InlineData(LayoutMode.Always, "MERGE INTO t\nUSING u ON a = 1\nWHEN NOT MATCHED THEN\nINSERT (a)\nVALUES (1)", "MERGE INTO\n    t\nUSING u ON a = 1\nWHEN NOT MATCHED THEN\n    INSERT (a)\n    VALUES\n        (1)")]
    [InlineData(LayoutMode.Always, "VALUES (1)\nORDER BY a", "VALUES\n    (1)\nORDER BY a")]
    [InlineData(LayoutMode.Preserve, "INSERT INTO\nt\n(a)\nVALUES (1)", "INSERT INTO\n    t (a)\nVALUES\n    (1)")]
    [InlineData(LayoutMode.Preserve, "INSERT INTO\nt (a) VALUES (1)", "INSERT INTO\n    t (a)\nVALUES\n    (1)")]
    [InlineData(LayoutMode.Preserve, "INSERT INTO\nt (a)\nOUTPUT inserted.a\nVALUES (1)", "INSERT INTO\n    t (a)\nOUTPUT inserted.a\nVALUES\n    (1)")]
    [InlineData(LayoutMode.Preserve, "INSERT INTO\nt (a)\nVALUES (1), (2)", "INSERT INTO\n    t (a)\nVALUES\n    (1),\n    (2)")]
    [InlineData(LayoutMode.Preserve, "INSERT INTO t\n(a)\nVALUES (1)", "INSERT INTO t (a)\nVALUES (1)")]
    [InlineData(LayoutMode.Preserve, "INSERT INTO t\n(a, b) VALUES (1, 2)", "INSERT INTO t (a, b)\nVALUES (1, 2)")]
    [InlineData(LayoutMode.Preserve, "INSERT INTO t (a)\nVALUES\n(1)", "INSERT INTO t (a)\nVALUES\n    (1)")]
    [InlineData(LayoutMode.Preserve, "INSERT INTO t (a)\nVALUES (1)", "INSERT INTO t (a)\nVALUES (1)")]
    [InlineData(LayoutMode.Preserve, "INSERT INTO t (a) VALUES\n(1)", "INSERT INTO t (a) VALUES\n    (1)")]
    [InlineData(LayoutMode.Preserve, "INSERT INTO t (a) VALUES (1),\n(2)", "INSERT INTO t (a) VALUES\n    (1),\n    (2)")]
    [InlineData(LayoutMode.Preserve, "INSERT INTO t (a) VALUES (1)\nRETURNING a", "INSERT INTO t (a) VALUES (1)\nRETURNING a")]
    [InlineData(LayoutMode.Preserve, "INSERT INTO t (a) VALUES ((SELECT 1\nFROM u))", "INSERT INTO t (a) VALUES (\n    (\n        SELECT 1\n        FROM u\n    )\n)")]
    [InlineData(LayoutMode.Preserve, "WITH v AS (SELECT 1\n) INSERT INTO t (a) VALUES (1)", "WITH v AS (\n    SELECT 1\n)\nINSERT INTO t (a) VALUES (1)")]
    [InlineData(LayoutMode.Preserve, "INSERT INTO t\nDEFAULT VALUES", "INSERT INTO t DEFAULT VALUES")]
    [InlineData(LayoutMode.Preserve, "INSERT INTO\nDEFAULT VALUES", "INSERT INTO DEFAULT VALUES")]
    [InlineData(LayoutMode.Preserve, "INSERT INTO\n(SELECT a FROM t) VALUES (1)", "INSERT INTO (\n    SELECT a\n    FROM t\n) VALUES (1)")]
    [InlineData(LayoutMode.Preserve, "MERGE INTO\nt\nUSING u ON a = 1\nWHEN NOT MATCHED THEN INSERT\n(a) VALUES (1)", "MERGE INTO\n    t\nUSING u ON a = 1\nWHEN NOT MATCHED THEN\n    INSERT (a)\n    VALUES (1)")]
    [InlineData(LayoutMode.Preserve, "VALUES\n(1)\nORDER BY a", "VALUES\n    (1)\nORDER BY a")]
    [InlineData(LayoutMode.Preserve, "INSERT INTO t (a, b\n) VALUES (1)", "INSERT INTO t (a, b)\nVALUES (1)")]
    [InlineData(LayoutMode.Preserve, "SELECT 1;\nINSERT INTO t (a, b\n) VALUES (1)", "SELECT 1;\nINSERT INTO t (a, b)\nVALUES (1)")]
    [InlineData(LayoutMode.Preserve, "INSERT INTO\nt (a) OUTPUT inserted.a INTO @x VALUES (1)", "INSERT INTO\n    t (a)\nOUTPUT inserted.a\nINTO @x\nVALUES\n    (1)")]
    [InlineData(LayoutMode.Preserve, "INSERT INTO t\nVALUES", "INSERT INTO t\nVALUES")]
    public void TablesAreBroken(LayoutMode mode, string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default with { BreakInsertTables = mode }));
    }

    [Theory]
    [InlineData(LayoutMode.Never, LayoutMode.Always, "INSERT INTO t (a)\nVALUES (1)", "INSERT INTO t\n    (a)\nVALUES\n    (1)")]
    [InlineData(LayoutMode.Never, LayoutMode.Always, "INSERT INTO\nt (a) VALUES (1),\n(2)", "INSERT INTO t\n    (a)\nVALUES\n    (1),\n    (2)")]
    [InlineData(LayoutMode.Never, LayoutMode.Always, "INSERT INTO t (a) VALUES (1)", "INSERT INTO t (a) VALUES (1)")]
    [InlineData(LayoutMode.Never, LayoutMode.Always, "INSERT INTO t\nVALUES (1)", "INSERT INTO t\nVALUES\n    (1)")]
    [InlineData(LayoutMode.Never, LayoutMode.Always, "INSERT INTO t\nDEFAULT VALUES", "INSERT INTO t DEFAULT VALUES")]
    [InlineData(LayoutMode.Never, LayoutMode.Always, "INSERT INTO t ()\nVALUES ()", "INSERT INTO t\n    ()\nVALUES\n    ()")]
    [InlineData(LayoutMode.Never, LayoutMode.Always, "INSERT INTO t (a)\nSELECT a\nFROM u", "INSERT INTO t\n    (a)\nSELECT a\nFROM u")]
    [InlineData(LayoutMode.Never, LayoutMode.Always, "INSERT INTO t AS u (a)\nOUTPUT inserted.a\nVALUES (1)", "INSERT INTO t AS u\n    (a)\nOUTPUT inserted.a\nVALUES\n    (1)")]
    [InlineData(LayoutMode.Never, LayoutMode.Always, "INSERT INTO t WITH (TABLOCK) (a)\nVALUES (1)", "INSERT INTO t WITH (TABLOCK)\n    (a)\nVALUES\n    (1)")]
    [InlineData(LayoutMode.Never, LayoutMode.Always, "INSERT INTO t (a) OVERRIDING SYSTEM VALUE\nVALUES (1)", "INSERT INTO t\n    (a) OVERRIDING SYSTEM VALUE\nVALUES\n    (1)")]
    [InlineData(LayoutMode.Never, LayoutMode.Always, "INSERT INTO t /* b */ (a)\nVALUES (1)", "INSERT INTO t /* b */\n    (a)\nVALUES\n    (1)")]
    [InlineData(LayoutMode.Never, LayoutMode.Always, "INSERT INTO t -- b\n(a)\nVALUES (1)", "INSERT INTO t -- b\n    (a)\nVALUES\n    (1)")]
    [InlineData(LayoutMode.Never, LayoutMode.Always, "MERGE INTO t\nUSING u ON a = 1\nWHEN NOT MATCHED THEN\nINSERT (a)\nVALUES (1)", "MERGE INTO t\nUSING u ON a = 1\nWHEN NOT MATCHED THEN\n    INSERT (a)\n    VALUES\n        (1)")]
    [InlineData(LayoutMode.Never, LayoutMode.Always, "MERGE INTO t\nUSING u ON a = 1\nWHEN NOT MATCHED THEN\nINSERT /* b */ (a)\nVALUES (1)", "MERGE INTO t\nUSING u ON a = 1\nWHEN NOT MATCHED THEN\n    INSERT /* b */ (a)\n    VALUES\n        (1)")]
    [InlineData(LayoutMode.Never, LayoutMode.Always, "VALUES (1)\nORDER BY a", "VALUES\n    (1)\nORDER BY a")]
    [InlineData(LayoutMode.Always, LayoutMode.Always, "INSERT INTO t (a)\nVALUES (1)", "INSERT INTO\n    t\n    (a)\nVALUES\n    (1)")]
    [InlineData(LayoutMode.Preserve, LayoutMode.Always, "INSERT INTO\nt (a) VALUES (1)", "INSERT INTO\n    t\n    (a)\nVALUES\n    (1)")]
    [InlineData(LayoutMode.Always, LayoutMode.Preserve, "INSERT INTO t\n(a) VALUES (1)", "INSERT INTO\n    t\n    (a)\nVALUES\n    (1)")]
    [InlineData(LayoutMode.Always, LayoutMode.Preserve, "INSERT INTO t (a)\nVALUES (1)", "INSERT INTO\n    t (a)\nVALUES\n    (1)")]
    [InlineData(LayoutMode.Never, LayoutMode.Preserve, "INSERT INTO\nt (a) VALUES (1)", "INSERT INTO t (a)\nVALUES (1)")]
    [InlineData(LayoutMode.Never, LayoutMode.Preserve, "INSERT INTO t\n(a)\nVALUES (1)", "INSERT INTO t\n    (a)\nVALUES (1)")]
    [InlineData(LayoutMode.Never, LayoutMode.Preserve, "INSERT INTO t (a)\nVALUES\n(1)", "INSERT INTO t (a)\nVALUES\n    (1)")]
    [InlineData(LayoutMode.Preserve, LayoutMode.Preserve, "INSERT INTO\nt\n(a)\nVALUES (1)", "INSERT INTO\n    t\n    (a)\nVALUES\n    (1)")]
    [InlineData(LayoutMode.Preserve, LayoutMode.Preserve, "INSERT INTO t\n(a, b) VALUES (1, 2)", "INSERT INTO t\n    (a, b) VALUES (1, 2)")]
    [InlineData(LayoutMode.Preserve, LayoutMode.Preserve, "MERGE INTO\nt\nUSING u ON a = 1\nWHEN NOT MATCHED THEN INSERT\n(a) VALUES (1)", "MERGE INTO\n    t\nUSING u ON a = 1\nWHEN NOT MATCHED THEN\n    INSERT\n        (a) VALUES (1)")]
    public void ColumnsAreBroken(LayoutMode tables, LayoutMode columns, string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default with { BreakInsertTables = tables, BreakInsertColumns = columns }));
    }

    [Theory]
    [InlineData(LayoutMode.Always, "INSERT INTO t (a, b)\nVALUES (1, 2)", "INSERT INTO t (\n    a,\n    b\n) VALUES (\n    1,\n    2\n)")]
    [InlineData(LayoutMode.Preserve, "INSERT INTO t\n(\na)\nVALUES (1)", "INSERT INTO t (\n    a\n)\nVALUES\n    (1)")]
    [InlineData(LayoutMode.Preserve, "INSERT INTO t (a)\nVALUES (\n1)", "INSERT INTO t\n    (a)\nVALUES\n    (\n        1\n    )")]
    public void VerticalColumnsStayOnTables(LayoutMode lists, string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default with { BreakInsertColumns = LayoutMode.Always, BreakInsertLists = lists }));
    }

    [Theory]
    [InlineData(24, "INSERT INTO t (aaaaaaaa,\nbbbbbbbb)\nVALUES (1, 2)", "INSERT INTO t\n    (aaaaaaaa, bbbbbbbb)\nVALUES\n    (1, 2)")]
    [InlineData(23, "INSERT INTO t (aaaaaaaa,\nbbbbbbbb)\nVALUES (1, 2)", "INSERT INTO t (\n    aaaaaaaa,\n    bbbbbbbb\n)\nVALUES\n    (1, 2)")]
    [InlineData(23, "INSERT INTO t (aaaaaaaa, bbbbbbbb)\nVALUES (1, 2)", "INSERT INTO t\n    (aaaaaaaa, bbbbbbbb)\nVALUES\n    (1, 2)")]
    [InlineData(16, "INSERT INTO t WITH (\na,\nb) (c, d, e,\nffff)\nVALUES (1)", "INSERT INTO t WITH (\n    a,\n    b\n) (\n    c,\n    d,\n    e,\n    ffff\n)\nVALUES\n    (1)")]
    [InlineData(24, "INSERT INTO t\n/* c */ (aaaaaa,\nbbbbbb)\nVALUES (1)", "INSERT INTO t\n    /* c */ (\n        aaaaaa,\n        bbbbbb\n    )\nVALUES\n    (1)")]
    [InlineData(28, "INSERT INTO t\n/* c */ (aaaaaa,\nbbbbbb)\nVALUES (1)", "INSERT INTO t\n    /* c */ (aaaaaa, bbbbbb)\nVALUES\n    (1)")]
    [InlineData(24, "INSERT INTO t /* c */ (aaaaaa,\nbbbbbb)\nVALUES (1)", "INSERT INTO t /* c */\n    (aaaaaa, bbbbbb)\nVALUES\n    (1)")]
    public void LongColumnsAreBroken(int maxLineLength, string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default with { MaxLineLength = maxLineLength, BreakInsertColumns = LayoutMode.Always }));
    }

    [Theory]
    [InlineData(LayoutMode.Never, "INSERT INTO t (a) VALUES (1)", "INSERT INTO t (a)\nVALUES (1)")]
    [InlineData(LayoutMode.Always, "INSERT INTO t (a) VALUES (1)", "INSERT INTO\n    t (a)\nVALUES\n    (1)")]
    [InlineData(LayoutMode.Preserve, "INSERT INTO t (a) VALUES (1)", "INSERT INTO t (a)\nVALUES (1)")]
    [InlineData(LayoutMode.Preserve, "INSERT INTO t (a) VALUES (1), (2)", "INSERT INTO t (a)\nVALUES\n    (1),\n    (2)")]
    [InlineData(LayoutMode.Preserve, "INSERT INTO t (a) VALUES (1) RETURNING a", "INSERT INTO t (a)\nVALUES (1)\nRETURNING a")]
    [InlineData(LayoutMode.Never, "INSERT INTO t (a) SELECT 1", "INSERT INTO t (a)\nSELECT 1")]
    [InlineData(LayoutMode.Preserve, "WITH v AS (SELECT 1) INSERT INTO t (a) VALUES (1)", "WITH v AS (\n    SELECT 1\n)\nINSERT INTO t (a)\nVALUES (1)")]
    [InlineData(LayoutMode.Preserve, "SELECT 1;\nINSERT INTO t (a) VALUES (1) RETURNING a", "SELECT 1;\nINSERT INTO t (a)\nVALUES (1)\nRETURNING a")]
    public void OneLineInsertsAreSplit(LayoutMode tables, string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default with { BreakStatements = LayoutMode.Always, BreakInsertTables = tables }));
    }

    [Theory]
    [InlineData(LayoutMode.Never, "INSERT INTO t (\na,\nb\n)\nVALUES (\n1,\n2\n)", "INSERT INTO t (a, b)\nVALUES (1, 2)")]
    [InlineData(LayoutMode.Never, "INSERT INTO t (a,\nb)\nVALUES (1, 2)", "INSERT INTO t (a, b)\nVALUES (1, 2)")]
    [InlineData(LayoutMode.Never, "INSERT INTO t (a, b)\nVALUES (1, (SELECT 2))", "INSERT INTO t (a, b)\nVALUES (\n    1,\n    (\n        SELECT 2\n    )\n)")]
    [InlineData(LayoutMode.Always, "INSERT INTO t (a, b)\nVALUES (1, 2)", "INSERT INTO t (\n    a,\n    b\n) VALUES (\n    1,\n    2\n)")]
    [InlineData(LayoutMode.Always, "INSERT INTO t (a)\nVALUES (1)", "INSERT INTO t (\n    a\n) VALUES (\n    1\n)")]
    [InlineData(LayoutMode.Always, "INSERT INTO t ()\nVALUES ()", "INSERT INTO t ()\nVALUES ()")]
    [InlineData(LayoutMode.Always, "INSERT INTO t (a, b)\nVALUES (1, 2), (3, 4)", "INSERT INTO t (\n    a,\n    b\n)\nVALUES\n    (1, 2),\n    (3, 4)")]
    [InlineData(LayoutMode.Always, "INSERT INTO t\nVALUES (1, 2)", "INSERT INTO t\nVALUES (\n    1,\n    2\n)")]
    [InlineData(LayoutMode.Always, "INSERT INTO t (a, b)\nSELECT 1, 2", "INSERT INTO t (\n    a,\n    b\n)\nSELECT\n    1,\n    2")]
    [InlineData(LayoutMode.Always, "INSERT INTO t (a)\nOUTPUT inserted.a\nVALUES (1)", "INSERT INTO t (\n    a\n)\nOUTPUT inserted.a\nVALUES (\n    1\n)")]
    [InlineData(LayoutMode.Always, "INSERT INTO t (a) VALUES (1) RETURNING a", "INSERT INTO t (a) VALUES (1) RETURNING a")]
    [InlineData(LayoutMode.Always, "INSERT INTO t (a)\nVALUES (1)\nRETURNING a", "INSERT INTO t (\n    a\n) VALUES (\n    1\n)\nRETURNING a")]
    [InlineData(LayoutMode.Always, "MERGE INTO t\nUSING u ON a = 1\nWHEN NOT MATCHED THEN\nINSERT (a, b)\nVALUES (1, 2)", "MERGE INTO t\nUSING u ON a = 1\nWHEN NOT MATCHED THEN\n    INSERT (\n        a,\n        b\n    ) VALUES (\n        1,\n        2\n    )")]
    [InlineData(LayoutMode.Always, "VALUES (1, 2)\nORDER BY a", "VALUES (1, 2)\nORDER BY a")]
    [InlineData(LayoutMode.Preserve, "INSERT INTO t (\na, b)\nVALUES (1, 2)", "INSERT INTO t (\n    a,\n    b\n)\nVALUES (1, 2)")]
    [InlineData(LayoutMode.Preserve, "INSERT INTO t (a, b\n)\nVALUES (1, 2)", "INSERT INTO t (\n    a,\n    b\n)\nVALUES (1, 2)")]
    [InlineData(LayoutMode.Preserve, "INSERT INTO t (a, b)\nVALUES (1,\n2)", "INSERT INTO t (a, b)\nVALUES (\n    1,\n    2\n)")]
    [InlineData(LayoutMode.Preserve, "INSERT INTO t (a,\nb)\nVALUES (\n1, 2)", "INSERT INTO t (\n    a,\n    b\n) VALUES (\n    1,\n    2\n)")]
    [InlineData(LayoutMode.Preserve, "INSERT INTO t (a, b)\nVALUES (1, 2), (3,\n4)", "INSERT INTO t (a, b)\nVALUES\n    (1, 2),\n    (\n        3,\n        4\n    )")]
    [InlineData(LayoutMode.Always, "INSERT INTO t ()\nVALUES (), ()", "INSERT INTO t ()\nVALUES\n    (),\n    ()")]
    [InlineData(LayoutMode.Always, "INSERT INTO t ( /* b */ )\nVALUES ( -- c\n)", "INSERT INTO t (/* b */)\nVALUES ( -- c\n)")]
    [InlineData(LayoutMode.Preserve, "INSERT INTO t (a\n+ b)\nVALUES (1)", "INSERT INTO t (\n    a\n        + b\n)\nVALUES (1)")]
    [InlineData(LayoutMode.Preserve, "INSERT INTO t (\n)\nVALUES (\n)", "INSERT INTO t ()\nVALUES ()")]
    [InlineData(LayoutMode.Always, "INSERT INTO t\nOUTPUT inserted.a INTO @x\nVALUES (1, 2)", "INSERT INTO t\nOUTPUT inserted.a\nINTO @x\nVALUES (\n    1,\n    2\n)")]
    [InlineData(LayoutMode.Always, "INSERT INTO t\nVALUES ROW(1, 2)", "INSERT INTO t\nVALUES ROW(\n    1,\n    2\n)")]
    [InlineData(LayoutMode.Always, "INSERT INTO t\nVALUES f(1, 2)", "INSERT INTO t\nVALUES f(1, 2)")]
    public void ListsAreBroken(LayoutMode mode, string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default with { BreakInsertLists = mode }));
    }

    [Theory]
    [InlineData(LayoutMode.Never, "INSERT INTO t (a, b)\nVALUES (1, 2)", "INSERT INTO t (\n    a,\n    b\n) VALUES (\n    1,\n    2\n)")]
    [InlineData(LayoutMode.Preserve, "INSERT INTO t (a, b)\nVALUES (1, 2)", "INSERT INTO t (\n    a,\n    b\n) VALUES (\n    1,\n    2\n)")]
    [InlineData(LayoutMode.Never, "INSERT INTO t (a, b)\nVALUES (1, 2),\n(3, 4)", "INSERT INTO t (\n    a,\n    b\n)\nVALUES\n    (1, 2), (3, 4)")]
    [InlineData(LayoutMode.Preserve, "INSERT INTO t (a, b)\nVALUES (1, 2), (3, 4)", "INSERT INTO t (\n    a,\n    b\n)\nVALUES\n    (1, 2), (3, 4)")]
    [InlineData(LayoutMode.Preserve, "INSERT INTO t (a, b)\nVALUES (1, 2),\n(3, 4)", "INSERT INTO t (\n    a,\n    b\n)\nVALUES\n    (1, 2),\n    (3, 4)")]
    [InlineData(LayoutMode.Preserve, "INSERT INTO t\nSELECT f(1, (SELECT 2))", "INSERT INTO t\nSELECT f(\n    1, (\n        SELECT 2\n    )\n)")]
    public void ListsAreVertical(LayoutMode items, string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default with { BreakInsertLists = LayoutMode.Always, BreakListItems = items }));
    }

    [Theory]
    [InlineData("INSERT INTO t (a, b)\nVALUES (1, f(\n2))", "INSERT INTO t (a, b)\nVALUES (\n    1, f(\n        2\n    )\n)")]
    [InlineData("INSERT INTO t (a, b)\nVALUES (1,\nf(\n2))", "INSERT INTO t (a, b)\nVALUES (\n    1,\n    f(\n        2\n    )\n)")]
    public void ItemsKeepLineBreaks(string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default with { BreakInsertLists = LayoutMode.Preserve, BreakListItems = LayoutMode.Preserve, BreakParentheses = LayoutMode.Preserve }));
    }

    [Theory]
    [InlineData(LayoutMode.Always, LayoutMode.Always, "INSERT INTO t (a, b)\nVALUES (1, 2)", "INSERT INTO\n    t (\n        a,\n        b\n    )\nVALUES\n    (\n        1,\n        2\n    )")]
    [InlineData(LayoutMode.Always, LayoutMode.Preserve, "INSERT INTO t (\na)\nVALUES (1)", "INSERT INTO\n    t (\n        a\n    )\nVALUES\n    (1)")]
    [InlineData(LayoutMode.Preserve, LayoutMode.Always, "INSERT INTO t (a, b)\nVALUES (1, 2)", "INSERT INTO t (\n    a,\n    b\n)\nVALUES (\n    1,\n    2\n)")]
    [InlineData(LayoutMode.Preserve, LayoutMode.Always, "INSERT INTO t (a, b) VALUES (1, 2)\nRETURNING a", "INSERT INTO t (\n    a,\n    b\n) VALUES (\n    1,\n    2\n)\nRETURNING a")]
    [InlineData(LayoutMode.Preserve, LayoutMode.Always, "INSERT INTO t\n(a, b)\nVALUES (1, 2)", "INSERT INTO t (\n    a,\n    b\n)\nVALUES (\n    1,\n    2\n)")]
    [InlineData(LayoutMode.Preserve, LayoutMode.Always, "INSERT INTO\nt\n(a, b)\nVALUES (1, 2)", "INSERT INTO\n    t (\n        a,\n        b\n    )\nVALUES\n    (\n        1,\n        2\n    )")]
    [InlineData(LayoutMode.Preserve, LayoutMode.Preserve, "INSERT INTO t\n(\na) VALUES (1)", "INSERT INTO t (\n    a\n) VALUES (1)")]
    [InlineData(LayoutMode.Preserve, LayoutMode.Preserve, "INSERT INTO t (a) VALUES (\n1)", "INSERT INTO t (a) VALUES (\n    1\n)")]
    public void ListsAndTablesAreCombined(LayoutMode tables, LayoutMode lists, string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default with { BreakInsertTables = tables, BreakInsertLists = lists }));
    }

    [Theory]
    [InlineData(LayoutMode.Never, "INSERT INTO t (a, b)\nVALUES (1, 2), (3, 4)", "INSERT INTO t (a, b)\nVALUES\n    (1, 2)\n    , (3, 4)")]
    [InlineData(LayoutMode.Preserve, "INSERT INTO t (a, b) VALUES (1, 2),\n(3, 4)", "INSERT INTO t (a, b) VALUES\n    (1, 2)\n    , (3, 4)")]
    public void CommasLeadRows(LayoutMode mode, string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default with { BreakInsertTables = mode, CommaPosition = TokenPosition.Leading }));
    }

    [Theory]
    [InlineData("INSERT INTO t (a) SELECT a\nFROM u", "INSERT INTO t (a)\nSELECT a\nFROM u")]
    [InlineData("INSERT INTO t (a) (SELECT a\nFROM u)", "INSERT INTO t (a)\n(\n    SELECT a\n    FROM u\n)")]
    [InlineData("INSERT INTO t ((SELECT a\nFROM u))", "INSERT INTO t\n(\n    (\n        SELECT a\n        FROM u\n    )\n)")]
    [InlineData("INSERT INTO t (a) SELECT 1\nUNION ALL SELECT 2 ORDER BY a", "INSERT INTO t (a)\nSELECT 1\nUNION ALL\nSELECT 2\nORDER BY a")]
    [InlineData("INSERT INTO t (a) WITH v AS (SELECT 1\n) SELECT a FROM v", "INSERT INTO t (a)\nWITH v AS (\n    SELECT 1\n)\nSELECT a\nFROM v")]
    [InlineData("INSERT INTO t WITH (TABLOCK) SELECT a\nFROM u", "INSERT INTO t WITH (TABLOCK)\nSELECT a\nFROM u")]
    [InlineData("INSERT INTO t SET a = 1,\nb = 2", "INSERT INTO t\nSET\n    a = 1,\n    b = 2")]
    [InlineData("INSERT INTO t (a) exec p @a = 1,\n@b = 2", "INSERT INTO t (a)\nEXEC p @a = 1,\n    @b = 2")]
    [InlineData("INSERT INTO t EXECUTE dbo.p\n@a = 1, @b = 2 OUTPUT", "INSERT INTO t\nEXECUTE dbo.p\n    @a = 1, @b = 2 OUTPUT")]
    [InlineData("INSERT INTO t (a) EXEC ('SELECT 1')\nAT s", "INSERT INTO t (a)\nEXEC ('SELECT 1')\n        AT s")]
    [InlineData("INSERT INTO t (a) -- b\nEXEC p -- c\n@a = 1", "INSERT INTO t (a) -- b\nEXEC p -- c\n    @a = 1")]
    [InlineData("INSERT INTO t (a)\nSELECT /*+ b */", "INSERT INTO t (a)\nSELECT /*+ b */")]
    [InlineData("INSERT INTO t (a)\nSELECT a\nFROM u\nON CONFLICT DO NOTHING", "INSERT INTO t (a)\nSELECT a\nFROM u\nON CONFLICT DO NOTHING")]
    public void QueriesFollowTables(string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default));
    }

    [Theory]
    [InlineData("insert into t (a)\nvalues (1) on conflict (a) do update Name = 1, Type = 2", "INSERT INTO t (a)\nVALUES (1)\nON CONFLICT (a) DO UPDATE\n    Name = 1,\n    Type = 2")]
    [InlineData("insert into t (a)\nvalues (1) on conflict Name do nothing", "INSERT INTO t (a)\nVALUES (1)\nON CONFLICT Name DO NOTHING")]
    public void UnfinishedConflictsKeepNames(string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default));
    }

    [Theory]
    [InlineData("INSERT INTO t (a)\nOUTPUT inserted.a INTO @b\nVALUES (1)", "INSERT INTO t (a)\nOUTPUT inserted.a\nINTO @b\nVALUES (1)")]
    [InlineData("INSERT INTO t (a)\nVALUES (1)\nRETURNING a INTO :b", "INSERT INTO t (a)\nVALUES (1)\nRETURNING a\nINTO :b")]
    [InlineData("INSERT INTO t (a)\nVALUES (1)\nRETURNING a, b INTO :c, :d", "INSERT INTO t (a)\nVALUES (1)\nRETURNING\n    a,\n    b\nINTO :c, :d")]
    [InlineData("UPDATE t SET a = 1\nRETURNING a INTO :b", "UPDATE t\nSET a = 1\nRETURNING a\nINTO :b")]
    public void ReturnedRowsAreStored(string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default));
    }

    [Theory]
    [InlineData("INSERT -- b\nINTO t\nVALUES (1)", "INSERT -- b\n    INTO t\nVALUES (1)")]
    [InlineData("INSERT INTO -- b\nt\nVALUES (1)", "INSERT INTO -- b\n    t\nVALUES (1)")]
    [InlineData("INSERT INTO\n-- b\nt\nVALUES (1)", "INSERT INTO\n    -- b\n    t\nVALUES (1)")]
    [InlineData("INSERT INTO t -- b\n(a)\nVALUES (1)", "INSERT INTO t -- b\n    (a)\nVALUES (1)")]
    [InlineData("INSERT INTO t\n-- b\n(a)\nVALUES (1)", "INSERT INTO t\n    -- b\n    (a)\nVALUES (1)")]
    [InlineData("INSERT INTO t /* b */ (a)\nVALUES (1)", "INSERT INTO t /* b */ (a)\nVALUES (1)")]
    [InlineData("INSERT INTO t (a) -- b\nVALUES (1)", "INSERT INTO t (a) -- b\nVALUES (1)")]
    [InlineData("INSERT INTO t (a)\n-- b\nVALUES (1)", "INSERT INTO t (a)\n-- b\nVALUES (1)")]
    [InlineData("INSERT INTO t (a)\n  -- b\nVALUES (1)", "INSERT INTO t (a)\n    -- b\nVALUES (1)")]
    [InlineData("INSERT INTO t (a, -- b\nc)\nVALUES (1, 2)", "INSERT INTO t (\n    a, -- b\n    c\n)\nVALUES (1, 2)")]
    [InlineData("INSERT INTO t (a)\nVALUES -- b\n(1)", "INSERT INTO t (a)\nVALUES -- b\n    (1)")]
    [InlineData("INSERT INTO t (a)\nVALUES\n-- b\n(1)", "INSERT INTO t (a)\nVALUES\n    -- b\n    (1)")]
    [InlineData("INSERT INTO t (a)\nVALUES /* b */ (1)", "INSERT INTO t (a)\nVALUES /* b */ (1)")]
    [InlineData("INSERT INTO t (a)\nVALUES ( -- b\n1)", "INSERT INTO t (a)\nVALUES ( -- b\n    1\n)")]
    [InlineData("INSERT INTO t (a)\nVALUES (1), -- b\n(2) -- c", "INSERT INTO t (a)\nVALUES\n    (1), -- b\n    (2) -- c")]
    [InlineData("INSERT INTO t (a)\nVALUES (1)\n-- b\n, (2)", "INSERT INTO t (a)\nVALUES\n    (1)\n    -- b\n    , (2)")]
    [InlineData("INSERT INTO t (a)\nVALUES (1)\n-- b\nRETURNING a", "INSERT INTO t (a)\nVALUES (1)\n-- b\nRETURNING a")]
    [InlineData("INSERT INTO t (a)\nVALUES -- b\n(1), (2)", "INSERT INTO t (a)\nVALUES -- b\n    (1),\n    (2)")]
    public void CommentsAreKeptInInserts(string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default));
    }

    [Theory]
    [InlineData(LayoutMode.Never, "INSERT INTO t (a) -- b\nVALUES (1)", "INSERT INTO t (\n    a\n) -- b\nVALUES (\n    1\n)")]
    [InlineData(LayoutMode.Never, "INSERT INTO t (a)\n-- b\nVALUES (1)", "INSERT INTO t (\n    a\n)\n-- b\nVALUES (\n    1\n)")]
    [InlineData(LayoutMode.Never, "INSERT INTO t (a)\n/* b */ VALUES (1)", "INSERT INTO t (\n    a\n)\n/* b */ VALUES (\n    1\n)")]
    [InlineData(LayoutMode.Never, "INSERT INTO t (a)\nVALUES -- b\n(1)", "INSERT INTO t (\n    a\n) VALUES -- b\n    (\n        1\n    )")]
    [InlineData(LayoutMode.Preserve, "INSERT INTO t (a) /* b */ VALUES (1)\nRETURNING a", "INSERT INTO t (\n    a\n) /* b */ VALUES (\n    1\n)\nRETURNING a")]
    [InlineData(LayoutMode.Preserve, "INSERT INTO t (a) VALUES (1)\n-- b\nRETURNING a", "INSERT INTO t (\n    a\n) VALUES (\n    1\n)\n-- b\nRETURNING a")]
    public void CommentsSeparateValues(LayoutMode mode, string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default with { BreakInsertTables = mode, BreakInsertLists = LayoutMode.Always }));
    }

    [Theory]
    [InlineData(30, "INSERT INTO t (aaaaaaaaaa, bbbbbbbbbb) VALUES (1, 2)", "INSERT INTO t (aaaaaaaaaa, bbbbbbbbbb) VALUES (1, 2)")]
    [InlineData(30, "INSERT INTO t (aaaaaaaaaa, bbbbbbbbbb) VALUES (1, 2) ON CONFLICT DO NOTHING", "INSERT INTO t (aaaaaaaaaa, bbbbbbbbbb) VALUES (1, 2) ON CONFLICT DO NOTHING")]
    [InlineData(30, "INSERT INTO t (aaaaaaaaaa, bbbbbbbbbb)\nVALUES (1111111111, 2222222222222222)", "INSERT INTO t (aaaaaaaaaa, bbbbbbbbbb)\nVALUES (1111111111, 2222222222222222)")]
    [InlineData(30, "INSERT INTO t (a)\nVALUES (1111111111, f(2222222222, 3333333333))", "INSERT INTO t (a)\nVALUES (1111111111, f(2222222222, 3333333333))")]
    [InlineData(28, "INSERT INTO t (\naaaaaa,\nbbbbbb)\nVALUES (1, 2)", "INSERT INTO t (\n    aaaaaa,\n    bbbbbb\n)\nVALUES (1, 2)")]
    [InlineData(27, "INSERT INTO t (\naaaaaa,\nbbbbbb)\nVALUES (1, 2)", "INSERT INTO t (\n    aaaaaa,\n    bbbbbb\n)\nVALUES (1, 2)")]
    [InlineData(27, "INSERT INTO t (\naaaaaa,\nbbbbbb)\nVALUES (\n1111111111,\n2222222222)", "INSERT INTO t (\n    aaaaaa,\n    bbbbbb\n) VALUES (\n    1111111111,\n    2222222222\n)")]
    [InlineData(27, "INSERT INTO t (\naaaaaa,\nbbbbbb)\nVALUES (\n1111111111,\n2222222222), (3, 4)", "INSERT INTO t (\n    aaaaaa,\n    bbbbbb\n)\nVALUES\n    (\n        1111111111,\n        2222222222\n    ),\n    (3, 4)")]
    [InlineData(30, "INSERT INTO t (a, b) SELECT aaaaaaaa, bbbbbbbb FROM u", "INSERT INTO t (a, b)\nSELECT\n    aaaaaaaa,\n    bbbbbbbb\nFROM u")]
    [InlineData(30, "INSERT INTO t (aaaaaaaaaa, bbbbbbbbbb)\nSELECT cccccccccc, dddddddddd, e", "INSERT INTO t (aaaaaaaaaa, bbbbbbbbbb)\nSELECT\n    cccccccccc,\n    dddddddddd,\n    e")]
    [InlineData(30, "VALUES (aaaaaaaaaa, bbbbbbbbbb), (1, 2)", "VALUES\n    (aaaaaaaaaa, bbbbbbbbbb),\n    (1, 2)")]
    public void LongInsertsAreKept(int maxLineLength, string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default with { MaxLineLength = maxLineLength }));
    }

    [Theory]
    [InlineData(LayoutMode.Never, "INSERT INTO t (a)\nVALUES (b)", "INSERT INTO t (a) VALUES (b)")]
    [InlineData(LayoutMode.Never, "INSERT INTO t (aaaaaaaaaa)\nVALUES (bbbbbbbbbb)", "INSERT INTO t (aaaaaaaaaa)\nVALUES (bbbbbbbbbb)")]
    [InlineData(LayoutMode.Never, "INSERT INTO t (aaaaaaaaaa) VALUES (bbbbbbbbbb)", "INSERT INTO t (aaaaaaaaaa) VALUES (bbbbbbbbbb)")]
    [InlineData(LayoutMode.Always, "INSERT INTO t (a) VALUES (b)", "INSERT INTO t (a)\nVALUES (b)")]
    public void StatementModeIsUsed(LayoutMode mode, string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default with { MaxLineLength = 30, BreakStatements = mode }));
    }

    [Theory]
    [InlineData(24, LayoutMode.Never, LayoutMode.Never, "INSERT INTO t\n(aaaaaaaa,\nbbbbbbbb)\nVALUES (1, 2)", "INSERT INTO t\n    (aaaaaaaa, bbbbbbbb)\nVALUES (1, 2)")]
    [InlineData(23, LayoutMode.Never, LayoutMode.Never, "INSERT INTO t\n(aaaaaaaa,\nbbbbbbbb)\nVALUES (1, 2)", "INSERT INTO t (\n    aaaaaaaa,\n    bbbbbbbb\n)\nVALUES (1, 2)")]
    [InlineData(23, LayoutMode.Never, LayoutMode.Never, "INSERT INTO t\n(aaaaaaaa, bbbbbbbb)\nVALUES (1, 2)", "INSERT INTO t\n    (aaaaaaaa, bbbbbbbb)\nVALUES (1, 2)")]
    [InlineData(23, LayoutMode.Preserve, LayoutMode.Never, "INSERT INTO t\n(aaaaaaaa, bbbbbbbb)\nVALUES (1, 2)", "INSERT INTO t\n    (aaaaaaaa, bbbbbbbb)\nVALUES (1, 2)")]
    [InlineData(23, LayoutMode.Never, LayoutMode.Never, "INSERT INTO\nt\n(aaaaaaaa,\nbbbbbbbb)\nVALUES (1, 2)", "INSERT INTO\n    t (\n        aaaaaaaa,\n        bbbbbbbb\n    )\nVALUES\n    (1, 2)")]
    [InlineData(23, LayoutMode.Never, LayoutMode.Never, "INSERT INTO t\n(aaaaaaaa,\nbbbbbbbb) VALUES (1, 2)", "INSERT INTO t (\n    aaaaaaaa,\n    bbbbbbbb\n) VALUES (1, 2)")]
    [InlineData(16, LayoutMode.Never, LayoutMode.Never, "INSERT INTO t\n(aaaa, bbbb) VALUES (1111, 2222)", "INSERT INTO t\n    (aaaa, bbbb)\nVALUES (1111, 2222)")]
    [InlineData(16, LayoutMode.Never, LayoutMode.Never, "INSERT INTO t\n(aaaa,\nbbbb) /* c */ VALUES (1, 2)", "INSERT INTO t (\n    aaaa,\n    bbbb\n) /* c */\nVALUES (1, 2)")]
    [InlineData(16, LayoutMode.Never, LayoutMode.Never, "INSERT INTO t WITH (aaaaaaaa, bbbbbbbb) (a, b, c, d,\ne) VALUES (1, 2)", "INSERT INTO t WITH (\n    aaaaaaaa,\n    bbbbbbbb\n) (\n    a,\n    b,\n    c,\n    d,\n    e\n) VALUES (1, 2)")]
    [InlineData(16, LayoutMode.Never, LayoutMode.Preserve, "INSERT INTO t WITH (\na)\n(b,\nccc, ddd) VALUES (1)", "INSERT INTO t WITH (\n    a\n) (b, ccc, ddd)\nVALUES (1)")]
    [InlineData(16, LayoutMode.Never, LayoutMode.Preserve, "INSERT INTO t WITH (\na)\n(b,\ncccccccc, dddd) VALUES (1)", "INSERT INTO t WITH (\n    a\n) (\n    b,\n    cccccccc,\n    dddd\n) VALUES (1)")]
    public void LongColumnListsAreMoved(int maxLineLength, LayoutMode lists, LayoutMode parentheses, string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default with { MaxLineLength = maxLineLength, BreakInsertTables = LayoutMode.Preserve, BreakInsertColumns = LayoutMode.Preserve, BreakInsertLists = lists, BreakParentheses = parentheses }));
    }

    [Theory]
    [InlineData(43, "INSERT INTO t (aaaaaaaa) VALUES (f(bbbbbb, cccccc))\nRETURNING a", "INSERT INTO t (aaaaaaaa)\nVALUES (f(bbbbbb, cccccc))\nRETURNING a")]
    [InlineData(51, "INSERT INTO t (aaaaaaaa) VALUES (f(bbbbbb, cccccc))\nRETURNING a", "INSERT INTO t (aaaaaaaa) VALUES (f(bbbbbb, cccccc))\nRETURNING a")]
    [InlineData(50, "INSERT INTO t (aaaaaaaa) VALUES (f(bbbbbb, cccccc))\nRETURNING a", "INSERT INTO t (aaaaaaaa)\nVALUES (f(bbbbbb, cccccc))\nRETURNING a")]
    [InlineData(24, "INSERT INTO t (aaaaaaaa) VALUES (f(bbbbbb, cccccc))\nRETURNING a", "INSERT INTO t (aaaaaaaa)\nVALUES (f(bbbbbb, cccccc))\nRETURNING a")]
    [InlineData(24, "INSERT INTO tttttttttttttttttttt (a) VALUES (1)\nRETURNING a", "INSERT INTO tttttttttttttttttttt (a)\nVALUES (1)\nRETURNING a")]
    public void LongValuesAreMoved(int maxLineLength, string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default with { MaxLineLength = maxLineLength, BreakInsertTables = LayoutMode.Preserve }));
    }

    [Theory]
    [InlineData("INSERT", "INSERT")]
    [InlineData("INSERT\nINTO", "INSERT INTO")]
    [InlineData("INSERT INTO\nt", "INSERT INTO t")]
    [InlineData("INSERT\nVALUES (1)", "INSERT\nVALUES (1)")]
    [InlineData("INSERT INTO t (a)\nVALUES", "INSERT INTO t (a)\nVALUES")]
    [InlineData("INSERT INTO t\nVALUES -- b\n;", "INSERT INTO t\nVALUES -- b\n;")]
    [InlineData("INSERT INTO Values", "INSERT INTO Values")]
    [InlineData("INSERT INTO t (a)\nVALUES (1),", "INSERT INTO t (a)\nVALUES (1),")]
    [InlineData("INSERT INTO t (a)\n, b\nVALUES (1)", "INSERT INTO t (a), b\nVALUES (1)")]
    [InlineData("INSERT INTO t (a)\nVALUES\nVALUES (1)", "INSERT INTO t (a)\nVALUES\nVALUES (1)")]
    [InlineData("INSERT INTO t\nEXEC", "INSERT INTO t\nEXEC")]
    public void UnfinishedInsertsAreFormatted(string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default));
    }
}
