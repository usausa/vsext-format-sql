namespace BeaverKnife.FormatSql.Core.Formatting;

using BeaverKnife.FormatSql.Core.Options;

public sealed class InsertLayoutTests
{
    [Theory]
    [InlineData("INSERT INTO\nt\n(a)\nVALUES\n(1)", "INSERT INTO t (a)\nVALUES (1)")]
    [InlineData("INSERT INTO t (a) VALUES (1),\n(2)", "INSERT INTO t (a)\nVALUES\n    (1),\n    (2)")]
    [InlineData("INSERT t\nVALUES (1)", "INSERT t\nVALUES (1)")]
    [InlineData("INSERT INTO t\nDEFAULT VALUES\nRETURNING a", "INSERT INTO t DEFAULT VALUES\nRETURNING a")]
    [InlineData("INSERT OR REPLACE INTO t AS u\n(a) VALUES (1)", "INSERT OR REPLACE INTO t AS u (a)\nVALUES (1)")]
    [InlineData("INSERT TOP (1) PERCENT INTO t WITH (TABLOCK)(a) OUTPUT inserted.a\nVALUES (1)", "INSERT TOP (1) PERCENT INTO t WITH (TABLOCK) (a)\nOUTPUT inserted.a\nVALUES (1)")]
    [InlineData("INSERT INTO t PARTITION (p) (a) OVERRIDING SYSTEM VALUE\nVALUES (1)", "INSERT INTO t PARTITION (p) (a) OVERRIDING SYSTEM VALUE\nVALUES (1)")]
    [InlineData("INSERT INTO (SELECT a\nFROM t) VALUES (1)", "INSERT INTO (\n    SELECT a\n    FROM t\n)\nVALUES (1)")]
    public void TablesAreBroken(string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default));
    }

    [Theory]
    [InlineData(LinePosition.NextLine, LinePosition.NextLine, "INSERT INTO t (a)\nVALUES (1)", "INSERT INTO t\n    (a)\nVALUES\n    (1)")]
    [InlineData(LinePosition.NextLine, LinePosition.NextLine, "INSERT INTO\nt (a) VALUES (1),\n(2)", "INSERT INTO t (a)\nVALUES\n    (1),\n    (2)")]
    [InlineData(LinePosition.NextLine, LinePosition.NextLine, "INSERT INTO t (a) VALUES (1)", "INSERT INTO t (a) VALUES (1)")]
    [InlineData(LinePosition.NextLine, LinePosition.NextLine, "INSERT INTO t\nVALUES (1)", "INSERT INTO t\nVALUES\n    (1)")]
    [InlineData(LinePosition.NextLine, LinePosition.NextLine, "INSERT INTO t\nDEFAULT VALUES", "INSERT INTO t DEFAULT VALUES")]
    [InlineData(LinePosition.NextLine, LinePosition.NextLine, "INSERT INTO t ()\nVALUES ()", "INSERT INTO t\n    ()\nVALUES\n    ()")]
    [InlineData(LinePosition.NextLine, LinePosition.NextLine, "INSERT INTO t (a)\nSELECT a\nFROM u", "INSERT INTO t\n    (a)\nSELECT a\nFROM u")]
    [InlineData(LinePosition.NextLine, LinePosition.NextLine, "INSERT INTO t AS u (a)\nOUTPUT inserted.a\nVALUES (1)", "INSERT INTO t AS u\n    (a)\nOUTPUT inserted.a\nVALUES\n    (1)")]
    [InlineData(LinePosition.NextLine, LinePosition.NextLine, "INSERT INTO t WITH (TABLOCK) (a)\nVALUES (1)", "INSERT INTO t WITH (TABLOCK)\n    (a)\nVALUES\n    (1)")]
    [InlineData(LinePosition.NextLine, LinePosition.NextLine, "INSERT INTO t (a) OVERRIDING SYSTEM VALUE\nVALUES (1)", "INSERT INTO t\n    (a) OVERRIDING SYSTEM VALUE\nVALUES\n    (1)")]
    [InlineData(LinePosition.NextLine, LinePosition.NextLine, "INSERT INTO t /* b */ (a)\nVALUES (1)", "INSERT INTO t /* b */\n    (a)\nVALUES\n    (1)")]
    [InlineData(LinePosition.NextLine, LinePosition.NextLine, "INSERT INTO t -- b\n(a)\nVALUES (1)", "INSERT INTO t -- b\n    (a)\nVALUES\n    (1)")]
    [InlineData(LinePosition.NextLine, LinePosition.NextLine, "MERGE INTO t\nUSING u ON a = 1\nWHEN NOT MATCHED THEN\nINSERT (a)\nVALUES (1)", "MERGE INTO t\nUSING u ON a = 1\nWHEN NOT MATCHED THEN\n    INSERT\n        (a)\n    VALUES\n        (1)")]
    [InlineData(LinePosition.NextLine, LinePosition.NextLine, "MERGE INTO t\nUSING u ON a = 1\nWHEN NOT MATCHED THEN\nINSERT /* b */ (a)\nVALUES (1)", "MERGE INTO t\nUSING u ON a = 1\nWHEN NOT MATCHED THEN\n    INSERT /* b */\n        (a)\n    VALUES\n        (1)")]
    [InlineData(LinePosition.NextLine, LinePosition.NextLine, "VALUES (1)\nORDER BY a", "VALUES (1)\nORDER BY a")]
    [InlineData(LinePosition.SameLine, LinePosition.SameLine, "INSERT INTO t (a, b)\nVALUES (1, 2)", "INSERT INTO t (a, b)\nVALUES (1, 2)")]
    [InlineData(LinePosition.NextLine, LinePosition.SameLine, "INSERT INTO t (a, b)\nVALUES (1, 2)", "INSERT INTO t\n    (a, b)\nVALUES (1, 2)")]
    [InlineData(LinePosition.SameLine, LinePosition.NextLine, "INSERT INTO t (a, b)\nVALUES (1, 2)", "INSERT INTO t (a, b)\nVALUES\n    (1, 2)")]
    [InlineData(LinePosition.SameLine, LinePosition.SameLine, "INSERT INTO t (a, b)\nVALUES (1, 2), (3, 4)", "INSERT INTO t (a, b)\nVALUES\n    (1, 2),\n    (3, 4)")]
    [InlineData(LinePosition.NextLine, LinePosition.SameLine, "INSERT INTO t (a, b)\nVALUES (1, 2), (3, 4)", "INSERT INTO t (a, b)\nVALUES\n    (1, 2),\n    (3, 4)")]
    [InlineData(LinePosition.SameLine, LinePosition.NextLine, "INSERT INTO t (a, b)\nVALUES (1, 2), (3, 4)", "INSERT INTO t (a, b)\nVALUES\n    (1, 2),\n    (3, 4)")]
    public void ColumnsAreBroken(LinePosition columns, LinePosition values, string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default with { InsertColumnsPosition = columns, InsertValuesPosition = values }));
    }

    [Theory]
    [InlineData(BreakMode.Never, "INSERT INTO t (a, b)\nVALUES (1, 2), (3, 4)", "INSERT INTO t\n    (a, b)\nVALUES\n    (1, 2),\n    (3, 4)")]
    [InlineData(BreakMode.Always, "INSERT INTO t (a, b)\nVALUES (1, 2), (3, 4)", "INSERT INTO t\n    (\n        a,\n        b\n    )\nVALUES\n    (1, 2),\n    (3, 4)")]
    [InlineData(BreakMode.Never, "INSERT INTO t AS u (a)\nOUTPUT inserted.a\nVALUES (1), (2)", "INSERT INTO t AS u\n    (a)\nOUTPUT inserted.a\nVALUES\n    (1),\n    (2)")]
    [InlineData(BreakMode.Never, "INSERT INTO t -- b\n(a)\nVALUES (1), (2)", "INSERT INTO t -- b\n    (a)\nVALUES\n    (1),\n    (2)")]
    [InlineData(BreakMode.Never, "INSERT INTO t ()\nVALUES (), ()", "INSERT INTO t\n    ()\nVALUES\n    (),\n    ()")]
    [InlineData(BreakMode.Never, "INSERT INTO t (a) VALUES (1), (2)", "INSERT INTO t (a) VALUES (1), (2)")]
    [InlineData(BreakMode.Never, "INSERT INTO t\nVALUES (1), (2)", "INSERT INTO t\nVALUES\n    (1),\n    (2)")]
    [InlineData(BreakMode.Never, "INSERT INTO t (a)\nVALUES (1)", "INSERT INTO t (a)\nVALUES (1)")]
    [InlineData(BreakMode.Never, "INSERT INTO t (a)\nSELECT a\nFROM u", "INSERT INTO t (a)\nSELECT a\nFROM u")]
    [InlineData(BreakMode.Never, "MERGE INTO t\nUSING u ON a = 1\nWHEN NOT MATCHED THEN\nINSERT (a)\nVALUES (1)", "MERGE INTO t\nUSING u ON a = 1\nWHEN NOT MATCHED THEN\n    INSERT (a)\n    VALUES (1)")]
    public void ColumnsOfRowsMoveBelowTables(BreakMode columns, string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default with { InsertMultiRowColumnsPosition = LinePosition.NextLine, BreakInsertMultiRowColumns = columns }));
    }

    [Theory]
    [InlineData(BreakMode.Always, "INSERT INTO t (a, b)\nVALUES (1, 2)", "INSERT INTO t\n    (\n        a,\n        b\n    )\nVALUES\n    (\n        1,\n        2\n    )")]
    [InlineData(BreakMode.IfWritten, "INSERT INTO t\n(\na)\nVALUES (1)", "INSERT INTO t\n    (\n        a\n    )\nVALUES\n    (\n        1\n    )")]
    [InlineData(BreakMode.IfWritten, "INSERT INTO t (a)\nVALUES (\n1)", "INSERT INTO t\n    (\n        a\n    )\nVALUES\n    (\n        1\n    )")]
    public void VerticalColumnsMoveBelowTables(BreakMode lists, string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default with { InsertColumnsPosition = LinePosition.NextLine, InsertValuesPosition = LinePosition.NextLine, BreakInsertLists = lists }));
    }

    [Theory]
    [InlineData(24, "INSERT INTO t (aaaaaaaa,\nbbbbbbbb)\nVALUES (1, 2)", "INSERT INTO t\n    (aaaaaaaa, bbbbbbbb)\nVALUES\n    (1, 2)")]
    [InlineData(23, "INSERT INTO t (aaaaaaaa,\nbbbbbbbb)\nVALUES (1, 2)", "INSERT INTO t\n    (\n        aaaaaaaa,\n        bbbbbbbb\n    )\nVALUES\n    (\n        1,\n        2\n    )")]
    [InlineData(23, "INSERT INTO t (aaaaaaaa, bbbbbbbb)\nVALUES (1, 2)", "INSERT INTO t\n    (\n        aaaaaaaa,\n        bbbbbbbb\n    )\nVALUES\n    (\n        1,\n        2\n    )")]
    [InlineData(16, "INSERT INTO t WITH (\na,\nb) (c, d, e,\nffff)\nVALUES (1)", "INSERT INTO t WITH (\n    a,\n    b\n)\n    (\n        c,\n        d,\n        e,\n        ffff\n    )\nVALUES\n    (\n        1\n    )")]
    [InlineData(24, "INSERT INTO t\n/* c */ (aaaaaa,\nbbbbbb)\nVALUES (1)", "INSERT INTO t\n    /* c */ (\n        aaaaaa,\n        bbbbbb\n    )\nVALUES\n    (\n        1\n    )")]
    [InlineData(28, "INSERT INTO t\n/* c */ (aaaaaa,\nbbbbbb)\nVALUES (1)", "INSERT INTO t\n    /* c */ (aaaaaa, bbbbbb)\nVALUES\n    (1)")]
    [InlineData(24, "INSERT INTO t /* c */ (aaaaaa,\nbbbbbb)\nVALUES (1)", "INSERT INTO t /* c */\n    (aaaaaa, bbbbbb)\nVALUES\n    (1)")]
    public void LongColumnsAreBroken(int maxLineLength, string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default with { MaxLineLength = maxLineLength, InsertColumnsPosition = LinePosition.NextLine, InsertValuesPosition = LinePosition.NextLine }));
    }

    [Theory]
    [InlineData("INSERT INTO t (a) VALUES (1)", "INSERT INTO t (a)\nVALUES (1)")]
    [InlineData("INSERT INTO t (a) SELECT 1", "INSERT INTO t (a)\nSELECT 1")]
    public void OneLineInsertsAreSplit(string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default with { BreakStatements = BreakMode.Always }));
    }

    [Theory]
    [InlineData(BreakMode.IfLong, "INSERT INTO t (\na,\nb\n)\nVALUES (\n1,\n2\n)", "INSERT INTO t (a, b)\nVALUES (1, 2)")]
    [InlineData(BreakMode.IfLong, "INSERT INTO t (a,\nb)\nVALUES (1, 2)", "INSERT INTO t (a, b)\nVALUES (1, 2)")]
    [InlineData(BreakMode.IfLong, "INSERT INTO t (a, b)\nVALUES (1, (SELECT 2))", "INSERT INTO t (\n    a,\n    b\n) VALUES (\n    1,\n    (\n        SELECT 2\n    )\n)")]
    [InlineData(BreakMode.Always, "INSERT INTO t (a, b)\nVALUES (1, 2)", "INSERT INTO t (\n    a,\n    b\n) VALUES (\n    1,\n    2\n)")]
    [InlineData(BreakMode.Always, "INSERT INTO t (a)\nVALUES (1)", "INSERT INTO t (\n    a\n) VALUES (\n    1\n)")]
    [InlineData(BreakMode.Always, "INSERT INTO t ()\nVALUES ()", "INSERT INTO t ()\nVALUES ()")]
    [InlineData(BreakMode.Always, "INSERT INTO t (a, b)\nVALUES (1, 2), (3, 4)", "INSERT INTO t (\n    a,\n    b\n)\nVALUES\n    (1, 2),\n    (3, 4)")]
    [InlineData(BreakMode.Always, "INSERT INTO t\nVALUES (1, 2)", "INSERT INTO t\nVALUES (\n    1,\n    2\n)")]
    [InlineData(BreakMode.Always, "INSERT INTO t (a, b)\nSELECT 1, 2", "INSERT INTO t (\n    a,\n    b\n)\nSELECT\n    1,\n    2")]
    [InlineData(BreakMode.Always, "INSERT INTO t (a)\nOUTPUT inserted.a\nVALUES (1)", "INSERT INTO t (\n    a\n)\nOUTPUT inserted.a\nVALUES (\n    1\n)")]
    [InlineData(BreakMode.Always, "INSERT INTO t (a) VALUES (1) RETURNING a", "INSERT INTO t (a) VALUES (1) RETURNING a")]
    [InlineData(BreakMode.Always, "INSERT INTO t (a)\nVALUES (1)\nRETURNING a", "INSERT INTO t (\n    a\n) VALUES (\n    1\n)\nRETURNING a")]
    [InlineData(BreakMode.Always, "MERGE INTO t\nUSING u ON a = 1\nWHEN NOT MATCHED THEN\nINSERT (a, b)\nVALUES (1, 2)", "MERGE INTO t\nUSING u ON a = 1\nWHEN NOT MATCHED THEN\n    INSERT (\n        a,\n        b\n    ) VALUES (\n        1,\n        2\n    )")]
    [InlineData(BreakMode.Always, "VALUES (1, 2)\nORDER BY a", "VALUES (1, 2)\nORDER BY a")]
    [InlineData(BreakMode.IfWritten, "INSERT INTO t (\na, b)\nVALUES (1, 2)", "INSERT INTO t (\n    a,\n    b\n) VALUES (\n    1,\n    2\n)")]
    [InlineData(BreakMode.IfWritten, "INSERT INTO t (a, b\n)\nVALUES (1, 2)", "INSERT INTO t (\n    a,\n    b\n) VALUES (\n    1,\n    2\n)")]
    [InlineData(BreakMode.IfWritten, "INSERT INTO t (a, b)\nVALUES (1,\n2)", "INSERT INTO t (\n    a,\n    b\n) VALUES (\n    1,\n    2\n)")]
    [InlineData(BreakMode.IfWritten, "INSERT INTO t (a,\nb)\nVALUES (\n1, 2)", "INSERT INTO t (\n    a,\n    b\n) VALUES (\n    1,\n    2\n)")]
    [InlineData(BreakMode.IfWritten, "INSERT INTO t (a, b)\nVALUES (1, 2), (3,\n4)", "INSERT INTO t (a, b)\nVALUES\n    (1, 2),\n    (3, 4)")]
    [InlineData(BreakMode.Always, "INSERT INTO t ()\nVALUES (), ()", "INSERT INTO t ()\nVALUES\n    (),\n    ()")]
    [InlineData(BreakMode.Always, "INSERT INTO t ( /* b */ )\nVALUES ( -- c\n)", "INSERT INTO t (/* b */)\nVALUES ( -- c\n)")]
    [InlineData(BreakMode.IfWritten, "INSERT INTO t (a\n+ b)\nVALUES (1)", "INSERT INTO t (\n    a\n        + b\n) VALUES (\n    1\n)")]
    [InlineData(BreakMode.IfWritten, "INSERT INTO t (\n)\nVALUES (\n)", "INSERT INTO t ()\nVALUES ()")]
    [InlineData(BreakMode.Always, "INSERT INTO t\nOUTPUT inserted.a INTO @x\nVALUES (1, 2)", "INSERT INTO t\nOUTPUT inserted.a\nINTO @x\nVALUES (\n    1,\n    2\n)")]
    [InlineData(BreakMode.Always, "INSERT INTO t\nVALUES ROW(1, 2)", "INSERT INTO t\nVALUES ROW(\n    1,\n    2\n)")]
    [InlineData(BreakMode.Always, "INSERT INTO t\nVALUES f(1, 2)", "INSERT INTO t\nVALUES f(1, 2)")]
    public void ListsAreBroken(BreakMode mode, string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default with { BreakInsertLists = mode, BreakInsertMultiRowColumns = mode }));
    }

    [Theory]
    [InlineData("INSERT INTO t (aaaaaaaaaa, bbbbbbbbbb) VALUES (1, 2)", "INSERT INTO t (aaaaaaaaaa, bbbbbbbbbb) VALUES (1, 2)")]
    [InlineData("INSERT INTO t (aaaaaaaaaa, bbbbbbbbbb) VALUES (1, 2);", "INSERT INTO t (aaaaaaaaaa, bbbbbbbbbb) VALUES (1, 2);")]
    [InlineData("/* c */ INSERT INTO t (aaaaaaaaaa, bbbbbbbbbb) VALUES (1, 2)", "/* c */ INSERT INTO t (aaaaaaaaaa, bbbbbbbbbb) VALUES (1, 2)")]
    [InlineData("INSERT INTO t (aaaaaaaaaa) VALUES (1111), (2222), (3333)", "INSERT INTO t (aaaaaaaaaa) VALUES (1111), (2222), (3333)")]
    [InlineData("INSERT INTO t (a) OUTPUT inserted.aaaaaaaaaa VALUES (1)", "INSERT INTO t (a) OUTPUT inserted.aaaaaaaaaa VALUES (1)")]
    [InlineData("INSERT INTO t (a) VALUES ((SELECT b FROM u WHERE c = 1))", "INSERT INTO t (a) VALUES ((SELECT b FROM u WHERE c = 1))")]
    [InlineData("INSERT INTO t (aaaa) VALUES (1) ON CONFLICT (aaaa) DO NOTHING", "INSERT INTO t (aaaa) VALUES (1) ON CONFLICT (aaaa) DO NOTHING")]
    [InlineData("INSERT INTO t (aaaaaaaaaa,\nbbbbbbbbbb) VALUES (1, 2)", "INSERT INTO t (\n    aaaaaaaaaa,\n    bbbbbbbbbb\n) VALUES (\n    1,\n    2\n)")]
    [InlineData("INSERT INTO t (aaaaaaaaaa) SELECT bbbbbbbbbb FROM u", "INSERT INTO t (aaaaaaaaaa)\nSELECT bbbbbbbbbb\nFROM u")]
    [InlineData("INSERT INTO t (aaaaaaaaaa) SELECT b UNION VALUES (1)", "INSERT INTO t (aaaaaaaaaa)\nSELECT b\nUNION\nVALUES (1)")]
    [InlineData("MERGE INTO t\nUSING u ON a = 1\nWHEN NOT MATCHED THEN INSERT (aaaaaaaa, bbbbbbbb) VALUES (1, 2)", "MERGE INTO t\nUSING u ON a = 1\nWHEN NOT MATCHED THEN\n    INSERT (aaaaaaaa, bbbbbbbb) VALUES (1, 2)")]
    [InlineData("MERGE INTO t\nUSING u ON a = 1\nWHEN NOT MATCHED THEN /* c */ INSERT (aaaaaaaa) VALUES (1)", "MERGE INTO t\nUSING u ON a = 1\nWHEN NOT MATCHED THEN /* c */\n    INSERT (aaaaaaaa) VALUES (1)")]
    [InlineData("MERGE INTO t USING u ON a = 1 WHEN NOT MATCHED THEN INSERT (b) VALUES (1)", "MERGE INTO t\nUSING u ON a = 1\nWHEN NOT MATCHED THEN\n    INSERT (b) VALUES (1)")]
    public void WrittenLinesAreKept(string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default with { MaxLineLength = 30 }));
    }

    [Theory]
    [InlineData(BreakMode.IfWritten, BreakMode.IfLong, BreakMode.IfLong, "INSERT INTO t (aaaaaaaa, bbbb)\nVALUES (1, 2)")]
    [InlineData(BreakMode.IfWritten, BreakMode.IfLong, BreakMode.Always, "INSERT INTO t (\n    aaaaaaaa,\n    bbbb\n) VALUES (\n    1,\n    2\n)")]
    [InlineData(BreakMode.IfWritten, BreakMode.IfWritten, BreakMode.Always, "INSERT INTO t (aaaaaaaa, bbbb) VALUES (1, 2)")]
    [InlineData(BreakMode.IfLong, BreakMode.IfWritten, BreakMode.IfLong, "INSERT INTO t (aaaaaaaa, bbbb)\nVALUES (1, 2)")]
    [InlineData(BreakMode.Always, BreakMode.IfWritten, BreakMode.IfLong, "INSERT INTO t (aaaaaaaa, bbbb)\nVALUES (1, 2)")]
    public void LongLinesFollowStatements(BreakMode statements, BreakMode inserts, BreakMode lists, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format("INSERT INTO t (aaaaaaaa, bbbb) VALUES (1, 2)", FormatterOptions.Default with { MaxLineLength = 30, BreakStatements = statements, BreakInsertStatements = inserts, BreakInsertLists = lists }));
    }

    [Theory]
    [InlineData("INSERT INTO t (aaaaaaaaaa, bbbbbbbbbb) VALUES (1, 2)", "INSERT INTO t (aaaaaaaaaa, bbbbbbbbbb)\nVALUES (1, 2)")]
    [InlineData("INSERT INTO t (aaaaaaaaaa, bbbbbbbbbb)\nVALUES (1111111111, 2222222222222222)", "INSERT INTO t (aaaaaaaaaa, bbbbbbbbbb)\nVALUES (1111111111, 2222222222222222)")]
    [InlineData("INSERT INTO t (\na,\nb)\nVALUES (\n1, 2)", "INSERT INTO t (a, b)\nVALUES (1, 2)")]
    [InlineData("INSERT INTO t (a, b)\nVALUES (1, (SELECT c FROM u WHERE d = 1 AND e = 2))", "INSERT INTO t (\n    a,\n    b\n) VALUES (\n    1,\n    (\n        SELECT c\n        FROM u\n        WHERE\n            d = 1\n            AND e = 2\n    )\n)")]
    [InlineData("INSERT INTO t (a, -- b\nc)\nVALUES (1, 2)", "INSERT INTO t (\n    a, -- b\n    c\n) VALUES (\n    1,\n    2\n)")]
    public void ListsAreNeverSplit(string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default with { BreakInsertStatements = BreakMode.IfLong, BreakInsertLists = BreakMode.Never, MaxLineLength = 30 }));
    }

    [Theory]
    [InlineData(BreakMode.IfWritten, "INSERT INTO t (\na)\nVALUES", "INSERT INTO t (\n    a\n)\nVALUES")]
    [InlineData(BreakMode.IfWritten, "INSERT INTO t (\na)\nVALUES -- b", "INSERT INTO t (\n    a\n)\nVALUES -- b")]
    [InlineData(BreakMode.IfWritten, "INSERT OR REPLACE [t] VALUES VALUES(DEFAULT, SUM(@p) OVER (ORDER BY f(\"q r\", a)), N'y')", "INSERT OR REPLACE [t]\nVALUES\nVALUES (DEFAULT, SUM(@p) OVER (ORDER BY f(\"q r\", a)), N'y')")]
    [InlineData(BreakMode.Always, "INSERT INTO t (\na)\nVALUES", "INSERT INTO t (\n    a\n)\nVALUES")]
    [InlineData(BreakMode.Always, "INSERT INTO t (\na)\nVALUES -- b", "INSERT INTO t (\n    a\n)\nVALUES -- b")]
    [InlineData(BreakMode.Always, "INSERT OR REPLACE [t] VALUES VALUES(DEFAULT, SUM(@p) OVER (ORDER BY f(\"q r\", a)), N'y')", "INSERT OR REPLACE [t]\nVALUES\nVALUES (\n    DEFAULT,\n    SUM(@p) OVER (ORDER BY f(\"q r\", a)),\n    N'y'\n)")]
    public void UnfinishedValuesAreKept(BreakMode mode, string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default with { BreakInsertStatements = BreakMode.IfLong, BreakInsertLists = mode }));
    }

    [Theory]
    [InlineData(BreakMode.IfLong, "INSERT INTO t (a, b)\nVALUES (1, 2)", "INSERT INTO t (\n    a,\n    b\n) VALUES (\n    1,\n    2\n)")]
    [InlineData(BreakMode.IfWritten, "INSERT INTO t (a, b)\nVALUES (1, 2)", "INSERT INTO t (\n    a,\n    b\n) VALUES (\n    1,\n    2\n)")]
    [InlineData(BreakMode.IfLong, "INSERT INTO t (a, b)\nVALUES (1, 2),\n(3, 4)", "INSERT INTO t (\n    a,\n    b\n)\nVALUES\n    (1, 2), (3, 4)")]
    [InlineData(BreakMode.IfWritten, "INSERT INTO t (a, b)\nVALUES (1, 2), (3, 4)", "INSERT INTO t (\n    a,\n    b\n)\nVALUES\n    (1, 2), (3, 4)")]
    [InlineData(BreakMode.IfWritten, "INSERT INTO t (a, b)\nVALUES (1, 2),\n(3, 4)", "INSERT INTO t (\n    a,\n    b\n)\nVALUES\n    (1, 2),\n    (3, 4)")]
    [InlineData(BreakMode.IfWritten, "INSERT INTO t\nSELECT f(1, (SELECT 2))", "INSERT INTO t\nSELECT f(\n    1, (\n        SELECT 2\n    )\n)")]
    public void ListsAreVertical(BreakMode items, string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default with { BreakInsertLists = BreakMode.Always, BreakInsertMultiRowColumns = BreakMode.Always, BreakListItems = items }));
    }

    [Theory]
    [InlineData("INSERT INTO t (a, b)\nVALUES (1, f(\n2))", "INSERT INTO t (\n    a,\n    b\n) VALUES (\n    1,\n    f(\n        2\n    )\n)")]
    [InlineData("INSERT INTO t (a, b)\nVALUES (1,\nf(\n2))", "INSERT INTO t (\n    a,\n    b\n) VALUES (\n    1,\n    f(\n        2\n    )\n)")]
    public void ItemsKeepLineBreaks(string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default with { BreakInsertLists = BreakMode.IfWritten, BreakListItems = BreakMode.IfWritten, BreakParentheses = BreakMode.IfWritten }));
    }

    [Theory]
    [InlineData("INSERT INTO t (a, b)\nVALUES (1, 2), (3, 4)", "INSERT INTO t (a, b)\nVALUES\n    (1, 2)\n    , (3, 4)")]
    public void CommasLeadRows(string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default with { CommaPosition = TokenPosition.Leading }));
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
    [InlineData("INSERT INTO t (a, -- b\nc)\nVALUES (1, 2)", "INSERT INTO t (\n    a, -- b\n    c\n) VALUES (\n    1,\n    2\n)")]
    [InlineData("INSERT INTO t (a)\nVALUES -- b\n(1)", "INSERT INTO t (a)\nVALUES -- b\n    (1)")]
    [InlineData("INSERT INTO t (a)\nVALUES\n-- b\n(1)", "INSERT INTO t (a)\nVALUES\n    -- b\n    (1)")]
    [InlineData("INSERT INTO t (a)\nVALUES /* b */ (1)", "INSERT INTO t (a)\nVALUES /* b */ (1)")]
    [InlineData("INSERT INTO t (a)\nVALUES ( -- b\n1)", "INSERT INTO t (\n    a\n) VALUES ( -- b\n    1\n)")]
    [InlineData("INSERT INTO t (a)\nVALUES (1), -- b\n(2) -- c", "INSERT INTO t (a)\nVALUES\n    (1), -- b\n    (2) -- c")]
    [InlineData("INSERT INTO t (a)\nVALUES (1)\n-- b\n, (2)", "INSERT INTO t (a)\nVALUES\n    (1)\n    -- b\n    , (2)")]
    [InlineData("INSERT INTO t (a)\nVALUES (1)\n-- b\nRETURNING a", "INSERT INTO t (a)\nVALUES (1)\n-- b\nRETURNING a")]
    [InlineData("INSERT INTO t (a)\nVALUES -- b\n(1), (2)", "INSERT INTO t (a)\nVALUES -- b\n    (1),\n    (2)")]
    public void CommentsAreKeptInInserts(string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default));
    }

    [Theory]
    [InlineData("INSERT INTO t (a) -- b\nVALUES (1)", "INSERT INTO t (\n    a\n) -- b\nVALUES (\n    1\n)")]
    [InlineData("INSERT INTO t (a)\n-- b\nVALUES (1)", "INSERT INTO t (\n    a\n)\n-- b\nVALUES (\n    1\n)")]
    [InlineData("INSERT INTO t (a)\n/* b */ VALUES (1)", "INSERT INTO t (\n    a\n)\n/* b */ VALUES (\n    1\n)")]
    [InlineData("INSERT INTO t (a)\nVALUES -- b\n(1)", "INSERT INTO t (\n    a\n)\nVALUES -- b\n    (\n        1\n    )")]
    public void CommentsSeparateValues(string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default with { BreakInsertLists = BreakMode.Always }));
    }

    [Theory]
    [InlineData(30, "INSERT INTO t (aaaaaaaaaa, bbbbbbbbbb) VALUES (1, 2)", "INSERT INTO t (\n    aaaaaaaaaa,\n    bbbbbbbbbb\n) VALUES (\n    1,\n    2\n)")]
    [InlineData(30, "INSERT INTO t (aaaaaaaaaa, bbbbbbbbbb) VALUES (1, 2) ON CONFLICT DO NOTHING", "INSERT INTO t (\n    aaaaaaaaaa,\n    bbbbbbbbbb\n) VALUES (\n    1,\n    2\n)\nON CONFLICT DO NOTHING")]
    [InlineData(30, "INSERT INTO t (aaaaaaaaaa, bbbbbbbbbb)\nVALUES (1111111111, 2222222222222222)", "INSERT INTO t (\n    aaaaaaaaaa,\n    bbbbbbbbbb\n) VALUES (\n    1111111111,\n    2222222222222222\n)")]
    [InlineData(30, "INSERT INTO t (a)\nVALUES (1111111111, f(2222222222, 3333333333))", "INSERT INTO t (\n    a\n) VALUES (\n    1111111111,\n    f(2222222222, 3333333333)\n)")]
    [InlineData(28, "INSERT INTO t (\naaaaaa,\nbbbbbb)\nVALUES (1, 2)", "INSERT INTO t (\n    aaaaaa,\n    bbbbbb\n) VALUES (\n    1,\n    2\n)")]
    [InlineData(27, "INSERT INTO t (\naaaaaa,\nbbbbbb)\nVALUES (1, 2)", "INSERT INTO t (\n    aaaaaa,\n    bbbbbb\n) VALUES (\n    1,\n    2\n)")]
    [InlineData(27, "INSERT INTO t (\naaaaaa,\nbbbbbb)\nVALUES (\n1111111111,\n2222222222)", "INSERT INTO t (\n    aaaaaa,\n    bbbbbb\n) VALUES (\n    1111111111,\n    2222222222\n)")]
    [InlineData(27, "INSERT INTO t (\naaaaaa,\nbbbbbb)\nVALUES (\n1111111111,\n2222222222), (3, 4)", "INSERT INTO t (\n    aaaaaa,\n    bbbbbb\n)\nVALUES\n    (1111111111, 2222222222),\n    (3, 4)")]
    [InlineData(30, "INSERT INTO t (a, b) SELECT aaaaaaaa, bbbbbbbb FROM u", "INSERT INTO t (a, b)\nSELECT\n    aaaaaaaa,\n    bbbbbbbb\nFROM u")]
    [InlineData(30, "INSERT INTO t (aaaaaaaaaa, bbbbbbbbbb)\nSELECT cccccccccc, dddddddddd, e", "INSERT INTO t (\n    aaaaaaaaaa,\n    bbbbbbbbbb\n)\nSELECT\n    cccccccccc,\n    dddddddddd,\n    e")]
    [InlineData(30, "VALUES (aaaaaaaaaa, bbbbbbbbbb), (1, 2)", "VALUES\n    (aaaaaaaaaa, bbbbbbbbbb),\n    (1, 2)")]
    public void LongInsertsAreSplit(int maxLineLength, string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default with { BreakInsertStatements = BreakMode.IfLong, MaxLineLength = maxLineLength }));
    }

    [Theory]
    [InlineData(BreakMode.IfLong, "INSERT INTO t (a)\nVALUES (b)", "INSERT INTO t (a) VALUES (b)")]
    [InlineData(BreakMode.IfLong, "INSERT INTO t (aaaaaaaaaa)\nVALUES (bbbbbbbbbb)", "INSERT INTO t (aaaaaaaaaa)\nVALUES (bbbbbbbbbb)")]
    [InlineData(BreakMode.IfLong, "INSERT INTO t (aaaaaaaaaa) VALUES (bbbbbbbbbb)", "INSERT INTO t (aaaaaaaaaa)\nVALUES (bbbbbbbbbb)")]
    [InlineData(BreakMode.Always, "INSERT INTO t (a) VALUES (b)", "INSERT INTO t (a)\nVALUES (b)")]
    public void StatementModeIsUsed(BreakMode mode, string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default with { MaxLineLength = 30, BreakStatements = mode }));
    }

    [Theory]
    [InlineData(24, BreakMode.IfLong, BreakMode.IfLong, "INSERT INTO t\n(aaaaaaaa,\nbbbbbbbb)\nVALUES (1, 2)", "INSERT INTO t (\n    aaaaaaaa,\n    bbbbbbbb\n) VALUES (\n    1,\n    2\n)")]
    [InlineData(23, BreakMode.IfLong, BreakMode.IfLong, "INSERT INTO t\n(aaaaaaaa,\nbbbbbbbb)\nVALUES (1, 2)", "INSERT INTO t (\n    aaaaaaaa,\n    bbbbbbbb\n) VALUES (\n    1,\n    2\n)")]
    [InlineData(23, BreakMode.IfLong, BreakMode.IfLong, "INSERT INTO t\n(aaaaaaaa, bbbbbbbb)\nVALUES (1, 2)", "INSERT INTO t (\n    aaaaaaaa,\n    bbbbbbbb\n) VALUES (\n    1,\n    2\n)")]
    [InlineData(23, BreakMode.IfWritten, BreakMode.IfLong, "INSERT INTO t\n(aaaaaaaa, bbbbbbbb)\nVALUES (1, 2)", "INSERT INTO t (\n    aaaaaaaa,\n    bbbbbbbb\n) VALUES (\n    1,\n    2\n)")]
    [InlineData(23, BreakMode.IfLong, BreakMode.IfLong, "INSERT INTO\nt\n(aaaaaaaa,\nbbbbbbbb)\nVALUES (1, 2)", "INSERT INTO t (\n    aaaaaaaa,\n    bbbbbbbb\n) VALUES (\n    1,\n    2\n)")]
    [InlineData(23, BreakMode.IfLong, BreakMode.IfLong, "INSERT INTO t\n(aaaaaaaa,\nbbbbbbbb) VALUES (1, 2)", "INSERT INTO t (\n    aaaaaaaa,\n    bbbbbbbb\n) VALUES (\n    1,\n    2\n)")]
    [InlineData(16, BreakMode.IfLong, BreakMode.IfLong, "INSERT INTO t\n(aaaa, bbbb) VALUES (1111, 2222)", "INSERT INTO t (\n    aaaa,\n    bbbb\n) VALUES (\n    1111,\n    2222\n)")]
    [InlineData(16, BreakMode.IfLong, BreakMode.IfLong, "INSERT INTO t\n(aaaa,\nbbbb) /* c */ VALUES (1, 2)", "INSERT INTO t (\n    aaaa,\n    bbbb\n) /* c */\nVALUES (\n    1,\n    2\n)")]
    [InlineData(16, BreakMode.IfLong, BreakMode.IfLong, "INSERT INTO t WITH (aaaaaaaa, bbbbbbbb) (a, b, c, d,\ne) VALUES (1, 2)", "INSERT INTO t WITH (\n    aaaaaaaa,\n    bbbbbbbb\n) (\n    a,\n    b,\n    c,\n    d,\n    e\n) VALUES (\n    1,\n    2\n)")]
    [InlineData(16, BreakMode.IfLong, BreakMode.IfWritten, "INSERT INTO t WITH (\na)\n(b,\nccc, ddd) VALUES (1)", "INSERT INTO t WITH (\n    a\n) (b, ccc, ddd)\nVALUES (1)")]
    [InlineData(16, BreakMode.IfLong, BreakMode.IfWritten, "INSERT INTO t WITH (\na)\n(b,\ncccccccc, dddd) VALUES (1)", "INSERT INTO t WITH (\n    a\n) (\n    b,\n    cccccccc,\n    dddd\n) VALUES (\n    1\n)")]
    public void LongColumnListsAreVertical(int maxLineLength, BreakMode lists, BreakMode parentheses, string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default with { MaxLineLength = maxLineLength, BreakInsertLists = lists, BreakParentheses = parentheses }));
    }

    [Theory]
    [InlineData(43, "INSERT INTO t (aaaaaaaa) VALUES (f(bbbbbb, cccccc))\nRETURNING a", "INSERT INTO t (aaaaaaaa)\nVALUES (f(bbbbbb, cccccc))\nRETURNING a")]
    [InlineData(51, "INSERT INTO t (aaaaaaaa) VALUES (f(bbbbbb, cccccc))\nRETURNING a", "INSERT INTO t (aaaaaaaa)\nVALUES (f(bbbbbb, cccccc))\nRETURNING a")]
    [InlineData(50, "INSERT INTO t (aaaaaaaa) VALUES (f(bbbbbb, cccccc))\nRETURNING a", "INSERT INTO t (aaaaaaaa)\nVALUES (f(bbbbbb, cccccc))\nRETURNING a")]
    [InlineData(24, "INSERT INTO t (aaaaaaaa) VALUES (f(bbbbbb, cccccc))\nRETURNING a", "INSERT INTO t (\n    aaaaaaaa\n) VALUES (\n    f(bbbbbb, cccccc)\n)\nRETURNING a")]
    [InlineData(24, "INSERT INTO tttttttttttttttttttt (a) VALUES (1)\nRETURNING a", "INSERT INTO tttttttttttttttttttt (\n    a\n) VALUES (\n    1\n)\nRETURNING a")]
    public void LongValuesAreVertical(int maxLineLength, string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default with { MaxLineLength = maxLineLength }));
    }

    [Theory]
    [InlineData(80, 34, "INSERT INTO t (aaaaaaaa, bbbbbbbb)\nVALUES (1, 2)", "INSERT INTO t (aaaaaaaa, bbbbbbbb)\nVALUES (1, 2)")]
    [InlineData(80, 33, "INSERT INTO t (aaaaaaaa, bbbbbbbb)\nVALUES (1, 2)", "INSERT INTO t (\n    aaaaaaaa,\n    bbbbbbbb\n) VALUES (\n    1,\n    2\n)")]
    [InlineData(30, null, "INSERT INTO t (aaaaaaaa, bbbbbbbb)\nVALUES (1, 2)", "INSERT INTO t (\n    aaaaaaaa,\n    bbbbbbbb\n) VALUES (\n    1,\n    2\n)")]
    [InlineData(null, 33, "INSERT INTO t (aaaaaaaa, bbbbbbbb)\nVALUES (1, 2)", "INSERT INTO t (\n    aaaaaaaa,\n    bbbbbbbb\n) VALUES (\n    1,\n    2\n)")]
    [InlineData(30, 40, "INSERT INTO t (aaaaaaaa, bbbbbbbb)\nVALUES (1, 2)", "INSERT INTO t (aaaaaaaa, bbbbbbbb)\nVALUES (1, 2)")]
    [InlineData(80, 48, "INSERT INTO t (aaaaaaaa, bbbbbbbb) VALUES (1, 2)", "INSERT INTO t (aaaaaaaa, bbbbbbbb) VALUES (1, 2)")]
    [InlineData(80, 47, "INSERT INTO t (aaaaaaaa, bbbbbbbb) VALUES (1, 2)", "INSERT INTO t (aaaaaaaa, bbbbbbbb)\nVALUES (1, 2)")]
    [InlineData(80, 33, "INSERT INTO t (aaaaaaaa, bbbbbbbb) VALUES (1, 2)", "INSERT INTO t (\n    aaaaaaaa,\n    bbbbbbbb\n) VALUES (\n    1,\n    2\n)")]
    [InlineData(40, 60, "INSERT INTO t (aaaaaaaa, bbbbbbbb) VALUES (1, 2)", "INSERT INTO t (aaaaaaaa, bbbbbbbb) VALUES (1, 2)")]
    [InlineData(80, 20, "INSERT INTO t (a)\nVALUES (1), (2222222222, 3333333333)", "INSERT INTO t (a)\nVALUES\n    (1),\n    (2222222222, 3333333333)")]
    [InlineData(80, 20, "INSERT INTO t (aaaaaaaa)\nSELECT aaaaaaaa, bbbbbbbb FROM u", "INSERT INTO t (\n    aaaaaaaa\n)\nSELECT\n    aaaaaaaa,\n    bbbbbbbb\nFROM u")]
    [InlineData(80, 20, "INSERT INTO t (a) SELECT aaaaaaaa FROM u", "INSERT INTO t (a) SELECT aaaaaaaa FROM u")]
    [InlineData(80, 20, "INSERT INTO t (a)\nVALUES (1)\nON CONFLICT (a) DO UPDATE SET b = COALESCE(c, dddddddd)", "INSERT INTO t (a)\nVALUES (1)\nON CONFLICT (a) DO UPDATE SET b = COALESCE(c, dddddddd)")]
    [InlineData(80, 20, "INSERT INTO t (a)\nVALUES (COALESCE(bbbbbbbb, cccccccc))", "INSERT INTO t (\n    a\n) VALUES (\n    COALESCE(bbbbbbbb, cccccccc)\n)")]
    [InlineData(80, 20, "MERGE INTO t\nUSING u ON aaaaaaaa = bbbbbbbb\nWHEN NOT MATCHED THEN\nINSERT (a)\nVALUES (1111, 2222)", "MERGE INTO t\nUSING u ON aaaaaaaa = bbbbbbbb\nWHEN NOT MATCHED THEN\n    INSERT (\n        a\n    ) VALUES (\n        1111,\n        2222\n    )")]
    [InlineData(80, 20, "SELECT COALESCE(aaaaaaaa, bbbbbbbb) FROM t", "SELECT COALESCE(aaaaaaaa, bbbbbbbb) FROM t")]
    public void InsertLinesHaveOwnLimit(int? maxLineLength, int? maxInsertLineLength, string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default with { BreakInsertStatements = BreakMode.IfLong, MaxLineLength = maxLineLength, MaxInsertLineLength = maxInsertLineLength }));
    }

    [Theory]
    [InlineData(BreakMode.Always, 120, "INSERT INTO t (a, b)\nVALUES\n    (1, 2),\n    (3, 4)", "INSERT INTO t (\n    a,\n    b\n)\nVALUES\n    (1, 2),\n    (3, 4)")]
    [InlineData(BreakMode.IfWritten, 120, "INSERT INTO t (a, b)\nVALUES\n    (1, 2),\n    (3, 4)", "INSERT INTO t (a, b)\nVALUES\n    (1, 2),\n    (3, 4)")]
    [InlineData(BreakMode.IfWritten, 120, "INSERT INTO t (\n    a,\n    b\n)\nVALUES\n    (1, 2),\n    (3, 4)", "INSERT INTO t (\n    a,\n    b\n)\nVALUES\n    (1, 2),\n    (3, 4)")]
    [InlineData(BreakMode.IfWritten, 19, "INSERT INTO t (a, b)\nVALUES\n    (1, 2),\n    (3, 4)", "INSERT INTO t (\n    a,\n    b\n)\nVALUES\n    (1, 2),\n    (3, 4)")]
    [InlineData(BreakMode.IfLong, 120, "INSERT INTO t (\n    a,\n    b\n)\nVALUES\n    (1, 2),\n    (3, 4)", "INSERT INTO t (a, b)\nVALUES\n    (1, 2),\n    (3, 4)")]
    [InlineData(BreakMode.IfLong, 20, "INSERT INTO t (\n    a,\n    b\n)\nVALUES\n    (1, 2),\n    (3, 4)", "INSERT INTO t (a, b)\nVALUES\n    (1, 2),\n    (3, 4)")]
    [InlineData(BreakMode.IfLong, 19, "INSERT INTO t (a, b)\nVALUES\n    (1, 2),\n    (3, 4)", "INSERT INTO t (\n    a,\n    b\n)\nVALUES\n    (1, 2),\n    (3, 4)")]
    [InlineData(BreakMode.Never, 19, "INSERT INTO t (a, b)\nVALUES\n    (1, 2),\n    (3, 4)", "INSERT INTO t (a, b)\nVALUES\n    (1, 2),\n    (3, 4)")]
    [InlineData(BreakMode.Never, 120, "INSERT INTO t (\n    a,\n    b\n)\nVALUES\n    (1, 2),\n    (3, 4)", "INSERT INTO t (a, b)\nVALUES\n    (1, 2),\n    (3, 4)")]
    [InlineData(BreakMode.Never, 120, "INSERT INTO t (a, -- x\nb)\nVALUES (1, 2), (3, 4)", "INSERT INTO t (\n    a, -- x\n    b\n)\nVALUES\n    (1, 2),\n    (3, 4)")]
    public void MultiRowColumnsHaveOwnMode(BreakMode mode, int maxInsertLineLength, string source, string expected)
    {
        foreach (var lists in new[] { BreakMode.Always, BreakMode.IfWritten, BreakMode.IfLong, BreakMode.Never })
        {
            Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default with { BreakInsertLists = lists, BreakInsertMultiRowColumns = mode, MaxInsertLineLength = maxInsertLineLength }));
        }
    }

    [Theory]
    [InlineData("INSERT INTO t (a, b)\nVALUES (1, 2)", "INSERT INTO t (\n    a,\n    b\n) VALUES (\n    1,\n    2\n)")]
    [InlineData("INSERT INTO t (a, b)\nSELECT a, b FROM u", "INSERT INTO t (\n    a,\n    b\n)\nSELECT\n    a,\n    b\nFROM u")]
    [InlineData("INSERT INTO t (a, b)\nVALUES (1, 2), (3, 4);\nINSERT INTO t (a, b)\nVALUES (1, 2)", "INSERT INTO t (a, b)\nVALUES\n    (1, 2),\n    (3, 4);\nINSERT INTO t (\n    a,\n    b\n) VALUES (\n    1,\n    2\n)")]
    [InlineData("INSERT INTO t (a, b) VALUES (1, 2), (3, 4)", "INSERT INTO t (a, b) VALUES (1, 2), (3, 4)")]
    [InlineData("INSERT INTO t (a, b)\nOVERRIDING SYSTEM VALUE\nVALUES (1, 2), (3, 4)", "INSERT INTO t (a, b) OVERRIDING SYSTEM VALUE\nVALUES\n    (1, 2),\n    (3, 4)")]
    [InlineData("INSERT INTO t (a, b)\nOUTPUT inserted.a\nVALUES (1, 2), (3, 4)", "INSERT INTO t (a, b)\nOUTPUT inserted.a\nVALUES\n    (1, 2),\n    (3, 4)")]
    [InlineData("INSERT INTO t (a, b)\nOUTPUT inserted.a INTO @x\nVALUES (1, 2), (3, 4)", "INSERT INTO t (a, b)\nOUTPUT inserted.a\nINTO @x\nVALUES\n    (1, 2),\n    (3, 4)")]
    public void OnlyMultiRowColumnsStayOnOneLine(string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default with { BreakInsertLists = BreakMode.Always, BreakInsertMultiRowColumns = BreakMode.Never }));
    }

    [Fact]
    public void LongRowsStayOnOneLine()
    {
        const string source = "INSERT INTO t (a, b)\nVALUES\n    (1, 2),\n    (3333333333, 4444444444)";
        Assert.Equal(source, FormattingSource.Format(source, FormatterOptions.Default with { MaxLineLength = 20 }));
    }

    [Theory]
    [InlineData(BreakMode.Always, 120, "INSERT INTO t (\n    a,\n    b\n)\nVALUES\n/*% if (x) { */\n    (\n        1,\n        2\n    )\n/*% } else { */\n    (\n        3,\n        4\n    )\n/*% } */")]
    [InlineData(BreakMode.IfLong, 120, "INSERT INTO t (a, b)\nVALUES\n/*% if (x) { */\n    (1, 2)\n/*% } else { */\n    (3, 4)\n/*% } */")]
    [InlineData(BreakMode.IfLong, 19, "INSERT INTO t (\n    a,\n    b\n)\nVALUES\n/*% if (x) { */\n    (\n        1,\n        2\n    )\n/*% } else { */\n    (\n        3,\n        4\n    )\n/*% } */")]
    public void AlternativeRowsHaveSameLayout(BreakMode mode, int maxInsertLineLength, string expected)
    {
        const string source = "INSERT INTO t (a, b)\nVALUES\n/*% if (x) { */\n(1, 2)\n/*% } else { */\n(3, 4)\n/*% } */";
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default with { BreakInsertLists = mode, MaxInsertLineLength = maxInsertLineLength }));
    }

    [Theory]
    [InlineData(38, "MERGE INTO t\nUSING u ON a = b\nWHEN NOT MATCHED THEN\n    INSERT (aaaaaaaa, b) VALUES (1, 2)")]
    [InlineData(37, "MERGE INTO t\nUSING u ON a = b\nWHEN NOT MATCHED THEN\n    INSERT (\n        aaaaaaaa,\n        b\n    ) VALUES (\n        1,\n        2\n    )")]
    public void SingleLineMergeInsertsUseInsertLimit(int maxInsertLineLength, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format("MERGE INTO t\nUSING u ON a = b\nWHEN NOT MATCHED THEN\n    INSERT (aaaaaaaa, b) VALUES (1, 2)", FormatterOptions.Default with { BreakInsertStatements = BreakMode.IfLong, BreakInsertLists = BreakMode.Always, MaxInsertLineLength = maxInsertLineLength }));
    }

    [Fact]
    public void ShortInsertLimitKeepsSingleLines()
    {
        const string source = "INSERT INTO t (aaaaaaaa, bbbbbbbb) VALUES (1, 2)";

        Assert.Equal(source, FormattingSource.Format(source, FormatterOptions.Default with { MaxInsertLineLength = 20 }));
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
