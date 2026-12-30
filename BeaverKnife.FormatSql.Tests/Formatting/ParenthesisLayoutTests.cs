namespace BeaverKnife.FormatSql.Core.Formatting;

using BeaverKnife.FormatSql.Core.Options;

public sealed class ParenthesisLayoutTests
{
    [Theory]
    [InlineData(ContentPosition.NextLine, EndPosition.NextLine, false, "SELECT a\nFROM t\nWHERE b = 1\nAND (c = 1\nOR d = 2)", "SELECT a\nFROM t\nWHERE\n    b = 1\n    AND (\n        c = 1\n        OR d = 2\n    )")]
    [InlineData(ContentPosition.NextLine, EndPosition.SameLine, false, "SELECT a\nFROM t\nWHERE b = 1\nAND (c = 1\nOR d = 2)", "SELECT a\nFROM t\nWHERE\n    b = 1\n    AND (\n        c = 1\n        OR d = 2)")]
    [InlineData(ContentPosition.SameLine, EndPosition.NextLine, false, "SELECT a\nFROM t\nWHERE b = 1\nAND (c = 1\nOR d = 2)", "SELECT a\nFROM t\nWHERE\n    b = 1\n    AND (c = 1\n        OR d = 2\n    )")]
    [InlineData(ContentPosition.SameLine, EndPosition.NextLine, true, "SELECT a\nFROM t\nWHERE b = 1\nAND (c = 1\nOR d = 2)", "SELECT a\nFROM t\nWHERE\n    b = 1\n    AND (c = 1\n         OR d = 2\n    )")]
    [InlineData(ContentPosition.SameLine, EndPosition.SameLine, false, "SELECT a\nFROM t\nWHERE b = 1\nAND (c = 1\nOR d = 2)", "SELECT a\nFROM t\nWHERE\n    b = 1\n    AND (c = 1\n        OR d = 2)")]
    [InlineData(ContentPosition.SameLine, EndPosition.SameLine, true, "SELECT a\nFROM t\nWHERE b = 1\nAND (c = 1\nOR d = 2)", "SELECT a\nFROM t\nWHERE\n    b = 1\n    AND (c = 1\n         OR d = 2)")]
    [InlineData(ContentPosition.NextLine, EndPosition.NextLine, false, "SELECT a\nFROM t\nWHERE ((b = 1\nAND c = 2)\nOR d = 3)\nAND e = 4", "SELECT a\nFROM t\nWHERE\n    (\n        (\n            b = 1\n            AND c = 2\n        )\n        OR d = 3\n    )\n    AND e = 4")]
    [InlineData(ContentPosition.NextLine, EndPosition.SameLine, false, "SELECT a\nFROM t\nWHERE ((b = 1\nAND c = 2)\nOR d = 3)\nAND e = 4", "SELECT a\nFROM t\nWHERE\n    (\n        (\n            b = 1\n            AND c = 2)\n        OR d = 3)\n    AND e = 4")]
    [InlineData(ContentPosition.SameLine, EndPosition.NextLine, false, "SELECT a\nFROM t\nWHERE ((b = 1\nAND c = 2)\nOR d = 3)\nAND e = 4", "SELECT a\nFROM t\nWHERE\n    ((b = 1\n            AND c = 2\n        )\n        OR d = 3\n    )\n    AND e = 4")]
    [InlineData(ContentPosition.SameLine, EndPosition.NextLine, true, "SELECT a\nFROM t\nWHERE ((b = 1\nAND c = 2)\nOR d = 3)\nAND e = 4", "SELECT a\nFROM t\nWHERE\n    ((b = 1\n      AND c = 2\n     )\n     OR d = 3\n    )\n    AND e = 4")]
    [InlineData(ContentPosition.SameLine, EndPosition.SameLine, false, "SELECT a\nFROM t\nWHERE ((b = 1\nAND c = 2)\nOR d = 3)\nAND e = 4", "SELECT a\nFROM t\nWHERE\n    ((b = 1\n            AND c = 2)\n        OR d = 3)\n    AND e = 4")]
    [InlineData(ContentPosition.SameLine, EndPosition.SameLine, true, "SELECT a\nFROM t\nWHERE ((b = 1\nAND c = 2)\nOR d = 3)\nAND e = 4", "SELECT a\nFROM t\nWHERE\n    ((b = 1\n      AND c = 2)\n     OR d = 3)\n    AND e = 4")]
    public void PositionsAreCombined(ContentPosition content, EndPosition close, bool align, string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default with { BreakParentheses = BreakMode.IfWritten, ConditionParenthesisContentPosition = content, ConditionParenthesisClosePosition = close, AlignConditionParenthesisContent = align }));
    }

    [Theory]
    [InlineData("SELECT a\nFROM t\nWHERE (b = 1\nOR c = 2)", "SELECT a\nFROM t\nWHERE (b = 1\n       OR c = 2)")]
    [InlineData("SELECT a\nFROM t\nWHERE NOT (b = 1\nOR c = 2)", "SELECT a\nFROM t\nWHERE NOT (b = 1\n           OR c = 2)")]
    [InlineData("SELECT a\nFROM t\nWHERE (\nb = 1\n)", "SELECT a\nFROM t\nWHERE (b = 1)")]
    [InlineData("SELECT a\nFROM t\nWHERE (\nb = 1 OR c = 2\n)", "SELECT a\nFROM t\nWHERE (b = 1\n       OR c = 2)")]
    [InlineData("SELECT a\nFROM t\nWHERE ((b = 1\nOR c = 2))", "SELECT a\nFROM t\nWHERE ((b = 1\n        OR c = 2))")]
    [InlineData("SELECT a\nFROM t\nWHERE (b IN (1,\n2))", "SELECT a\nFROM t\nWHERE (b IN (\n    1,\n    2\n))")]
    [InlineData("SELECT a\nFROM t\nWHERE (b BETWEEN 1\nAND 2)", "SELECT a\nFROM t\nWHERE (b BETWEEN 1 AND 2)")]
    [InlineData("SELECT a\nFROM t\nWHERE b = (CASE\nWHEN c = 1 THEN 2\nEND)", "SELECT a\nFROM t\nWHERE b = (CASE\n    WHEN c = 1 THEN 2\nEND)")]
    [InlineData("SELECT a\nFROM t\nWHERE (b = 1\nAND EXISTS (SELECT 1 FROM u))", "SELECT a\nFROM t\nWHERE (b = 1\n       AND EXISTS (SELECT 1 FROM u))")]
    [InlineData("SELECT a\nFROM t\nWHERE b = 1\nAND /* c */ (d = 1\nOR e = 2)", "SELECT a\nFROM t\nWHERE\n    b = 1\n    AND /* c */ (d = 1\n                 OR e = 2)")]
    [InlineData("SELECT a\nFROM t\nJOIN u ON (b = 1\nAND c = 2)", "SELECT a\nFROM t\nJOIN u\n    ON (b = 1\n        AND c = 2)")]
    [InlineData("SELECT CASE WHEN (a = 1\nOR b = 2) THEN 1 END\nFROM t", "SELECT\n    CASE\n        WHEN (a = 1\n              OR b = 2) THEN 1\n    END\nFROM t")]
    [InlineData("SELECT a\nFROM t\nHAVING (b = 1\nOR c = 2)", "SELECT a\nFROM t\nHAVING (b = 1\n        OR c = 2)")]
    public void ConditionsAreKeptBehindParentheses(string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default with { BreakParentheses = BreakMode.IfWritten, ConditionParenthesisContentPosition = ContentPosition.SameLine, ConditionParenthesisClosePosition = EndPosition.SameLine, AlignConditionParenthesisContent = true, BreakSubqueries = BreakMode.IfLong }));
    }

    [Theory]
    [InlineData("SELECT a\nFROM t\nWHERE (b,\nc) = (1, 2)", "SELECT a\nFROM t\nWHERE (\n    b,\n    c\n) = (1, 2)")]
    [InlineData("SELECT a\nFROM t\nWHERE (b\n+ c) * d > 0", "SELECT a\nFROM t\nWHERE (\n    b\n        + c\n) * d > 0")]
    [InlineData("SELECT a\nFROM t\nWHERE f(b,\nc) = 1", "SELECT a\nFROM t\nWHERE f(\n    b,\n    c\n) = 1")]
    [InlineData("SELECT a\nFROM t\nWHERE b IN (1,\n2)", "SELECT a\nFROM t\nWHERE b IN (\n    1,\n    2\n)")]
    [InlineData("SELECT a\nFROM t\nWHERE b = (c\n+ d)", "SELECT a\nFROM t\nWHERE b = (\n    c\n        + d\n)")]
    [InlineData("SELECT a\nFROM t\nWHERE f(b = 1\nOR c = 2)", "SELECT a\nFROM t\nWHERE f(\n    b = 1\n    OR c = 2\n)")]
    [InlineData("SELECT SUM(a) OVER (PARTITION BY b\nORDER BY c)\nFROM t", "SELECT SUM(a) OVER (\n    PARTITION BY b\n    ORDER BY c\n)\nFROM t")]
    [InlineData("VALUES (1,\n2)", "VALUES (\n    1,\n    2\n)")]
    [InlineData("CREATE TABLE t (a int, b int)", "CREATE TABLE t (a int, b int)")]
    public void OtherParenthesesAreFixed(string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default with { BreakParentheses = BreakMode.IfWritten, ConditionParenthesisContentPosition = ContentPosition.SameLine, ConditionParenthesisClosePosition = EndPosition.SameLine, AlignConditionParenthesisContent = true }));
    }

    [Theory]
    [InlineData(30, true, "SELECT a\nFROM t\nWHERE (bbbb = 1 OR cccc = 2 OR dddd = 3)", "SELECT a\nFROM t\nWHERE (bbbb = 1\n       OR cccc = 2\n       OR dddd = 3)")]
    [InlineData(24, true, "SELECT a\nFROM t\nWHERE a = 1 AND (bb = 1 AND (cc = 2 OR dd = 3))", "SELECT a\nFROM t\nWHERE\n    a = 1\n    AND (bb = 1\n         AND (cc = 2\n              OR dd = 3))")]
    [InlineData(24, true, "SELECT a\nFROM t\nWHERE (bbbb IN (11111, 22222, 33333))", "SELECT a\nFROM t\nWHERE (bbbb IN (\n    11111,\n    22222,\n    33333\n))")]
    [InlineData(30, false, "SELECT a\nFROM t\nWHERE (bbbb = 1 OR cccc = 2 OR dddd = 3)", "SELECT a\nFROM t\nWHERE (bbbb = 1\n    OR cccc = 2\n    OR dddd = 3)")]
    [InlineData(24, false, "SELECT a\nFROM t\nWHERE a = 1 AND (bb = 1 AND (cc = 2 OR dd = 3))", "SELECT a\nFROM t\nWHERE\n    a = 1\n    AND (bb = 1\n        AND (cc = 2\n            OR dd = 3))")]
    [InlineData(24, false, "SELECT a\nFROM t\nWHERE (bbbb IN (11111, 22222, 33333))", "SELECT a\nFROM t\nWHERE (bbbb IN (\n    11111,\n    22222,\n    33333\n))")]
    public void LongConditionsAreSplit(int maxLineLength, bool align, string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default with { MaxLineLength = maxLineLength, ConditionParenthesisContentPosition = ContentPosition.SameLine, ConditionParenthesisClosePosition = EndPosition.SameLine, AlignConditionParenthesisContent = align }));
    }

    [Theory]
    [InlineData("SELECT a\nFROM t\nWHERE b = 1\nAND (c = 1\nOR d = 2)", "SELECT a\nFROM t\nWHERE\n    b = 1 AND\n    (c = 1 OR\n     d = 2)")]
    [InlineData("SELECT a\nFROM t\nWHERE ((b = 1\nAND c = 2)\nOR d = 3)\nAND e = 4", "SELECT a\nFROM t\nWHERE\n    ((b = 1 AND\n      c = 2) OR\n     d = 3) AND\n    e = 4")]
    public void TrailingOperatorsAreAligned(string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default with { BreakParentheses = BreakMode.IfWritten, ConditionParenthesisContentPosition = ContentPosition.SameLine, ConditionParenthesisClosePosition = EndPosition.SameLine, AlignConditionParenthesisContent = true, LogicalOperatorPosition = TokenPosition.Trailing }));
    }

    [Theory]
    [InlineData(2, "SELECT a\nFROM t\nWHERE b = 1\nAND (c = 1\nOR d = 2)", "SELECT a\nFROM t\nWHERE\n\tb = 1\n\tAND (c = 1\n\t\t\t OR d = 2)")]
    [InlineData(4, "SELECT a\nFROM t\nWHERE b = 1\nAND (c = 1\nOR d = 2)", "SELECT a\nFROM t\nWHERE\n\tb = 1\n\tAND (c = 1\n\t\t OR d = 2)")]
    [InlineData(8, "SELECT a\nFROM t\nWHERE b = 1\nAND (c = 1\nOR d = 2)", "SELECT a\nFROM t\nWHERE\n\tb = 1\n\tAND (c = 1\n\t     OR d = 2)")]
    public void TabsAreFollowedBySpaces(int tabWidth, string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default with { BreakParentheses = BreakMode.IfWritten, ConditionParenthesisContentPosition = ContentPosition.SameLine, ConditionParenthesisClosePosition = EndPosition.SameLine, AlignConditionParenthesisContent = true, IndentStyle = IndentStyle.Tab, TabWidth = tabWidth }));
    }

    [Theory]
    [InlineData("SELECT a\nFROM t\nWHERE (/* b */ c = 1\nOR d = 2)", "SELECT a\nFROM t\nWHERE (/* b */ c = 1\n       OR d = 2)")]
    [InlineData("SELECT a\nFROM t\nWHERE ( -- b\nc = 1\nOR d = 2)", "SELECT a\nFROM t\nWHERE ( -- b\n    c = 1\n    OR d = 2)")]
    [InlineData("SELECT a\nFROM t\nWHERE (b = 1 -- c\nOR d = 2)", "SELECT a\nFROM t\nWHERE (b = 1 -- c\n       OR d = 2)")]
    [InlineData("SELECT a\nFROM t\nWHERE (b = 1\n-- c\nOR d = 2)", "SELECT a\nFROM t\nWHERE (b = 1\n       -- c\n       OR d = 2)")]
    [InlineData("SELECT a\nFROM t\nWHERE (b = 1\nOR c = 2 -- d\n)", "SELECT a\nFROM t\nWHERE (b = 1\n       OR c = 2 -- d\n)")]
    [InlineData("SELECT a\nFROM t\nWHERE b = 'x\ny' AND (c = 1\nOR d = 2)", "SELECT a\nFROM t\nWHERE\n    b = 'x\ny'\n    AND (c = 1\n         OR d = 2)")]
    [InlineData("SELECT a\nFROM t\nWHERE NOT /* b\nc */ (d = 1\nOR e = 2)", "SELECT a\nFROM t\nWHERE NOT /* b\nc */ (d = 1\n    OR e = 2)")]
    public void CommentsAreMeasured(string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default with { BreakParentheses = BreakMode.IfWritten, ConditionParenthesisContentPosition = ContentPosition.SameLine, ConditionParenthesisClosePosition = EndPosition.SameLine, AlignConditionParenthesisContent = true }));
    }

    [Theory]
    [InlineData("SELECT a\nFROM t\nWHERE (\n/*% if (x) { */\nb = 1\n/*% } */\nOR c = 2)", "SELECT a\nFROM t\nWHERE (\n/*% if (x) { */\n    b = 1\n/*% } */\n    OR c = 2\n)")]
    [InlineData("SELECT a\nFROM t\nWHERE (b = 1\n/*% if (x) { */\nOR c = 2\n/*% } */\n)", "SELECT a\nFROM t\nWHERE (\n    b = 1\n/*% if (x) { */\n    OR c = 2\n/*% } */\n)")]
    [InlineData("SELECT a\nFROM t\nWHERE (b = 1\n/*% if (x) { */\nOR c = 2\n/*% } */\nOR d = 3)", "SELECT a\nFROM t\nWHERE (b = 1\n/*% if (x) { */\n       OR c = 2\n/*% } */\n       OR d = 3)")]
    public void DirectivesMoveContent(string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default with { BreakParentheses = BreakMode.IfWritten, ConditionParenthesisContentPosition = ContentPosition.SameLine, ConditionParenthesisClosePosition = EndPosition.SameLine, AlignConditionParenthesisContent = true }));
    }

    [Theory]
    [InlineData(34, "SELECT a\nFROM t\nWHERE NOT /* cccccccccccccccc */ (b = 1\nOR c = 2)", "SELECT a\nFROM t\nWHERE NOT /* cccccccccccccccc */ (b = 1\n                                  OR c = 2)")]
    [InlineData(33, "SELECT a\nFROM t\nWHERE NOT /* cccccccccccccccc */ (b = 1\nOR c = 2)", "SELECT a\nFROM t\nWHERE NOT /* cccccccccccccccc */ (b = 1\n    OR c = 2)")]
    public void ContentBeyondLimitIsNotAligned(int maxLineLength, string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default with { BreakParentheses = BreakMode.IfWritten, ConditionParenthesisContentPosition = ContentPosition.SameLine, ConditionParenthesisClosePosition = EndPosition.SameLine, AlignConditionParenthesisContent = true, MaxLineLength = maxLineLength }));
    }

    [Theory]
    [InlineData("SELECT a\nFROM t\nWHERE b = 1\nAND (c = 1\nOR d = 2)", "SELECT a\nFROM t\nWHERE\n    b = 1\n    AND (c = 1\n         OR d = 2)")]
    [InlineData("SELECT a\nFROM t\nWHERE b = 1\nAND (\nc = 1\nOR d = 2)", "SELECT a\nFROM t\nWHERE\n    b = 1\n    AND (\n        c = 1\n        OR d = 2)")]
    [InlineData("SELECT a\nFROM t\nWHERE b = 1\nAND (\nc = 1\nOR d = 2\n)", "SELECT a\nFROM t\nWHERE\n    b = 1\n    AND (\n        c = 1\n        OR d = 2\n    )")]
    [InlineData("SELECT a\nFROM t\nWHERE b = 1\nAND (c = 1\nOR d = 2\n)", "SELECT a\nFROM t\nWHERE\n    b = 1\n    AND (c = 1\n         OR d = 2\n    )")]
    [InlineData("SELECT a\nFROM t\nWHERE b = 1\nAND (c = 1 OR d = 2)", "SELECT a\nFROM t\nWHERE\n    b = 1\n    AND (c = 1 OR d = 2)")]
    [InlineData("SELECT a\nFROM t\nWHERE ((b = 1\nAND c = 2)\nOR d = 3\n)\nAND e = 4", "SELECT a\nFROM t\nWHERE\n    ((b = 1\n      AND c = 2)\n     OR d = 3\n    )\n    AND e = 4")]
    [InlineData("SELECT a\nFROM t\nWHERE ((b = 1\nAND c = 2\n)\nOR d = 3)\nAND e = 4", "SELECT a\nFROM t\nWHERE\n    ((b = 1\n      AND c = 2\n     )\n     OR d = 3)\n    AND e = 4")]
    [InlineData("SELECT a\nFROM t\nWHERE (\nb = 1\n)", "SELECT a\nFROM t\nWHERE (\n    b = 1\n)")]
    [InlineData("SELECT a\nFROM t\nWHERE (b IN (1,\n2)\n)", "SELECT a\nFROM t\nWHERE (b IN (\n    1,\n    2\n))")]
    [InlineData("SELECT a\nFROM t\nWHERE b = (\nCASE\nWHEN c = 1 THEN 2\nEND\n)", "SELECT a\nFROM t\nWHERE b = (\n    CASE\n        WHEN c = 1 THEN 2\n    END\n)")]
    [InlineData("SELECT a\nFROM t\nWHERE (b = 1\nOR EXISTS (\nSELECT 1\nFROM u\n))", "SELECT a\nFROM t\nWHERE (b = 1\n       OR EXISTS (\n           SELECT 1\n           FROM u\n       ))")]
    [InlineData("SELECT a\nFROM t\nWHERE (b = 1\nOR c = 2 -- d\n)", "SELECT a\nFROM t\nWHERE (b = 1\n       OR c = 2 -- d\n)")]
    [InlineData("SELECT a\nFROM t\nWHERE (b = 1\nOR c = 2 /* d */\n)", "SELECT a\nFROM t\nWHERE (b = 1\n       OR c = 2 /* d */\n)")]
    [InlineData("SELECT a\nFROM t\nWHERE (b = 1\nOR c = 2\n/* d */ )", "SELECT a\nFROM t\nWHERE (b = 1\n       OR c = 2\n       /* d */\n)")]
    [InlineData("SELECT a\nFROM t\nWHERE (\nb IN (1,\n2)\n)", "SELECT a\nFROM t\nWHERE (\n    b IN (\n        1,\n        2\n    )\n)")]
    [InlineData("SELECT a\nFROM t\nWHERE (b = 1 OR c = 2\nOR d = 3)", "SELECT a\nFROM t\nWHERE (b = 1\n       OR c = 2\n       OR d = 3)")]
    [InlineData("SELECT a\nFROM t\nWHERE (\nb = 1 OR c = 2)", "SELECT a\nFROM t\nWHERE (\n    b = 1\n    OR c = 2)")]
    [InlineData("SELECT a\nFROM t\nWHERE ( -- d\nb = 1\nOR c = 2)", "SELECT a\nFROM t\nWHERE ( -- d\n    b = 1\n    OR c = 2)")]
    [InlineData("SELECT a\nFROM t\nWHERE ((\nb = 1\nOR c = 2\n)\nAND d = 3)", "SELECT a\nFROM t\nWHERE ((\n           b = 1\n           OR c = 2\n       )\n       AND d = 3)")]
    [InlineData("SELECT a\nFROM t\nWHERE (/* d */\nb = 1\nOR c = 2)", "SELECT a\nFROM t\nWHERE (/* d */\n    b = 1\n    OR c = 2)")]
    public void WrittenParenthesisBreaksAreKept(string source, string expected)
    {
        var options = FormatterOptions.Default with { BreakParentheses = BreakMode.IfWritten, BreakSubqueries = BreakMode.IfWritten, ConditionParenthesisContentPosition = ContentPosition.IfWritten, ConditionParenthesisClosePosition = EndPosition.IfWritten, AlignConditionParenthesisContent = true };

        Assert.Equal(expected, FormattingSource.Format(source, options));
        Assert.Equal(expected, FormattingSource.Format(expected, options));
    }

    [Theory]
    [InlineData("SELECT a\nFROM t\nWHERE (b = 1\nOR c = 2)", "SELECT a\nFROM t\nWHERE (b = 1\n       OR c = 2)")]
    [InlineData("SELECT a\nFROM t\nWHERE (b = 1\nOR c = 2\n)", "SELECT a\nFROM t\nWHERE (b = 1\n       OR c = 2\n)")]
    [InlineData("SELECT a\nFROM t\nWHERE (b IN (1,\n2)\n)", "SELECT a\nFROM t\nWHERE (b IN (\n    1,\n    2\n))")]
    public void WrittenCloseIsKeptBehindAlignedContent(string source, string expected)
    {
        var options = FormatterOptions.Default with { BreakParentheses = BreakMode.IfWritten, ConditionParenthesisContentPosition = ContentPosition.SameLine, ConditionParenthesisClosePosition = EndPosition.IfWritten, AlignConditionParenthesisContent = true };

        Assert.Equal(expected, FormattingSource.Format(source, options));
        Assert.Equal(expected, FormattingSource.Format(expected, options));
    }

    [Theory]
    [InlineData("SELECT a\nFROM t\nWHERE (b IN (1,\n2)\n)", "SELECT a\nFROM t\nWHERE (\n    b IN (\n        1,\n        2\n    )\n)")]
    [InlineData("SELECT a\nFROM t\nWHERE (b IN (1,\n2))", "SELECT a\nFROM t\nWHERE (\n    b IN (\n        1,\n        2\n    ))")]
    public void WrittenCloseIsKeptBelowContent(string source, string expected)
    {
        var options = FormatterOptions.Default with { BreakParentheses = BreakMode.IfWritten, ConditionParenthesisContentPosition = ContentPosition.NextLine, ConditionParenthesisClosePosition = EndPosition.IfWritten };

        Assert.Equal(expected, FormattingSource.Format(source, options));
        Assert.Equal(expected, FormattingSource.Format(expected, options));
    }

    [Theory]
    [InlineData(24, "SELECT a\nFROM t\nWHERE (bb = 1 OR cc = 2 OR dd = 3)", "SELECT a\nFROM t\nWHERE (\n    bb = 1\n    OR cc = 2\n    OR dd = 3)")]
    [InlineData(24, "SELECT a\nFROM t\nWHERE (bbbb IN (11111, 22222, 33333))", "SELECT a\nFROM t\nWHERE (bbbb IN (\n    11111,\n    22222,\n    33333\n))")]
    [InlineData(40, "SELECT a\nFROM t\nWHERE (\nbb = 1 OR cc = 2\n)", "SELECT a\nFROM t\nWHERE (bb = 1 OR cc = 2)")]
    public void LongConditionsAreBelow(int maxLineLength, string source, string expected)
    {
        var options = FormatterOptions.Default with { MaxLineLength = maxLineLength, ConditionParenthesisContentPosition = ContentPosition.IfWritten, ConditionParenthesisClosePosition = EndPosition.IfWritten, AlignConditionParenthesisContent = true };

        Assert.Equal(expected, FormattingSource.Format(source, options));
        Assert.Equal(expected, FormattingSource.Format(expected, options));
    }

    [Theory]
    [InlineData("SELECT a\nFROM t\nWHERE (bbbb = 1 AND cccc = 2 AND dddd =\n3)", "SELECT a\nFROM t\nWHERE (bbbb = 1\n       AND cccc = 2\n       AND dddd =\n           3)")]
    [InlineData("SELECT a\nFROM t\nWHERE (\nbbbb = 1 AND cccc = 2 AND dddd = 3)", "SELECT a\nFROM t\nWHERE (\n    bbbb = 1\n    AND cccc = 2\n    AND dddd = 3)")]
    [InlineData("SELECT a\nFROM t\nWHERE (bbb = 11\nAND ccc = 22) AND dddd = 3", "SELECT a\nFROM t\nWHERE\n    (bbb = 11\n     AND ccc = 22)\n    AND dddd = 3")]
    public void LongConditionsKeepWrittenOpenBreak(string source, string expected)
    {
        var options = FormatterOptions.Default with { MaxLineLength = 26, BreakConditions = BreakMode.IfLong, BreakParentheses = BreakMode.IfWritten, ConditionParenthesisContentPosition = ContentPosition.IfWritten, ConditionParenthesisClosePosition = EndPosition.IfWritten, AlignConditionParenthesisContent = true };

        Assert.Equal(expected, FormattingSource.Format(source, options));
        Assert.Equal(expected, FormattingSource.Format(expected, options));
    }

    [Fact]
    public void LongContentBelowIsKeptOnOneLine()
    {
        const string expected = "SELECT a\nFROM t\nWHERE (\n    bbbb = 1 OR cccc = 2)";
        var options = FormatterOptions.Default with { MaxLineLength = 26, BreakConditions = BreakMode.IfLong, ConditionParenthesisContentPosition = ContentPosition.IfWritten, ConditionParenthesisClosePosition = EndPosition.IfWritten, AlignConditionParenthesisContent = true };

        Assert.Equal(expected, FormattingSource.Format("SELECT a\nFROM t\nWHERE (bbbb = 1 OR cccc = 2)", options));
        Assert.Equal(expected, FormattingSource.Format(expected, options));
    }
}
