namespace BeaverKnife.FormatSql.Core.Formatting;

using BeaverKnife.FormatSql.Core.Options;

public sealed class LongLineTests
{
    [Theory]
    [InlineData(23, LayoutMode.Never, TokenPosition.Trailing, "SELECT aaaa, bbbb, cccc\nFROM t", "SELECT aaaa, bbbb, cccc\nFROM t")]
    [InlineData(22, LayoutMode.Never, TokenPosition.Trailing, "SELECT aaaa, bbbb, cccc\nFROM t", "SELECT\n    aaaa,\n    bbbb,\n    cccc\nFROM t")]
    [InlineData(22, LayoutMode.Never, TokenPosition.Leading, "SELECT aaaa, bbbb, cccc\nFROM t", "SELECT\n    aaaa\n    , bbbb\n    , cccc\nFROM t")]
    [InlineData(23, LayoutMode.Preserve, TokenPosition.Trailing, "SELECT aaaa, bbbb, cccc\nFROM t", "SELECT aaaa, bbbb, cccc\nFROM t")]
    [InlineData(22, LayoutMode.Preserve, TokenPosition.Trailing, "SELECT aaaa, bbbb, cccc\nFROM t", "SELECT\n    aaaa,\n    bbbb,\n    cccc\nFROM t")]
    [InlineData(24, LayoutMode.Preserve, TokenPosition.Leading, "SELECT aaaa#, bbbb, cccc, dddd\nFROM t", "SELECT\n    aaaa#\n    , bbbb\n    , cccc\n    , dddd\nFROM t")]
    [InlineData(24, LayoutMode.Never, TokenPosition.Trailing, "SELECT a\n+ bbbbbbbb, cccccccccc\nFROM t", "SELECT\n    a\n        + bbbbbbbb,\n    cccccccccc\nFROM t")]
    [InlineData(20, LayoutMode.Never, TokenPosition.Trailing, "SELECT a\n+ bbbbbbbbbbbbbbbbbb, c\nFROM t", "SELECT\n    a\n        + bbbbbbbbbbbbbbbbbb,\n    c\nFROM t")]
    [InlineData(30, LayoutMode.Preserve, TokenPosition.Trailing, "SELECT aaaa, bbbb\n+ cccccccccccccccc + fff(dd, ee)\nFROM t", "SELECT\n    aaaa, bbbb\n        + cccccccccccccccc + fff(\n            dd, ee\n        )\nFROM t")]
    [InlineData(20, LayoutMode.Never, TokenPosition.Trailing, "SELECT aaaaaaaaaaaaaaaaaaaaaaaa\nFROM t\nORDER BY aaaa, bbbb, cccc", "SELECT aaaaaaaaaaaaaaaaaaaaaaaa\nFROM t\nORDER BY\n    aaaa,\n    bbbb,\n    cccc")]
    [InlineData(20, LayoutMode.Never, TokenPosition.Trailing, "UPDATE t SET aaaa = 1, bbbb = 2 WHERE c = 1", "UPDATE t\nSET\n    aaaa = 1,\n    bbbb = 2\nWHERE c = 1")]
    [InlineData(20, LayoutMode.Never, TokenPosition.Trailing, "SELECT a\nFROM tttt u, vvvv w, x\nGROUP BY a, b", "SELECT a\nFROM\n    tttt u,\n    vvvv w,\n    x\nGROUP BY a, b")]
    [InlineData(40, LayoutMode.Never, TokenPosition.Trailing, "SELECT DISTINCT ON (aaaaaaaa, bbbbbbbb) c, d\nFROM t", "SELECT DISTINCT ON (aaaaaaaa, bbbbbbbb)\n    c,\n    d\nFROM t")]
    [InlineData(30, LayoutMode.Never, TokenPosition.Trailing, "SELECT DISTINCT ON (aaaaaaaa, bbbbbbbb) c, d\nFROM t", "SELECT DISTINCT ON (\n    aaaaaaaa, bbbbbbbb\n) c, d\nFROM t")]
    [InlineData(30, LayoutMode.Never, TokenPosition.Trailing, "SELECT DISTINCT ON (aaaaaaaaaaaaaaaaaaaaaaaaa) c, d\nFROM t", "SELECT DISTINCT ON (aaaaaaaaaaaaaaaaaaaaaaaaa)\n    c,\n    d\nFROM t")]
    [InlineData(24, LayoutMode.Never, TokenPosition.Trailing, "SELECT DISTINCT ON (aaaa, bbbb), c, d\nFROM t", "SELECT DISTINCT ON (\n    aaaa, bbbb\n), c, d\nFROM t")]
    [InlineData(40, LayoutMode.Never, TokenPosition.Trailing, "SELECT DISTINCT ON (a, b) /* cccccccc */ d, e\nFROM t", "SELECT DISTINCT ON (a, b) /* cccccccc */\n    d,\n    e\nFROM t")]
    [InlineData(39, LayoutMode.Never, TokenPosition.Trailing, "SELECT DISTINCT ON (a, b) /* cccccccc */ d, e\nFROM t", "SELECT DISTINCT ON (\n    a, b\n) /* cccccccc */ d, e\nFROM t")]
    public void ListsAreSplit(int maxLineLength, LayoutMode mode, TokenPosition position, string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default with { MaxLineLength = maxLineLength, BreakListItems = mode, CommaPosition = position }));
    }

    [Theory]
    [InlineData(27, LayoutMode.Never, TokenPosition.Leading, "SELECT a\nFROM t\nWHERE bbbb = 1 AND cccc = 2", "SELECT a\nFROM t\nWHERE bbbb = 1 AND cccc = 2")]
    [InlineData(26, LayoutMode.Never, TokenPosition.Leading, "SELECT a\nFROM t\nWHERE bbbb = 1 AND cccc = 2", "SELECT a\nFROM t\nWHERE\n    bbbb = 1\n    AND cccc = 2")]
    [InlineData(26, LayoutMode.Never, TokenPosition.Trailing, "SELECT a\nFROM t\nWHERE bbbb = 1 AND cccc = 2", "SELECT a\nFROM t\nWHERE\n    bbbb = 1 AND\n    cccc = 2")]
    [InlineData(27, LayoutMode.Preserve, TokenPosition.Leading, "SELECT a\nFROM t\nWHERE bbbb = 1 AND cccc = 2", "SELECT a\nFROM t\nWHERE bbbb = 1 AND cccc = 2")]
    [InlineData(26, LayoutMode.Preserve, TokenPosition.Leading, "SELECT a\nFROM t\nWHERE bbbb = 1 AND cccc = 2", "SELECT a\nFROM t\nWHERE\n    bbbb = 1\n    AND cccc = 2")]
    [InlineData(28, LayoutMode.Never, TokenPosition.Leading, "SELECT a\nFROM t\nWHERE bbbb = 1 AND cccc = 2;", "SELECT a\nFROM t\nWHERE bbbb = 1 AND cccc = 2;")]
    [InlineData(27, LayoutMode.Never, TokenPosition.Leading, "SELECT a\nFROM t\nWHERE bbbb = 1 AND cccc = 2;", "SELECT a\nFROM t\nWHERE\n    bbbb = 1\n    AND cccc = 2;")]
    [InlineData(24, LayoutMode.Never, TokenPosition.Leading, "SELECT a\nFROM t\nWHERE bbbbbb\n= 1 OR cccccccc = 2", "SELECT a\nFROM t\nWHERE\n    bbbbbb\n        = 1\n    OR cccccccc = 2")]
    [InlineData(30, LayoutMode.Preserve, TokenPosition.Leading, "SELECT a\nFROM t\nWHERE bbbb = 1 AND cccc\n= dddddddddddd + fff(eeee, gg)", "SELECT a\nFROM t\nWHERE\n    bbbb = 1 AND cccc\n        = dddddddddddd + fff(\n            eeee,\n            gg\n        )")]
    [InlineData(30, LayoutMode.Preserve, TokenPosition.Leading, "SELECT a\nFROM t\nWHERE bbbb\n= dddddddddddd + fff(eeee, gg) AND cccc = 1", "SELECT a\nFROM t\nWHERE\n    bbbb\n        = dddddddddddd + fff(\n            eeee,\n            gg\n        )\n    AND cccc = 1")]
    [InlineData(24, LayoutMode.Never, TokenPosition.Leading, "SELECT a\nFROM t\nWHERE bbbbbbbb BETWEEN 1 AND 2 OR c = 3", "SELECT a\nFROM t\nWHERE\n    bbbbbbbb BETWEEN 1 AND 2\n    OR c = 3")]
    [InlineData(28, LayoutMode.Never, TokenPosition.Leading, "SELECT a\nFROM t\nWHERE bbbb = 1 AND (cccc = 2 OR dddddddd = 3)", "SELECT a\nFROM t\nWHERE\n    bbbb = 1\n    AND (\n        cccc = 2\n        OR dddddddd = 3\n    )")]
    [InlineData(20, LayoutMode.Never, TokenPosition.Leading, "SELECT a\nFROM t\nGROUP BY a\nHAVING b = 1 AND cccc = 2", "SELECT a\nFROM t\nGROUP BY a\nHAVING\n    b = 1\n    AND cccc = 2")]
    public void ConditionsAreSplit(int maxLineLength, LayoutMode mode, TokenPosition position, string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default with { MaxLineLength = maxLineLength, BreakConditions = mode, LogicalOperatorPosition = position }));
    }

    [Theory]
    [InlineData(30, LayoutMode.Always, LayoutMode.Multiline, TokenPosition.Leading, "SELECT a\nFROM t\nLEFT JOIN Orders o ON o.Id = 1", "SELECT a\nFROM t\nLEFT JOIN Orders o ON o.Id = 1")]
    [InlineData(29, LayoutMode.Always, LayoutMode.Multiline, TokenPosition.Leading, "SELECT a\nFROM t\nLEFT JOIN Orders o ON o.Id = 1", "SELECT a\nFROM t\nLEFT JOIN Orders o\n    ON o.Id = 1")]
    [InlineData(29, LayoutMode.Always, LayoutMode.Multiline, TokenPosition.Trailing, "SELECT a\nFROM t\nLEFT JOIN Orders o ON o.Id = 1", "SELECT a\nFROM t\nLEFT JOIN Orders o ON\n    o.Id = 1")]
    [InlineData(29, LayoutMode.Always, LayoutMode.Never, TokenPosition.Leading, "SELECT a\nFROM t\nLEFT JOIN Orders o ON o.Id = 1", "SELECT a\nFROM t\nLEFT JOIN Orders o\n    ON o.Id = 1")]
    [InlineData(29, LayoutMode.Always, LayoutMode.Preserve, TokenPosition.Leading, "SELECT a\nFROM t\nLEFT JOIN Orders o ON o.Id = 1", "SELECT a\nFROM t\nLEFT JOIN Orders o\n    ON o.Id = 1")]
    [InlineData(31, LayoutMode.Never, LayoutMode.Multiline, TokenPosition.Leading, "SELECT a\nFROM t\nLEFT JOIN u ON b = 1 AND c = 22", "SELECT a\nFROM t\nLEFT JOIN u ON b = 1 AND c = 22")]
    [InlineData(30, LayoutMode.Never, LayoutMode.Multiline, TokenPosition.Leading, "SELECT a\nFROM t\nLEFT JOIN u ON b = 1 AND c = 22", "SELECT a\nFROM t\nLEFT JOIN u\n    ON b = 1 AND c = 22")]
    [InlineData(22, LayoutMode.Never, LayoutMode.Multiline, TokenPosition.Leading, "SELECT a\nFROM t\nLEFT JOIN u ON b = 1 AND c = 22", "SELECT a\nFROM t\nLEFT JOIN u\n    ON b = 1\n    AND c = 22")]
    [InlineData(30, LayoutMode.Never, LayoutMode.Multiline, TokenPosition.Trailing, "SELECT a\nFROM t\nLEFT JOIN u ON b = 1 AND c = 22", "SELECT a\nFROM t\nLEFT JOIN u ON\n    b = 1 AND c = 22")]
    [InlineData(18, LayoutMode.Never, LayoutMode.Multiline, TokenPosition.Trailing, "SELECT a\nFROM t\nLEFT JOIN u ON b = 1 AND c = 22", "SELECT a\nFROM t\nLEFT JOIN u ON\n    b = 1\n    AND c = 22")]
    [InlineData(30, LayoutMode.Preserve, LayoutMode.Multiline, TokenPosition.Leading, "SELECT a\nFROM t\nLEFT JOIN u ON b = 1 AND c = 22", "SELECT a\nFROM t\nLEFT JOIN u\n    ON b = 1\n    AND c = 22")]
    [InlineData(30, LayoutMode.Preserve, LayoutMode.Never, TokenPosition.Leading, "SELECT a\nFROM t\nLEFT JOIN u ON b = 1 AND c = 22", "SELECT a\nFROM t\nLEFT JOIN u ON b = 1\n    AND c = 22")]
    [InlineData(30, LayoutMode.Preserve, LayoutMode.Preserve, TokenPosition.Leading, "SELECT a\nFROM t\nLEFT JOIN u ON b = 1 AND c = 22", "SELECT a\nFROM t\nLEFT JOIN u ON b = 1\n    AND c = 22")]
    [InlineData(30, LayoutMode.Preserve, LayoutMode.Multiline, TokenPosition.Trailing, "SELECT a\nFROM t\nLEFT JOIN u ON b = 1 AND c = 22", "SELECT a\nFROM t\nLEFT JOIN u ON\n    b = 1\n    AND c = 22")]
    [InlineData(32, LayoutMode.Never, LayoutMode.Multiline, TokenPosition.Leading, "SELECT a\nFROM t\nLEFT JOIN u ON (b = 1 AND c = 2)", "SELECT a\nFROM t\nLEFT JOIN u ON (b = 1 AND c = 2)")]
    [InlineData(31, LayoutMode.Never, LayoutMode.Multiline, TokenPosition.Leading, "SELECT a\nFROM t\nLEFT JOIN u ON (b = 1 AND c = 2)", "SELECT a\nFROM t\nLEFT JOIN u\n    ON (b = 1 AND c = 2)")]
    [InlineData(22, LayoutMode.Never, LayoutMode.Multiline, TokenPosition.Leading, "SELECT a\nFROM t\nLEFT JOIN u ON (b = 1 AND c = 2)", "SELECT a\nFROM t\nLEFT JOIN u\n    ON (\n        b = 1\n        AND c = 2\n    )")]
    [InlineData(30, LayoutMode.Never, LayoutMode.Multiline, TokenPosition.Trailing, "SELECT a\nFROM t\nLEFT JOIN u ON (b = 1 AND c = 2)", "SELECT a\nFROM t\nLEFT JOIN u ON (\n    b = 1 AND c = 2\n)")]
    [InlineData(18, LayoutMode.Never, LayoutMode.Multiline, TokenPosition.Trailing, "SELECT a\nFROM t\nLEFT JOIN u ON (b = 1 AND c = 2)", "SELECT a\nFROM t\nLEFT JOIN u ON (\n    b = 1\n    AND c = 2\n)")]
    [InlineData(30, LayoutMode.Preserve, LayoutMode.Multiline, TokenPosition.Leading, "SELECT a\nFROM t\nLEFT JOIN u ON (b = 1 AND c = 2)", "SELECT a\nFROM t\nLEFT JOIN u\n    ON (\n        b = 1\n        AND c = 2\n    )")]
    [InlineData(30, LayoutMode.Preserve, LayoutMode.Multiline, TokenPosition.Trailing, "SELECT a\nFROM t\nLEFT JOIN u ON (b = 1 AND c = 2)", "SELECT a\nFROM t\nLEFT JOIN u ON (\n    b = 1\n    AND c = 2\n)")]
    [InlineData(32, LayoutMode.Always, LayoutMode.Multiline, TokenPosition.Leading, "SELECT a\nFROM t\nLEFT JOIN Orders o ON (o.Id = 1)", "SELECT a\nFROM t\nLEFT JOIN Orders o ON (o.Id = 1)")]
    [InlineData(31, LayoutMode.Always, LayoutMode.Multiline, TokenPosition.Leading, "SELECT a\nFROM t\nLEFT JOIN Orders o ON (o.Id = 1)", "SELECT a\nFROM t\nLEFT JOIN Orders o\n    ON (o.Id = 1)")]
    [InlineData(31, LayoutMode.Always, LayoutMode.Multiline, TokenPosition.Trailing, "SELECT a\nFROM t\nLEFT JOIN Orders o ON (o.Id = 1)", "SELECT a\nFROM t\nLEFT JOIN Orders o ON (\n    o.Id = 1\n)")]
    [InlineData(25, LayoutMode.Always, LayoutMode.Never, TokenPosition.Leading, "SELECT a\nFROM t\nLEFT JOIN uuuuuuuuuu ON (b = 1 AND c = 2)", "SELECT a\nFROM t\nLEFT JOIN uuuuuuuuuu ON (\n    b = 1\n    AND c = 2\n)")]
    [InlineData(24, LayoutMode.Always, LayoutMode.Never, TokenPosition.Leading, "SELECT a\nFROM t\nLEFT JOIN uuuuuuuuuu ON (b = 1 AND c = 2)", "SELECT a\nFROM t\nLEFT JOIN uuuuuuuuuu\n    ON (\n        b = 1\n        AND c = 2\n    )")]
    [InlineData(24, LayoutMode.Always, LayoutMode.Never, TokenPosition.Trailing, "SELECT a\nFROM t\nLEFT JOIN uuuuuuuuuu ON (b = 1 AND c = 2)", "SELECT a\nFROM t\nLEFT JOIN uuuuuuuuuu ON (\n    b = 1\n    AND c = 2\n)")]
    [InlineData(30, LayoutMode.Always, LayoutMode.Multiline, TokenPosition.Leading, "SELECT a\nFROM t\nLEFT JOIN u USING (bbbb, cccc)", "SELECT a\nFROM t\nLEFT JOIN u USING (bbbb, cccc)")]
    [InlineData(29, LayoutMode.Always, LayoutMode.Multiline, TokenPosition.Leading, "SELECT a\nFROM t\nLEFT JOIN u USING (bbbb, cccc)", "SELECT a\nFROM t\nLEFT JOIN u\n    USING (bbbb, cccc)")]
    [InlineData(29, LayoutMode.Always, LayoutMode.Multiline, TokenPosition.Trailing, "SELECT a\nFROM t\nLEFT JOIN u USING (bbbb, cccc)", "SELECT a\nFROM t\nLEFT JOIN u USING (\n    bbbb,\n    cccc\n)")]
    [InlineData(29, LayoutMode.Always, LayoutMode.Preserve, TokenPosition.Trailing, "SELECT a\nFROM t\nLEFT JOIN u USING (bbbb, cccc)", "SELECT a\nFROM t\nLEFT JOIN u USING (\n    bbbb,\n    cccc\n)")]
    [InlineData(20, LayoutMode.Always, LayoutMode.Multiline, TokenPosition.Leading, "SELECT a\nFROM t\nLEFT JOIN u USING (bbbb, cccc)", "SELECT a\nFROM t\nLEFT JOIN u\n    USING (\n        bbbb,\n        cccc\n    )")]
    [InlineData(20, LayoutMode.Always, LayoutMode.Multiline, TokenPosition.Trailing, "SELECT a\nFROM t\nLEFT JOIN u USING (bbbbbbbbbb)", "SELECT a\nFROM t\nLEFT JOIN u USING (bbbbbbbbbb)")]
    [InlineData(20, LayoutMode.Never, LayoutMode.Multiline, TokenPosition.Trailing, "SELECT a\nFROM t\nLEFT JOIN u USING (bbbb, cccc)", "SELECT a\nFROM t\nLEFT JOIN u USING (\n    bbbb,\n    cccc\n)")]
    [InlineData(38, LayoutMode.Always, LayoutMode.Multiline, TokenPosition.Leading, "SELECT a\nFROM t\nJOIN fffffff(aaaaaaaa, bbbbbbbb) u ON b = 1", "SELECT a\nFROM t\nJOIN fffffff(aaaaaaaa, bbbbbbbb) u\n    ON b = 1")]
    [InlineData(30, LayoutMode.Always, LayoutMode.Multiline, TokenPosition.Leading, "SELECT a\nFROM t\nJOIN fffffff(aaaaaaaa, bbbbbbbb) u ON b = 1", "SELECT a\nFROM t\nJOIN fffffff(\n    aaaaaaaa,\n    bbbbbbbb\n) u ON b = 1")]
    [InlineData(20, LayoutMode.Always, LayoutMode.Multiline, TokenPosition.Leading, "SELECT a\nFROM t\nJOIN fffffff(aaaaaaaa, bbbbbbbb) u ON bbbb = cccccc", "SELECT a\nFROM t\nJOIN fffffff(\n    aaaaaaaa,\n    bbbbbbbb\n) u ON bbbb = cccccc")]
    [InlineData(35, LayoutMode.Always, LayoutMode.Multiline, TokenPosition.Leading, "SELECT a\nFROM t\nJOIN ffff(aaaa, bbbb) u /* cccc */ ON b = 1", "SELECT a\nFROM t\nJOIN ffff(aaaa, bbbb) u /* cccc */\n    ON b = 1")]
    [InlineData(33, LayoutMode.Always, LayoutMode.Multiline, TokenPosition.Leading, "SELECT a\nFROM t\nJOIN ffff(aaaa, bbbb) u /* cccc */ ON b = 1", "SELECT a\nFROM t\nJOIN ffff(\n    aaaa,\n    bbbb\n) u /* cccc */ ON b = 1")]
    [InlineData(33, LayoutMode.Never, LayoutMode.Multiline, TokenPosition.Leading, "SELECT a\nFROM t\nJOIN ffff(aaaa, bbbb) u /* cccc */ ON (b = 1 AND c = 2)", "SELECT a\nFROM t\nJOIN ffff(\n    aaaa,\n    bbbb\n) u /* cccc */\n    ON (b = 1 AND c = 2)")]
    [InlineData(25, LayoutMode.Never, LayoutMode.Preserve, TokenPosition.Trailing, "SELECT a\nFROM t\nJOIN u ON\n-- c\n(bbbbbbbb\n= 1 AND c = 2)", "SELECT a\nFROM t\nJOIN u ON\n    -- c\n    (\n        bbbbbbbb\n            = 1 AND c = 2\n    )")]
    [InlineData(25, LayoutMode.Never, LayoutMode.Preserve, TokenPosition.Trailing, "SELECT a\nFROM t\nJOIN u ON -- c\n(bbbbbbbb\n= 1 AND c = 2)", "SELECT a\nFROM t\nJOIN u ON -- c\n    (\n        bbbbbbbb\n            = 1 AND c = 2\n    )")]
    [InlineData(29, LayoutMode.Never, LayoutMode.Preserve, TokenPosition.Leading, "SELECT a\nFROM t\nJOIN u ON\n-- c\n(bbbbbbbb\n= 1 AND c = 2)", "SELECT a\nFROM t\nJOIN u\n    ON\n        -- c\n        (\n            bbbbbbbb\n                = 1 AND c = 2\n        )")]
    public void JoinConditionsAreSplit(int maxLineLength, LayoutMode conditions, LayoutMode joinConditions, TokenPosition position, string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default with { MaxLineLength = maxLineLength, BreakConditions = conditions, BreakJoinConditions = joinConditions, JoinOnPosition = position }));
    }

    [Theory]
    [InlineData(40, "SELECT fff(aaaa, bbbb) + ggg(cccc, dddd)\nFROM t", "SELECT fff(aaaa, bbbb) + ggg(cccc, dddd)\nFROM t")]
    [InlineData(39, "SELECT fff(aaaa, bbbb) + ggg(cccc, dddd)\nFROM t", "SELECT fff(\n    aaaa,\n    bbbb\n) + ggg(cccc, dddd)\nFROM t")]
    [InlineData(22, "SELECT fff(aaaa, bbbb) + ggg(cccc, dddddddd) + 1\nFROM t", "SELECT fff(\n    aaaa,\n    bbbb\n) + ggg(\n    cccc,\n    dddddddd\n) + 1\nFROM t")]
    [InlineData(24, "SELECT f(a, b) + ggg(cccc, dddddddd) + h(e, f)\nFROM t", "SELECT f(\n    a,\n    b\n) + ggg(\n    cccc,\n    dddddddd\n) + h(e, f)\nFROM t")]
    [InlineData(35, "SELECT /* cccccccc */ fff(aaaa, bbbb), c\nFROM t", "SELECT /* cccccccc */\n    fff(aaaa, bbbb),\n    c\nFROM t")]
    [InlineData(34, "SELECT /* cccccccc */ fff(aaaa, bbbb), c\nFROM t", "SELECT /* cccccccc */\n    fff(aaaa, bbbb),\n    c\nFROM t")]
    [InlineData(24, "SELECT fff(aa, g(b, c)) + hhhh(dddddddd, eeeeeeee)\nFROM t", "SELECT fff(\n    aa,\n    g(b, c)\n) + hhhh(\n    dddddddd,\n    eeeeeeee\n)\nFROM t")]
    [InlineData(20, "SELECT fff(aaaaaaaaaaaa) + (bbbb + cccc)\nFROM t", "SELECT fff(aaaaaaaaaaaa) + (bbbb + cccc)\nFROM t")]
    [InlineData(28, "SELECT ggg(fff(aaaaaaaa, bbbbbbbb))\nFROM t", "SELECT ggg(\n    fff(aaaaaaaa, bbbbbbbb)\n)\nFROM t")]
    [InlineData(24, "SELECT (ffff(aaaa, bbbb) + gggg(cccc)) * 2\nFROM t", "SELECT (\n    ffff(\n        aaaa,\n        bbbb\n    ) + gggg(cccc)\n) * 2\nFROM t")]
    [InlineData(30, "SELECT a\nFROM t\nWHERE bbbbbbbbbbbb = 1 OR (cccccccc = 1 AND dddddddd = 1)", "SELECT a\nFROM t\nWHERE\n    bbbbbbbbbbbb = 1\n    OR (\n        cccccccc = 1\n        AND dddddddd = 1\n    )")]
    [InlineData(30, "SELECT a\nFROM t\nWHERE bbbbbbbbbbbb = 1 AND (cccc BETWEEN 11111 AND 22222)", "SELECT a\nFROM t\nWHERE\n    bbbbbbbbbbbb = 1\n    AND (cccc BETWEEN 11111 AND 22222)")]
    [InlineData(30, "SELECT a\nFROM t\nWHERE bbbbbbbbbbbb = 1 AND (cccc BETWEEN 11111 AND 22222 OR d = 1)", "SELECT a\nFROM t\nWHERE\n    bbbbbbbbbbbb = 1\n    AND (\n        cccc BETWEEN 11111 AND 22222\n        OR d = 1\n    )")]
    [InlineData(30, "SELECT COALESCE(aaaa, COALESCE(bbbb, COALESCE(cccc, dddd))) AS e\nFROM t", "SELECT COALESCE(\n    aaaa,\n    COALESCE(\n        bbbb,\n        COALESCE(cccc, dddd)\n    )\n) AS e\nFROM t")]
    [InlineData(24, "SELECT a\nFROM t\nWHERE bbbb IN (cccc, dddd)\nAND (e = 1 OR ffffffff = 2)", "SELECT a\nFROM t\nWHERE\n    bbbb IN (cccc, dddd)\n    AND (\n        e = 1\n        OR ffffffff = 2\n    )")]
    [InlineData(30, "SELECT a\nFROM t\nCROSS APPLY fffffff(aaaaaaaa, bbbbbbbb) u", "SELECT a\nFROM t\nCROSS APPLY fffffff(\n    aaaaaaaa,\n    bbbbbbbb\n) u")]
    [InlineData(30, "SELECT SUM(aaaaaaaa) OVER (PARTITION BY bbbb) AS cccc\nFROM t", "SELECT SUM(aaaaaaaa) OVER (\n    PARTITION BY bbbb\n) AS cccc\nFROM t")]
    [InlineData(30, "SELECT SUM(aaaaaaaa) OVER (ORDER BY bbbb) AS cccc\nFROM t", "SELECT SUM(aaaaaaaa) OVER (\n    ORDER BY bbbb\n) AS cccc\nFROM t")]
    [InlineData(40, "SELECT ROW_NUMBER() OVER (PARTITION BY aaaa ORDER BY bbbb DESC) AS cccc\nFROM t", "SELECT ROW_NUMBER() OVER (\n    PARTITION BY aaaa\n    ORDER BY bbbb DESC\n) AS cccc\nFROM t")]
    [InlineData(28, "SELECT ROW_NUMBER() OVER (PARTITION BY aaaa, bbbb, cccc, dddd ORDER BY bbbb DESC ROWS 2 PRECEDING) AS cccc\nFROM t", "SELECT ROW_NUMBER() OVER (\n    PARTITION BY aaaa, bbbb, cccc, dddd\n    ORDER BY bbbb DESC\n    ROWS 2 PRECEDING\n) AS cccc\nFROM t")]
    [InlineData(12, "SELECT yyyy USING (a, u.bbbb)\nFROM t", "SELECT yyyy USING (\n    a,\n    u.bbbb\n)\nFROM t")]
    public void ParenthesesAreSplit(int maxLineLength, string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default with { MaxLineLength = maxLineLength }));
    }

    [Theory]
    [InlineData(43, LayoutMode.Never, ClosePosition.Outer, "SELECT a\nFROM t\nWHERE bbbb IN (SELECT c FROM u WHERE d = 1)", "SELECT a\nFROM t\nWHERE bbbb IN (SELECT c FROM u WHERE d = 1)")]
    [InlineData(42, LayoutMode.Never, ClosePosition.Outer, "SELECT a\nFROM t\nWHERE bbbb IN (SELECT c FROM u WHERE d = 1)", "SELECT a\nFROM t\nWHERE bbbb IN (\n    SELECT c\n    FROM u\n    WHERE d = 1\n)")]
    [InlineData(42, LayoutMode.Always, ClosePosition.Outer, "SELECT a\nFROM t\nWHERE bbbb IN (SELECT c FROM u WHERE d = 1)", "SELECT a\nFROM t\nWHERE\n    bbbb IN\n        (\n            SELECT c\n            FROM u\n            WHERE d = 1\n        )")]
    [InlineData(20, LayoutMode.Never, ClosePosition.Outer, "SELECT f(a SELECT b FROM t)", "SELECT f(\n    a SELECT b FROM t\n)")]
    [InlineData(20, LayoutMode.Never, ClosePosition.Outer, "SELECT f((SELECT a FROM t))", "SELECT f(\n    (\n        SELECT a\n        FROM t\n    )\n)")]
    [InlineData(38, LayoutMode.Never, ClosePosition.Outer, "SELECT a\nFROM (SELECT bbbb FROM u WHERE d = 1) v", "SELECT a\nFROM (\n    SELECT bbbb\n    FROM u\n    WHERE d = 1\n) v")]
    [InlineData(38, LayoutMode.Never, ClosePosition.Inner, "SELECT a\nFROM (SELECT bbbb FROM u WHERE d = 1) v", "SELECT a\nFROM (\n    SELECT bbbb\n    FROM u\n    WHERE d = 1\n    ) v")]
    [InlineData(40, LayoutMode.Never, ClosePosition.Outer, "SELECT a\nFROM t\nWHERE bbbb IN (SELECT c FROM u WHERE d IN (SELECT e FROM v WHERE f = 1))", "SELECT a\nFROM t\nWHERE bbbb IN (\n    SELECT c\n    FROM u\n    WHERE d IN (\n        SELECT e\n        FROM v\n        WHERE f = 1\n    )\n)")]
    [InlineData(30, LayoutMode.Never, ClosePosition.Outer, "SELECT a\nFROM t\nWHERE EXISTS (SELECT 1 FROM u) AND bbbb IN (SELECT c FROM u WHERE d = 1)", "SELECT a\nFROM t\nWHERE\n    EXISTS (SELECT 1 FROM u)\n    AND bbbb IN (\n        SELECT c\n        FROM u\n        WHERE d = 1\n    )")]
    public void SubqueriesAreSplit(int maxLineLength, LayoutMode before, ClosePosition position, string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default with { MaxLineLength = maxLineLength, BreakSubqueries = LayoutMode.Never, BreakBeforeSubqueries = before, DerivedTableClosePosition = position }));
    }

    [Theory]
    [InlineData(51, LayoutMode.Never, "SELECT CASE WHEN aaaa = 1 THEN b ELSE 0 END AS cccc\nFROM t", "SELECT CASE WHEN aaaa = 1 THEN b ELSE 0 END AS cccc\nFROM t")]
    [InlineData(50, LayoutMode.Never, "SELECT CASE WHEN aaaa = 1 THEN b ELSE 0 END AS cccc\nFROM t", "SELECT\n    CASE\n        WHEN aaaa = 1 THEN b\n        ELSE 0\n    END AS cccc\nFROM t")]
    [InlineData(24, LayoutMode.Never, "SELECT SUM(CASE WHEN aaaa = 1 THEN b ELSE 0 END) AS cccc\nFROM t", "SELECT SUM(\n    CASE\n        WHEN aaaa = 1 THEN b\n        ELSE 0\n    END\n) AS cccc\nFROM t")]
    [InlineData(30, LayoutMode.Always, "SELECT dddd = CASE WHEN aaaa = 1 THEN b ELSE 0 END, e\nFROM t", "SELECT\n    dddd =\n        CASE\n            WHEN aaaa = 1 THEN b\n            ELSE 0\n        END,\n    e\nFROM t")]
    [InlineData(36, LayoutMode.Never, "SELECT CASE WHEN aaaa = 1 THEN CASE WHEN bbbb = 1 THEN 2 END END\nFROM t", "SELECT\n    CASE\n        WHEN aaaa = 1 THEN CASE\n            WHEN bbbb = 1 THEN 2\n        END\n    END\nFROM t")]
    [InlineData(28, LayoutMode.Never, "SELECT CASE fff(aaaaaaaa, bbbbbbbb) WHEN 1 THEN 2 END\nFROM t", "SELECT\n    CASE fff(\n        aaaaaaaa,\n        bbbbbbbb\n    )\n        WHEN 1 THEN 2\n    END\nFROM t")]
    [InlineData(24, LayoutMode.Never, "SELECT CASE WHEN a = 1 THEN fff(aaaa, bbbb) END\nFROM t", "SELECT\n    CASE\n        WHEN a = 1 THEN fff(\n            aaaa,\n            bbbb\n        )\n    END\nFROM t")]
    [InlineData(20, LayoutMode.Never, "SELECT CASE aaaa = 1 AND bbbb = 2 WHEN TRUE THEN 2 END\nFROM t", "SELECT\n    CASE aaaa = 1 AND bbbb = 2\n        WHEN TRUE THEN 2\n    END\nFROM t")]
    [InlineData(20, LayoutMode.Never, "SELECT CASE fff(aaaaaaaa, bbbbbbbb) END\nFROM t", "SELECT\n    CASE fff(\n        aaaaaaaa,\n        bbbbbbbb\n    )\n    END\nFROM t")]
    [InlineData(32, LayoutMode.Never, "SELECT CASE fff(aaaaaaaa, bbbbbbbb) END\nFROM t", "SELECT\n    CASE fff(aaaaaaaa, bbbbbbbb)\n    END\nFROM t")]
    public void CaseIsSplit(int maxLineLength, LayoutMode before, string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default with { MaxLineLength = maxLineLength, BreakCase = LayoutMode.Never, BreakBeforeCase = before }));
    }

    [Theory]
    [InlineData(41, TokenPosition.Leading, "SELECT CASE WHEN aaaa = 1 AND bbbb = 2 THEN 3 ELSE 4 END\nFROM t", "SELECT\n    CASE\n        WHEN aaaa = 1 AND bbbb = 2 THEN 3\n        ELSE 4\n    END\nFROM t")]
    [InlineData(40, TokenPosition.Leading, "SELECT CASE WHEN aaaa = 1 AND bbbb = 2 THEN 3 ELSE 4 END\nFROM t", "SELECT\n    CASE\n        WHEN aaaa = 1\n            AND bbbb = 2 THEN 3\n        ELSE 4\n    END\nFROM t")]
    [InlineData(24, TokenPosition.Trailing, "SELECT CASE WHEN aaaa = 1 AND bbbb = 2 THEN 3 ELSE 4 END\nFROM t", "SELECT\n    CASE\n        WHEN aaaa = 1 AND\n            bbbb = 2 THEN 3\n        ELSE 4\n    END\nFROM t")]
    [InlineData(24, TokenPosition.Leading, "SELECT CASE WHEN a = 1 AND b = 2 THEN 3 WHEN aaaa = 1 OR b = 2 THEN 3 END\nFROM t", "SELECT\n    CASE\n        WHEN a = 1\n            AND b = 2 THEN 3\n        WHEN aaaa = 1\n            OR b = 2 THEN 3\n    END\nFROM t")]
    [InlineData(30, TokenPosition.Leading, "SELECT CASE WHEN aaaaaaaa BETWEEN 1 AND 2 AND b = 3 THEN 4 END\nFROM t", "SELECT\n    CASE\n        WHEN aaaaaaaa BETWEEN 1 AND 2\n            AND b = 3 THEN 4\n    END\nFROM t")]
    [InlineData(28, TokenPosition.Leading, "SELECT CASE WHEN a BETWEEN 1 THEN 2 WHEN bbbb = 1 AND cccc = 2 THEN 3 END\nFROM t", "SELECT\n    CASE\n        WHEN a BETWEEN 1 THEN 2\n        WHEN bbbb = 1\n            AND cccc = 2 THEN 3\n    END\nFROM t")]
    [InlineData(30, TokenPosition.Leading, "SELECT CASE WHEN aaaa = 1 THEN bbbbbbbbbb = 2 AND cccc = 3 END\nFROM t", "SELECT\n    CASE\n        WHEN aaaa = 1 THEN bbbbbbbbbb = 2 AND cccc = 3\n    END\nFROM t")]
    [InlineData(28, TokenPosition.Leading, "SELECT CASE WHEN aaaa = 1 AND (bbbb = 2 OR cccc = 3) THEN 4 END\nFROM t", "SELECT\n    CASE\n        WHEN aaaa = 1\n            AND (\n                bbbb = 2\n                OR cccc = 3\n            ) THEN 4\n    END\nFROM t")]
    [InlineData(30, TokenPosition.Leading, "SELECT CASE WHEN aaaa = 1 AND\nbbbbbbbbbbbbbbbbbbbb THEN 2 END\nFROM t", "SELECT\n    CASE\n        WHEN aaaa = 1\n            AND bbbbbbbbbbbbbbbbbbbb THEN 2\n    END\nFROM t")]
    [InlineData(28, TokenPosition.Leading, "SELECT CASE WHEN aaaa = 1\nAND\nbbbb = 2 /* c */ AND -- d\ncccc = 3 THEN 4 END\nFROM t", "SELECT\n    CASE\n        WHEN aaaa = 1\n            AND bbbb = 2 /* c */\n            AND -- d\n            cccc = 3 THEN 4\n    END\nFROM t")]
    [InlineData(28, TokenPosition.Trailing, "SELECT CASE WHEN aaaa = 1\nAND\nbbbb = 2 /* c */ AND -- d\ncccc = 3 THEN 4 END\nFROM t", "SELECT\n    CASE\n        WHEN aaaa = 1 AND\n            bbbb = 2 /* c */ AND -- d\n            cccc = 3 THEN 4\n    END\nFROM t")]
    [InlineData(80, TokenPosition.Leading, "SELECT CASE WHEN aaaa = 1 AND\nbbbb = 2\nOR (\nc = 3) THEN 3 ELSE 4 END\nFROM t", "SELECT\n    CASE\n        WHEN aaaa = 1 AND\n            bbbb = 2\n            OR (c = 3) THEN 3\n        ELSE 4\n    END\nFROM t")]
    [InlineData(34, TokenPosition.Leading, "SELECT CASE WHEN aaaa = 1 OR\nbbbbbb = 2 + fff(c, d)\nOR e = 3 THEN 4 END\nFROM t", "SELECT\n    CASE\n        WHEN aaaa = 1 OR\n            bbbbbb = 2 + fff(c, d)\n            OR e = 3 THEN 4\n    END\nFROM t")]
    [InlineData(33, TokenPosition.Leading, "SELECT CASE WHEN aaaa = 1 OR\nbbbbbb = 2 + fff(c, d)\nOR e = 3 THEN 4 END\nFROM t", "SELECT\n    CASE\n        WHEN aaaa = 1\n            OR bbbbbb = 2 + fff(\n                c,\n                d\n            )\n            OR e = 3 THEN 4\n    END\nFROM t")]
    [InlineData(33, TokenPosition.Leading, "SELECT CASE WHEN aaaa = 1 OR\n/* f */ bbbbbb = 2 + ffffff(c)\nOR e = 3 THEN 4 END\nFROM t", "SELECT\n    CASE\n        WHEN aaaa = 1\n            OR /* f */ bbbbbb = 2 + ffffff(c)\n            OR e = 3 THEN 4\n    END\nFROM t")]
    public void WhenConditionsAreSplit(int maxLineLength, TokenPosition position, string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default with { MaxLineLength = maxLineLength, LogicalOperatorPosition = position }));
    }

    [Theory]
    [InlineData(30, "SELECT aaaa FROM t WHERE b = 1", "SELECT aaaa FROM t WHERE b = 1")]
    [InlineData(29, "SELECT aaaa FROM t WHERE b = 1", "SELECT aaaa\nFROM t\nWHERE b = 1")]
    [InlineData(20, "SELECT aaaa, bbbb FROM t", "SELECT\n    aaaa,\n    bbbb\nFROM t")]
    [InlineData(15, "SELECT a FROM t;", "SELECT a\nFROM t;")]
    [InlineData(16, "SELECT a FROM t;", "SELECT a FROM t;")]
    [InlineData(15, "SELECT a FROM t\n;", "SELECT a\nFROM t;")]
    [InlineData(15, "SELECT a FROM t; SELECT b FROM u", "SELECT a\nFROM t;\nSELECT b FROM u")]
    [InlineData(15, "SELECT a FROM t -- cccccc", "SELECT a FROM t -- cccccc")]
    [InlineData(15, "SELECT a FROM t /* c */", "SELECT a\nFROM t /* c */")]
    [InlineData(15, "SELECT a FROM t\n/* c */;", "SELECT a FROM t\n/* c */;")]
    [InlineData(23, "SELECT a FROM t /* c */", "SELECT a FROM t /* c */")]
    [InlineData(20, "SELECT a FROM t WHERE b = 1 -- cccccc", "SELECT a\nFROM t\nWHERE b = 1 -- cccccc")]
    [InlineData(20, "DELETE FROM tttt WHERE c = 1", "DELETE FROM tttt\nWHERE c = 1")]
    [InlineData(20, "UPDATE t SET aaaa = 1 WHERE c = 1", "UPDATE t\nSET aaaa = 1\nWHERE c = 1")]
    public void StatementsAreSplit(int maxLineLength, string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default with { MaxLineLength = maxLineLength }));
    }

    [Theory]
    [InlineData(15, "/* c */ SELECT a FROM t", "/* c */ SELECT a FROM t")]
    [InlineData(14, "/* c */ SELECT a FROM t", "/* c */ SELECT a\nFROM t")]
    [InlineData(15, "/* c\nd */ SELECT a FROM t", "/* c\nd */ SELECT a FROM t")]
    [InlineData(14, "/* c\nd */ SELECT a FROM t", "/* c\nd */ SELECT a\nFROM t")]
    [InlineData(15, "/*% if (x) { */\n/* c */ SELECT a FROM t\n/*% } */", "/*% if (x) { */\n/* c */ SELECT a FROM t\n/*% } */")]
    [InlineData(14, "/*% if (x) { */\n/* c */ SELECT a FROM t\n/*% } */", "/*% if (x) { */\n/* c */ SELECT a\nFROM t\n/*% } */")]
    [InlineData(25, "/* cccccccc */ SELECT DISTINCT ON (a, b) d, eeee\nFROM t", "/* cccccccc */ SELECT DISTINCT ON (a, b)\n    d,\n    eeee\nFROM t")]
    [InlineData(24, "/* cccccccc */ SELECT DISTINCT ON (a, b) d, eeee\nFROM t", "/* cccccccc */ SELECT DISTINCT ON (\n    a, b\n) d, eeee\nFROM t")]
    [InlineData(25, "/*% if (x) { */\n/* cccccccc */ SELECT DISTINCT ON (a, b) d, eeee\nFROM t\n/*% } */", "/*% if (x) { */\n/* cccccccc */ SELECT DISTINCT ON (a, b)\n    d,\n    eeee\nFROM t\n/*% } */")]
    [InlineData(24, "/*% if (x) { */\n/* cccccccc */ SELECT DISTINCT ON (a, b) d, eeee\nFROM t\n/*% } */", "/*% if (x) { */\n/* cccccccc */ SELECT DISTINCT ON (\n    a, b\n) d, eeee\nFROM t\n/*% } */")]
    [InlineData(40, "/* cccccccc */ /*% if (x) { */ SELECT a FROM t /*% } */", "/* cccccccc */ /*% if (x) { */ SELECT a FROM t /*% } */")]
    [InlineData(39, "/* cccccccc */ /*% if (x) { */ SELECT a FROM t /*% } */", "/* cccccccc */\n/*% if (x) { */\nSELECT a FROM t\n/*% } */")]
    public void CommentsBeforeStatementAreNotMeasured(int maxLineLength, string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default with { MaxLineLength = maxLineLength, BreakListItems = LayoutMode.Never }));
    }

    [Theory]
    [InlineData(30, "SELECT a FROM t WHERE b = 'ccc\nddddddddddddddddddddddddddddd'", "SELECT a FROM t WHERE b = 'ccc\nddddddddddddddddddddddddddddd'")]
    [InlineData(29, "SELECT a FROM t WHERE b = 'ccc\nddddddddddddddddddddddddddddd'", "SELECT a\nFROM t\nWHERE b = 'ccc\nddddddddddddddddddddddddddddd'")]
    [InlineData(30, "SELECT a FROM t WHERE b = /* c\nddddddddddddddddddddddddddddd */ 1", "SELECT a FROM t WHERE b = /* c\nddddddddddddddddddddddddddddd */ 1")]
    [InlineData(29, "SELECT a FROM t WHERE b = /* c\nddddddddddddddddddddddddddddd */ 1", "SELECT a\nFROM t\nWHERE b = /* c\nddddddddddddddddddddddddddddd */ 1")]
    [InlineData(30, "SELECT aaaaaaaaaa, /* bbbbbb\nb */ cccccc, dddddd, eeeeee\nFROM t", "SELECT aaaaaaaaaa, /* bbbbbb\nb */ cccccc, dddddd, eeeeee\nFROM t")]
    [InlineData(27, "SELECT aaaaaaaaaa, /* bbbbbb\nb */ cccccc, dddddd, eeeeee\nFROM t", "SELECT\n    aaaaaaaaaa,\n    /* bbbbbb\nb */ cccccc,\n    dddddd,\n    eeeeee\nFROM t")]
    [InlineData(30, "SELECT aaaaaaaaaa, 'bbbbbb\nb', cccccc, dddddd, eeeeee, fffff\nFROM t", "SELECT aaaaaaaaaa, 'bbbbbb\nb', cccccc, dddddd, eeeeee, fffff\nFROM t")]
    [InlineData(25, "SELECT aaaaaaaaaa, bbbbbb -- cccccccccc\n, dddddd\nFROM t", "SELECT\n    aaaaaaaaaa, bbbbbb -- cccccccccc\n    , dddddd\nFROM t")]
    [InlineData(25, "SELECT aaaaaaaaaa, bbbbbb /* cccc */\n, dddddd\nFROM t", "SELECT\n    aaaaaaaaaa,\n    bbbbbb /* cccc */,\n    dddddd\nFROM t")]
    [InlineData(30, "SELECT\n-- a\naaaaaaaaaa, bbbbbbbbbb, cccccccccc\nFROM t", "SELECT\n    -- a\n    aaaaaaaaaa,\n    bbbbbbbbbb,\n    cccccccccc\nFROM t")]
    public void LinesAreMeasuredToLineBreak(int maxLineLength, string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default with { MaxLineLength = maxLineLength, BreakListItems = LayoutMode.Never }));
    }

    [Theory]
    [InlineData(8, 26, LayoutMode.Always, "SELECT a, ffff(bbbb, cccccc)\nFROM t", "SELECT\n\ta,\n\tffff(bbbb, cccccc)\nFROM t")]
    [InlineData(8, 25, LayoutMode.Always, "SELECT a, ffff(bbbb, cccccc)\nFROM t", "SELECT\n\ta,\n\tffff(\n\t\tbbbb,\n\t\tcccccc\n\t)\nFROM t")]
    [InlineData(4, 22, LayoutMode.Always, "SELECT a, ffff(bbbb, cccccc)\nFROM t", "SELECT\n\ta,\n\tffff(bbbb, cccccc)\nFROM t")]
    [InlineData(4, 21, LayoutMode.Always, "SELECT a, ffff(bbbb, cccccc)\nFROM t", "SELECT\n\ta,\n\tffff(\n\t\tbbbb,\n\t\tcccccc\n\t)\nFROM t")]
    [InlineData(8, 23, LayoutMode.Never, "SELECT a, '\t', bbbb\nFROM t", "SELECT a, '\t', bbbb\nFROM t")]
    [InlineData(8, 22, LayoutMode.Never, "SELECT a, '\t', bbbb\nFROM t", "SELECT\n\ta,\n\t'\t',\n\tbbbb\nFROM t")]
    [InlineData(4, 19, LayoutMode.Never, "SELECT a, '\t', bbbb\nFROM t", "SELECT a, '\t', bbbb\nFROM t")]
    [InlineData(4, 18, LayoutMode.Never, "SELECT a, '\t', bbbb\nFROM t", "SELECT\n\ta,\n\t'\t',\n\tbbbb\nFROM t")]
    public void TabsAreMeasuredByWidth(int tabWidth, int maxLineLength, LayoutMode mode, string source, string expected)
    {
        var options = FormatterOptions.Default with { IndentStyle = IndentStyle.Tab, TabWidth = tabWidth, MaxLineLength = maxLineLength, BreakListItems = mode };

        Assert.Equal(expected, FormattingSource.Format(source, options));
    }

    [Theory]
    [InlineData(null, "SELECT aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa, bbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbb FROM t WHERE c = 1 AND d = 2", "SELECT aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa, bbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbb FROM t WHERE c = 1 AND d = 2")]
    [InlineData(Int32.MaxValue, "SELECT aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa, bbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbb FROM t WHERE c = 1 AND d = 2", "SELECT aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa, bbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbb FROM t WHERE c = 1 AND d = 2")]
    [InlineData(1, "SELECT aaaa\nFROM t\nWHERE bbbb = cccc + SUM(d) + (e * f)\nORDER BY g DESC", "SELECT aaaa\nFROM t\nWHERE bbbb = cccc + SUM(d) + (e * f)\nORDER BY g DESC")]
    [InlineData(20, "SELECT a\nFROM t\nORDER BY aaaa\nLIMIT 10 OFFSET 20 ROWS", "SELECT a\nFROM t\nORDER BY aaaa\nLIMIT 10 OFFSET 20 ROWS")]
    [InlineData(20, "SELECT aaaaaaaaaaaaaaaa AS bbbbbbbbbbbb\nFROM cccccccc.dddddddddddddd", "SELECT aaaaaaaaaaaaaaaa AS bbbbbbbbbbbb\nFROM cccccccc.dddddddddddddd")]
    public void LinesAreNotSplit(int? maxLineLength, string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default with { MaxLineLength = maxLineLength }));
    }

    [Theory]
    [InlineData(76, LayoutMode.Always, false, "SELECT a FROM t WHERE b = /*@ b */1 /*% if (c != null) { */AND c = 1/*% } */", "SELECT a FROM t WHERE b = /*@ b */1 /*% if (c != null) { */AND c = 1/*% } */")]
    [InlineData(75, LayoutMode.Always, false, "SELECT a FROM t WHERE b = /*@ b */1 /*% if (c != null) { */AND c = 1/*% } */", "SELECT a\nFROM t\nWHERE\n    b = /*@ b */1\n/*% if (c != null) { */\n    AND c = 1\n/*% } */")]
    [InlineData(75, LayoutMode.Always, true, "SELECT a FROM t WHERE b = /*@ b */1 /*% if (c != null) { */AND c = 1/*% } */", "SELECT a\nFROM t\nWHERE\n    b = /*@ b */1\n    /*% if (c != null) { */\n    AND c = 1\n    /*% } */")]
    [InlineData(75, LayoutMode.Preserve, false, "SELECT a FROM t WHERE b = /*@ b */1 /*% if (c != null) { */AND c = 1/*% } */", "SELECT a\nFROM t\nWHERE\n    b = /*@ b */1\n    /*% if (c != null) { */AND c = 1/*% } */")]
    [InlineData(75, LayoutMode.Preserve, true, "SELECT a FROM t WHERE b = /*@ b */1 /*% if (c != null) { */AND c = 1/*% } */", "SELECT a\nFROM t\nWHERE\n    b = /*@ b */1\n    /*% if (c != null) { */AND c = 1/*% } */")]
    [InlineData(27, LayoutMode.Always, false, "/*% if (c != null) { */SELECT a FROM t WHERE b = 1/*% } */", "/*% if (c != null) { */\nSELECT a FROM t WHERE b = 1\n/*% } */")]
    [InlineData(26, LayoutMode.Always, false, "/*% if (c != null) { */SELECT a FROM t WHERE b = 1/*% } */", "/*% if (c != null) { */\nSELECT a\nFROM t\nWHERE b = 1\n/*% } */")]
    [InlineData(35, LayoutMode.Always, false, "SELECT a FROM t WHERE b = /*@ b */1", "SELECT a FROM t WHERE b = /*@ b */1")]
    [InlineData(34, LayoutMode.Always, false, "SELECT a FROM t WHERE b = /*@ b */1", "SELECT a\nFROM t\nWHERE b = /*@ b */1")]
    [InlineData(40, LayoutMode.Always, false, "SELECT a, bbbb /*% if (c != null) { */, c /*% } */ FROM t WHERE b = 1", "SELECT\n    a,\n    bbbb\n/*% if (c != null) { */\n    , c\n/*% } */\nFROM t\nWHERE b = 1")]
    [InlineData(24, LayoutMode.Always, false, "SELECT a /*% } */\n/* b */ /*% if (x) { */ SELECT c FROM t", "SELECT a /*% } */\n/* b */\n/*% if (x) { */\nSELECT c FROM t")]
    [InlineData(46, LayoutMode.Always, false, "SELECT a /*% } */\n/* b */ /*% if (x) { */ SELECT c FROM t", "SELECT a /*% } */\n/* b */ /*% if (x) { */ SELECT c FROM t")]
    [InlineData(30, LayoutMode.Always, false, "SELECT a\nFROM t\nWHERE a = 1\n/*% if (c != null) { */\nAND bbbbbbbbbbb IN (1, 2, 3) AND c = 1\n/*% } */", "SELECT a\nFROM t\nWHERE\n    a = 1\n/*% if (c != null) { */\n    AND bbbbbbbbbbb IN (\n        1,\n        2,\n        3\n    )\n    AND c = 1\n/*% } */")]
    public void DirectivesAreMeasured(int maxLineLength, LayoutMode mode, bool indentDirectives, string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default with { MaxLineLength = maxLineLength, BreakDirectives = mode, IndentDirectives = indentDirectives }));
    }

    [Theory]
    [InlineData(45, "SELECT aaaa FROM t WHERE bbbb = 1 AND cccc = 2", "SELECT aaaa\nFROM t\nWHERE bbbb = 1 AND cccc = 2")]
    [InlineData(24, "SELECT aaaa FROM t WHERE bbbb = 1 AND cccc = 2", "SELECT aaaa\nFROM t\nWHERE\n    bbbb = 1\n    AND cccc = 2")]
    [InlineData(24, "SELECT a, b\nFROM t\nWHERE bbbb = 1 AND cccc = 2", "SELECT a, b\nFROM t\nWHERE\n    bbbb = 1\n    AND cccc = 2")]
    [InlineData(40, "SELECT fff(aaaaaaaaaa, bbbbbbbbbb, ggg(ccccc, dddddddddddddddd))\nFROM t", "SELECT fff(\n    aaaaaaaaaa,\n    bbbbbbbbbb,\n    ggg(ccccc, dddddddddddddddd)\n)\nFROM t")]
    [InlineData(40, "SELECT a\nFROM t\nWHERE (bbbbbbbbbb = 1 OR cccccccccc = 2) AND (dddd = 1 OR eeee = 2)", "SELECT a\nFROM t\nWHERE\n    (bbbbbbbbbb = 1 OR cccccccccc = 2)\n    AND (dddd = 1 OR eeee = 2)")]
    [InlineData(40, "SELECT a, b\nFROM t\nJOIN u ON aaaaaaaaaaaa = 1 AND bbbbbbbbbbbb = 2\nWHERE a = 1 AND b = 2", "SELECT a, b\nFROM t\nJOIN u ON aaaaaaaaaaaa = 1\n    AND bbbbbbbbbbbb = 2\nWHERE a = 1 AND b = 2")]
    [InlineData(30, "SELECT a\nFROM t\nJOIN uuuuuuuuuuuuuu ON aaaaaaaaaaaa = 1", "SELECT a\nFROM t\nJOIN uuuuuuuuuuuuuu\n    ON aaaaaaaaaaaa = 1")]
    [InlineData(30, "SELECT CASE WHEN aaaa = 1 THEN 2 ELSE 3 END, CASE WHEN b = 1 THEN 2 END\nFROM t", "SELECT\n    CASE\n        WHEN aaaa = 1 THEN 2\n        ELSE 3\n    END,\n    CASE WHEN b = 1 THEN 2 END\nFROM t")]
    [InlineData(30, "SELECT a\nFROM t\nWHERE b IN (SELECT c FROM u WHERE d = 1) AND e IN (SELECT 1)", "SELECT a\nFROM t\nWHERE\n    b IN (\n        SELECT c\n        FROM u\n        WHERE d = 1\n    )\n    AND e IN (SELECT 1)")]
    public void PreservedPlacesAreSplit(int maxLineLength, string source, string expected)
    {
        var options = FormatterOptions.Default with
        {
            MaxLineLength = maxLineLength,
            BreakStatements = LayoutMode.Preserve,
            BreakListItems = LayoutMode.Preserve,
            BreakConditions = LayoutMode.Preserve,
            BreakJoinConditions = LayoutMode.Preserve,
            BreakParentheses = LayoutMode.Preserve,
            BreakCase = LayoutMode.Preserve,
            BreakSubqueries = LayoutMode.Preserve
        };

        Assert.Equal(expected, FormattingSource.Format(source, options));
    }

    [Theory]
    [InlineData(27, LayoutMode.Preserve, "SELECT a FROM (SELECT b), c", "SELECT a FROM (SELECT b), c")]
    [InlineData(26, LayoutMode.Preserve, "SELECT a FROM (SELECT b), c", "SELECT a\nFROM\n    (\n        SELECT b\n    ),\n    c")]
    [InlineData(26, LayoutMode.Never, "SELECT a FROM (SELECT b), c", "SELECT a\nFROM\n    (\n        SELECT b\n    ),\n    c")]
    [InlineData(26, LayoutMode.Always, "SELECT a FROM (SELECT b), c", "SELECT a\nFROM\n    (\n        SELECT b\n    ),\n    c")]
    [InlineData(26, LayoutMode.Preserve, "SELECT a FROM c, (SELECT b)", "SELECT a\nFROM\n    c,\n    (\n        SELECT b\n    )")]
    public void DerivedTablesStayBelow(int maxLineLength, LayoutMode mode, string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default with { MaxLineLength = maxLineLength, BreakBeforeSubqueries = mode }));
    }

    [Theory]
    [InlineData(18, LayoutMode.Preserve, "SELECT a\nFROM (SELECT b), c", "SELECT a\nFROM (SELECT b), c")]
    [InlineData(17, LayoutMode.Preserve, "SELECT a\nFROM (SELECT b), c", "SELECT a\nFROM\n    (SELECT b), c")]
    [InlineData(17, LayoutMode.Never, "SELECT a\nFROM (SELECT b), c", "SELECT a\nFROM\n    (SELECT b),\n    c")]
    [InlineData(17, LayoutMode.Always, "SELECT a\nFROM (SELECT b), c", "SELECT a\nFROM\n    (SELECT b),\n    c")]
    [InlineData(17, LayoutMode.Preserve, "SELECT a\nFROM c, (SELECT b)", "SELECT a\nFROM\n    c,\n    (SELECT b)")]
    public void DerivedTablesAreMoved(int maxLineLength, LayoutMode mode, string source, string expected)
    {
        var options = FormatterOptions.Default with
        {
            MaxLineLength = maxLineLength,
            BreakListItems = LayoutMode.Never,
            BreakSubqueries = LayoutMode.Preserve,
            BreakBeforeSubqueries = mode
        };

        Assert.Equal(expected, FormattingSource.Format(source, options));
    }

    [Theory]
    [InlineData(31, "SELECT a\nFROM t\nLEFT JOIN f(aaaa, bbbb) uuuu ON a = 1 AND b = 2", "SELECT a\nFROM t\nLEFT JOIN f(aaaa, bbbb) uuuu ON\n    a = 1\n    AND b = 2")]
    [InlineData(30, "SELECT a\nFROM t\nLEFT JOIN f(aaaa, bbbb) uuuu ON a = 1 AND b = 2", "SELECT a\nFROM t\nLEFT JOIN f(\n    aaaa,\n    bbbb\n) uuuu ON\n    a = 1\n    AND b = 2")]
    [InlineData(33, "SELECT a\nFROM t\nLEFT JOIN f(aaaa, bbbb) uuuu ON (a = 1 AND b = 2)", "SELECT a\nFROM t\nLEFT JOIN f(aaaa, bbbb) uuuu ON (\n    a = 1\n    AND b = 2\n)")]
    [InlineData(32, "SELECT a\nFROM t\nLEFT JOIN f(aaaa, bbbb) uuuu ON (a = 1 AND b = 2)", "SELECT a\nFROM t\nLEFT JOIN f(\n    aaaa,\n    bbbb\n) uuuu ON (\n    a = 1\n    AND b = 2\n)")]
    [InlineData(31, "MERGE INTO t\nUSING f(aaaaaa, bbbbbb) uuuu ON a = 1 AND b = 2\nWHEN MATCHED THEN DELETE", "MERGE INTO t\nUSING f(aaaaaa, bbbbbb) uuuu ON\n    a = 1\n    AND b = 2\nWHEN MATCHED THEN\n    DELETE")]
    [InlineData(30, "MERGE INTO t\nUSING f(aaaaaa, bbbbbb) uuuu ON a = 1 AND b = 2\nWHEN MATCHED THEN DELETE", "MERGE INTO t\nUSING f(\n    aaaaaa,\n    bbbbbb\n) uuuu ON\n    a = 1\n    AND b = 2\nWHEN MATCHED THEN\n    DELETE")]
    public void TrailingOnIsMeasured(int maxLineLength, string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default with { MaxLineLength = maxLineLength, JoinOnPosition = TokenPosition.Trailing }));
    }

    [Theory]
    [InlineData(31, "SELECT a\nFROM t\nLEFT JOIN f(aaaa, bbbb) uuuu ON a = 1 AND b = 2", "SELECT a\nFROM t\nLEFT JOIN f(aaaa, bbbb) uuuu ON\n    a = 1\n    AND b = 2")]
    [InlineData(30, "SELECT a\nFROM t\nLEFT JOIN f(aaaa, bbbb) uuuu ON a = 1 AND b = 2", "SELECT a\nFROM t\nLEFT JOIN f(\n    aaaa,\n    bbbb\n) uuuu ON a = 1 AND b = 2")]
    [InlineData(33, "SELECT a\nFROM t\nLEFT JOIN f(aaaa, bbbb) uuuu ON (a = 1 AND b = 2)", "SELECT a\nFROM t\nLEFT JOIN f(aaaa, bbbb) uuuu ON (\n    a = 1\n    AND b = 2\n)")]
    [InlineData(32, "SELECT a\nFROM t\nLEFT JOIN f(aaaa, bbbb) uuuu ON (a = 1 AND b = 2)", "SELECT a\nFROM t\nLEFT JOIN f(\n    aaaa,\n    bbbb\n) uuuu ON (a = 1 AND b = 2)")]
    public void TrailingOnIsSplitWithTable(int maxLineLength, string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default with { MaxLineLength = maxLineLength, JoinOnPosition = TokenPosition.Trailing, BreakConditions = LayoutMode.Preserve }));
    }

    [Theory]
    [InlineData(13, TokenPosition.Leading, "SELECT , aa, bb\nFROM t", "SELECT, aa\n    , bb\nFROM t")]
    [InlineData(13, TokenPosition.Trailing, "SELECT , aa, bb\nFROM t", "SELECT,\n    aa,\n    bb\nFROM t")]
    [InlineData(13, TokenPosition.Leading, "SELECT , aaaaaaaa\nFROM t", "SELECT, aaaaaaaa\nFROM t")]
    [InlineData(18, TokenPosition.Leading, "DELETE FROM t\nWHERE AND a = 1 OR b = 2", "DELETE FROM t\nWHERE AND a = 1\n    OR b = 2")]
    [InlineData(18, TokenPosition.Trailing, "DELETE FROM t\nWHERE AND a = 1 OR b = 2", "DELETE FROM t\nWHERE AND\n    a = 1 OR\n    b = 2")]
    [InlineData(13, TokenPosition.Leading, "DELETE FROM t\nWHERE AND a = 1", "DELETE FROM t\nWHERE AND a = 1")]
    [InlineData(18, TokenPosition.Leading, "DELETE FROM t\nWHERE /* c */ AND a = 1 OR b = 2", "DELETE FROM t\nWHERE /* c */ AND a = 1\n    OR b = 2")]
    public void FirstSeparatorsStayAtBodyStart(int maxLineLength, TokenPosition position, string source, string expected)
    {
        var options = FormatterOptions.Default with
        {
            MaxLineLength = maxLineLength,
            BreakClauseBodies = LayoutMode.Never,
            BreakListItems = LayoutMode.Never,
            BreakConditions = LayoutMode.Never,
            CommaPosition = position,
            LogicalOperatorPosition = position
        };

        Assert.Equal(expected, FormattingSource.Format(source, options));
    }

    [Theory]
    [InlineData(30, LayoutMode.Preserve, LayoutMode.Never, LayoutMode.Preserve, LayoutMode.Always, "SELECT DISTINCT ON (a, b) ffffffff(c) d, e\nFROM t", "SELECT DISTINCT ON (\n    a, b\n) ffffffff(c) d, e\nFROM t")]
    [InlineData(30, LayoutMode.Preserve, LayoutMode.Never, LayoutMode.Preserve, LayoutMode.Never, "SELECT DISTINCT ON (a, b) ffffffff(c) d, e\nFROM t\nORDER BY CASE WHEN aaaaaaaa = 1 THEN bbbbbbbbb END, c", "SELECT DISTINCT ON (\n    a, b\n) ffffffff(c) d, e\nFROM t\nORDER BY CASE\n    WHEN aaaaaaaa = 1 THEN bbbbbbbbb\nEND,\n    c")]
    [InlineData(30, LayoutMode.Multiline, LayoutMode.Always, LayoutMode.Never, LayoutMode.Preserve, "SELECT DISTINCT ON (a, b) CASE WHEN c = 1 THEN dddd END\nFROM t", "SELECT DISTINCT ON (a, b)\n    CASE\n        WHEN c = 1 THEN dddd\n    END\nFROM t")]
    public void LayoutIsDecidedAgain(int maxLineLength, LayoutMode bodies, LayoutMode items, LayoutMode parentheses, LayoutMode cases, string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default with { MaxLineLength = maxLineLength, BreakClauseBodies = bodies, BreakListItems = items, BreakParentheses = parentheses, BreakCase = cases }));
    }

    [Theory]
    [InlineData(14, "SELECT a\nFROM t\nJOIN (SELECT b FROM c) d USING (\nee, ff)", "SELECT a\nFROM t\nJOIN\n    (\n        SELECT b\n        FROM c\n        ) d\n    USING (\n        ee, ff\n    )")]
    [InlineData(13, "SELECT a\nFROM t\nJOIN (SELECT b FROM c) d USING (\nee, ff)", "SELECT a\nFROM t\nJOIN\n    (\n        SELECT b\n        FROM c\n        ) d\n    USING (\n        ee,\n        ff\n    )")]
    public void LinesAreMeasuredAtFinalLevel(int maxLineLength, string source, string expected)
    {
        var options = FormatterOptions.Default with
        {
            MaxLineLength = maxLineLength,
            BreakListItems = LayoutMode.Preserve,
            BreakParentheses = LayoutMode.Preserve,
            BreakBeforeSubqueries = LayoutMode.Always,
            DerivedTableClosePosition = ClosePosition.Inner
        };

        Assert.Equal(expected, FormattingSource.Format(source, options));
    }

    [Theory]
    [InlineData(22, "SELECT aaaa FROM tttt#\n;", "SELECT aaaa FROM tttt#\n;")]
    [InlineData(29, "SELECT a\nFROM t\nWHERE bbbb = 1 AND cccc = dd#\n;", "SELECT a\nFROM t\nWHERE bbbb = 1 AND cccc = dd#\n;")]
    [InlineData(30, "SELECT aaaa#, bbbb, cccc, dddd\nFROM t", "SELECT aaaa#, bbbb, cccc, dddd\nFROM t")]
    [InlineData(24, "SELECT aaaa#, bbbb, cccc, dddd\nFROM t", "SELECT\n    aaaa#,\n    bbbb,\n    cccc,\n    dddd\nFROM t")]
    [InlineData(17, "SELECT c# + cc, dd\nFROM t", "SELECT\n    c# + cc,\n    dd\nFROM t")]
    [InlineData(24, "SELECT a\nFROM t\nWHERE bbbb = c# AND cccc = 2", "SELECT a\nFROM t\nWHERE\n    bbbb = c#\n    AND cccc = 2")]
    [InlineData(30, "SELECT a\nFROM t\nWHERE bbbb = c# OR dddd = 2 AND e = 3", "SELECT a\nFROM t\nWHERE\n    bbbb = c#\n    OR dddd = 2 AND e = 3")]
    [InlineData(24, "SELECT a\nFROM t\nWHERE bbbb = f(aaaa#, cccccccccc)", "SELECT a\nFROM t\nWHERE bbbb = f(\n    aaaa#, cccccccccc\n)")]
    [InlineData(24, "SELECT aaaa# FROM t WHERE b = 1", "SELECT aaaa#\nFROM t\nWHERE b = 1")]
    public void NumberSignsAreSplit(int maxLineLength, string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default with { MaxLineLength = maxLineLength, BreakListItems = LayoutMode.Never, BreakConditions = LayoutMode.Never }));
    }
}
