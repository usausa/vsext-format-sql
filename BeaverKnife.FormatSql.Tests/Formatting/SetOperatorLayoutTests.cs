namespace BeaverKnife.FormatSql.Core.Formatting;

using BeaverKnife.FormatSql.Core.Options;

public sealed class SetOperatorLayoutTests
{
    [Theory]
    [InlineData("SELECT a FROM t UNION SELECT b FROM u", "SELECT a FROM t UNION SELECT b FROM u")]
    [InlineData("SELECT a FROM t\nUNION SELECT b FROM u", "SELECT a\nFROM t\nUNION\nSELECT b\nFROM u")]
    [InlineData("SELECT a FROM t UNION ALL\nSELECT b FROM u ORDER BY a", "SELECT a\nFROM t\nUNION ALL\nSELECT b\nFROM u\nORDER BY a")]
    [InlineData("SELECT a FROM t\nUNION\nDISTINCT SELECT b FROM u", "SELECT a\nFROM t\nUNION DISTINCT\nSELECT b\nFROM u")]
    [InlineData("SELECT a FROM t\nINTERSECT SELECT b FROM u EXCEPT SELECT c FROM v MINUS SELECT d FROM w", "SELECT a\nFROM t\nINTERSECT\nSELECT b\nFROM u\nEXCEPT\nSELECT c\nFROM v\nMINUS\nSELECT d\nFROM w")]
    [InlineData("SELECT a, b\nUNION ALL VALUES (1, 2), (3, 4) LIMIT 1", "SELECT\n    a,\n    b\nUNION ALL\nVALUES\n    (1, 2),\n    (3, 4)\nLIMIT 1")]
    [InlineData("SELECT a FROM (SELECT b FROM t UNION SELECT c FROM u) v\nORDER BY a", "SELECT a\nFROM (\n    SELECT b\n    FROM t\n    UNION\n    SELECT c\n    FROM u\n) v\nORDER BY a")]
    [InlineData("SELECT a EXCEPT (b, c)\nFROM t", "SELECT a EXCEPT (b, c)\nFROM t")]
    [InlineData("INSERT INTO t (a)\nSELECT 1 UNION SELECT 2", "INSERT INTO t (a)\nSELECT 1\nUNION\nSELECT 2")]
    public void OperatorsAreOnTheirLines(string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default));
    }

    [Theory]
    [InlineData(LayoutMode.Always, "(SELECT a FROM t) UNION (SELECT b FROM u)\nORDER BY a", "(\n    SELECT a\n    FROM t\n)\nUNION\n(\n    SELECT b\n    FROM u\n)\nORDER BY a")]
    [InlineData(LayoutMode.Always, "SELECT a FROM t\nUNION ALL (SELECT b FROM u LIMIT 1) UNION SELECT c", "SELECT a\nFROM t\nUNION ALL\n(\n    SELECT b\n    FROM u\n    LIMIT 1\n)\nUNION\nSELECT c")]
    [InlineData(LayoutMode.Always, "((SELECT a FROM t\n))", "(\n    (\n        SELECT a\n        FROM t\n    )\n)")]
    [InlineData(LayoutMode.Never, "(SELECT a FROM t)\nUNION (SELECT b FROM u)", "(SELECT a FROM t)\nUNION\n(SELECT b FROM u)")]
    [InlineData(LayoutMode.Multiline, "(SELECT a FROM t)\nUNION (SELECT b FROM u)", "(\n    SELECT a\n    FROM t\n)\nUNION\n(\n    SELECT b\n    FROM u\n)")]
    [InlineData(LayoutMode.Multiline, "SELECT a FROM ((SELECT b FROM t) UNION (SELECT c FROM u)) v\nORDER BY a", "SELECT a\nFROM (\n    (\n        SELECT b\n        FROM t\n    )\n    UNION\n    (\n        SELECT c\n        FROM u\n    )\n) v\nORDER BY a")]
    [InlineData(LayoutMode.Preserve, "(SELECT a FROM t)\nUNION (SELECT b\nFROM u)", "(SELECT a FROM t)\nUNION\n(\n    SELECT b\n    FROM u\n)")]
    public void ParenthesizedQueriesAreBroken(LayoutMode mode, string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default with { BreakSubqueries = mode }));
    }

    [Theory]
    [InlineData("SELECT a\n-- b\nUNION\nSELECT c", "SELECT a\n-- b\nUNION\nSELECT c")]
    [InlineData("SELECT a -- b\nUNION -- c\nSELECT d", "SELECT a -- b\nUNION -- c\nSELECT d")]
    [InlineData("SELECT a\nUNION\n-- b\nSELECT c", "SELECT a\nUNION\n-- b\nSELECT c")]
    [InlineData("SELECT a\nUNION /* b */ SELECT c", "SELECT a\nUNION /* b */\nSELECT c")]
    [InlineData("SELECT a\nUNION -- b\n(SELECT c)", "SELECT a\nUNION -- b\n(\n    SELECT c\n)")]
    [InlineData("SELECT a\nUNION\n-- b\n(SELECT c)", "SELECT a\nUNION\n-- b\n(\n    SELECT c\n)")]
    [InlineData("SELECT a\n\nUNION\n\nSELECT b", "SELECT a\n\nUNION\n\nSELECT b")]
    public void CommentsAreKeptBetweenQueries(string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default));
    }

    [Theory]
    [InlineData("SELECT a\n/*% if (b) { */ UNION SELECT c /*% } */", "SELECT a\n/*% if (b) { */\nUNION\nSELECT c\n/*% } */")]
    [InlineData("SELECT a\n/*% if (b) { */ UNION /*% } else { */ UNION ALL /*% } */ SELECT c", "SELECT a\n/*% if (b) { */\nUNION\n/*% } else { */\nUNION ALL\n/*% } */\nSELECT c")]
    [InlineData("SELECT a UNION /*% if (b) { */ SELECT c /*% } else { */ SELECT d /*% } */\nORDER BY a", "SELECT a UNION /*% if (b) { */ SELECT c /*% } else { */ SELECT d /*% } */\nORDER BY a")]
    public void DirectivesAreKeptBetweenQueries(string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default));
    }

    [Theory]
    [InlineData(35, "SELECT a FROM t UNION SELECT b FROM u", "SELECT a\nFROM t\nUNION\nSELECT b\nFROM u")]
    [InlineData(30, "SELECT aaaaaa, bbbbbb FROM t UNION SELECT cccccccccc, dddddddddd FROM u", "SELECT\n    aaaaaa,\n    bbbbbb\nFROM t\nUNION\nSELECT\n    cccccccccc,\n    dddddddddd\nFROM u")]
    public void LongQueriesAreSplit(int maxLineLength, string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default with { MaxLineLength = maxLineLength }));
    }

    [Theory]
    [InlineData("UNION\nSELECT a", "UNION\nSELECT a")]
    [InlineData("SELECT a\nUNION", "SELECT a\nUNION")]
    [InlineData("SELECT a\nUNION UNION SELECT b", "SELECT a\nUNION\nUNION\nSELECT b")]
    [InlineData("SELECT a\nUNION b", "SELECT a\nUNION b")]
    [InlineData("UPDATE\nUNION, ()", "UPDATE\nUNION, ()")]
    [InlineData("SELECT a\nUNION ALL (b)", "SELECT a\nUNION ALL (b)")]
    public void UnfinishedQueriesAreFormatted(string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default));
    }
}
