namespace BeaverKnife.FormatSql.Core.Formatting;

using BeaverKnife.FormatSql.Core.Options;

public sealed class FunctionLayoutTests
{
    [Theory]
    [InlineData("SELECT f(a,\nb), c", "SELECT\n    f(\n        a,\n        b),\n    c")]
    [InlineData("SELECT f(\na\n) AS c", "SELECT f(\n    a) AS c")]
    [InlineData("SELECT f(g(a,\nb), c)", "SELECT f(\n    g(\n        a,\n        b),\n    c)")]
    [InlineData("SELECT f((SELECT a\nFROM t), b)", "SELECT f(\n    (\n        SELECT a\n        FROM t\n    ),\n    b)")]
    [InlineData("SELECT f(a,\n(SELECT b\nFROM t))", "SELECT f(\n    a,\n    (\n        SELECT b\n        FROM t\n    ))")]
    [InlineData("SELECT s.f(a,\nb), [f](a,\nb)", "SELECT\n    s.f(\n        a,\n        b),\n    [f](\n        a,\n        b)")]
    [InlineData("SELECT CAST(a\nAS NUMERIC(10, 2))", "SELECT CAST(\n    a AS NUMERIC(10, 2))")]
    [InlineData("SELECT a\nFROM f(a,\nb) t", "SELECT a\nFROM f(\n    a,\n    b) t")]
    [InlineData("SELECT a\nFROM t\nWHERE f(a,\nb) = 1\nAND c = 2", "SELECT a\nFROM t\nWHERE\n    f(\n        a,\n        b) = 1\n    AND c = 2")]
    [InlineData("SELECT f(a,\nb -- c\n)", "SELECT f(\n    a,\n    b -- c\n)")]
    [InlineData("SELECT f(a,\nb\n-- c\n)", "SELECT f(\n    a,\n    b\n    -- c\n)")]
    [InlineData("SELECT f(\n/*% if (x) { */\na\n/*% } */\n)", "SELECT f(\n/*% if (x) { */\n    a\n/*% } */\n)")]
    [InlineData("SELECT f(\n)", "SELECT f(\n)")]
    [InlineData("SELECT SUM(a) OVER (PARTITION BY b\nORDER BY c)", "SELECT SUM(a) OVER (\n    PARTITION BY b\n    ORDER BY c\n)")]
    [InlineData("SELECT a\nFROM t\nWHERE a IN (1,\n2)", "SELECT a\nFROM t\nWHERE a IN (\n    1,\n    2\n)")]
    [InlineData("SELECT a\nFROM t AS u (a,\nb)", "SELECT a\nFROM t AS u (\n    a,\n    b\n)")]
    [InlineData("CREATE TABLE t (a NUMERIC(10,\n2), PRIMARY KEY (a,\nb))", "CREATE TABLE t (\n    a NUMERIC(\n        10,\n        2\n    ),\n    PRIMARY KEY (\n        a,\n        b\n    )\n)")]
    [InlineData("SELECT a::NUMERIC(10,\n2)", "SELECT a::NUMERIC(\n    10,\n    2\n)")]
    [InlineData("CREATE INDEX i ON t (a,\nb)", "CREATE INDEX i ON t (\n    a,\n    b\n)")]
    [InlineData("INSERT INTO t (a,\nb)\nVALUES (f(a,\nb), 1)", "INSERT INTO t (\n    a,\n    b\n) VALUES (\n    f(\n        a,\n        b),\n    1\n)")]
    [InlineData("SELECT f(a,\nb) + g(c,\nd)", "SELECT f(\n    a,\n    b) + g(\n    c,\n    d)")]
    [InlineData("SELECT f(\n10)", "SELECT f(\n    10)")]
    [InlineData("SELECT a\nFROM t (NOLOCK,\nUPDLOCK)", "SELECT a\nFROM t (\n    NOLOCK,\n    UPDLOCK\n)")]
    [InlineData("CREATE INDEX i ON t (a(\n10))", "CREATE INDEX i ON t (\n    a(\n        10\n    )\n)")]
    [InlineData("CREATE INDEX i ON t (f(a,\nb))", "CREATE INDEX i ON t (\n    f(\n        a,\n        b)\n)")]
    public void FunctionsCloseBehindArguments(string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default with { FunctionArgumentsClosePosition = EndPosition.SameLine, BreakParentheses = BreakMode.IfWritten, BreakSubqueries = BreakMode.IfWritten, BreakInsertLists = BreakMode.IfWritten }));
    }

    [Theory]
    [InlineData(24, "SELECT f(aaaaaaaaaa, bbbbbbbbbb)", "SELECT f(\n    aaaaaaaaaa,\n    bbbbbbbbbb)")]
    [InlineData(20, "SELECT f(aaaaaaaaaa, g(bbbbbb)) AS c", "SELECT f(\n    aaaaaaaaaa,\n    g(bbbbbb)) AS c")]
    [InlineData(18, "SELECT f(aaaaaaaaaa, g(bb, cc)) AS d", "SELECT f(\n    aaaaaaaaaa,\n    g(\n        bb,\n        cc)) AS d")]
    public void ClosingParenthesisIsMeasuredWithArguments(int maxLineLength, string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default with { FunctionArgumentsClosePosition = EndPosition.SameLine, MaxLineLength = maxLineLength }));
    }

    [Theory]
    [InlineData("SELECT f(a,\nb), g(\na,\nb\n)", "SELECT\n    f(\n        a,\n        b),\n    g(\n        a,\n        b\n    )")]
    [InlineData("SELECT f(g(a,\nb\n), c)", "SELECT f(\n    g(\n        a,\n        b\n    ),\n    c)")]
    [InlineData("SELECT f(g(a,\nb), c\n) AS d", "SELECT f(\n    g(\n        a,\n        b),\n    c\n) AS d")]
    [InlineData("SELECT f(a,\nb /* c */\n)", "SELECT f(\n    a,\n    b /* c */\n)")]
    [InlineData("SELECT f(a,\nb\n/* c */ )", "SELECT f(\n    a,\n    b\n    /* c */\n)")]
    [InlineData("SELECT f(a,\nb -- c\n)", "SELECT f(\n    a,\n    b -- c\n)")]
    [InlineData("SELECT a\nFROM t\nWHERE a IN (1,\n2)", "SELECT a\nFROM t\nWHERE a IN (\n    1,\n    2\n)")]
    public void WrittenCloseIsKept(string source, string expected)
    {
        var options = FormatterOptions.Default with { FunctionArgumentsClosePosition = EndPosition.IfWritten, BreakParentheses = BreakMode.IfWritten };

        Assert.Equal(expected, FormattingSource.Format(source, options));
        Assert.Equal(expected, FormattingSource.Format(expected, options));
    }

    [Fact]
    public void LongArgumentsWrittenOnOneLineCloseBehindArguments()
    {
        const string expected = "SELECT f(\n    aaaaaaaaaa,\n    bbbbbbbbbb)";
        var options = FormatterOptions.Default with { FunctionArgumentsClosePosition = EndPosition.IfWritten, MaxLineLength = 24 };

        Assert.Equal(expected, FormattingSource.Format("SELECT f(aaaaaaaaaa, bbbbbbbbbb)", options));
        Assert.Equal(expected, FormattingSource.Format(expected, options));
    }
}
