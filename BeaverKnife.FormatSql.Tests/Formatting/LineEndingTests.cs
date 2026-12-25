namespace BeaverKnife.FormatSql.Core.Formatting;

using BeaverKnife.FormatSql.Core.Options;

public sealed class LineEndingTests
{
    [Theory]
    [InlineData("SELECT a,\r\nb\rFROM t\n", EndOfLine.Lf, "SELECT\n    a,\n    b\nFROM t\n")]
    [InlineData("SELECT a,\r\nb\rFROM t\n", EndOfLine.CrLf, "SELECT\r\n    a,\r\n    b\r\nFROM t\r\n")]
    [InlineData("SELECT a; -- b\r\n-- c\r\n", EndOfLine.Lf, "SELECT a; -- b\n-- c\n")]
    [InlineData("SELECT a; -- b\n-- c\n", EndOfLine.CrLf, "SELECT a; -- b\r\n-- c\r\n")]
    [InlineData("/* a\r\nb\rc */\nSELECT d", EndOfLine.Lf, "/* a\nb\nc */\nSELECT d")]
    [InlineData("/* a\r\nb\rc */\nSELECT d", EndOfLine.CrLf, "/* a\r\nb\r\nc */\r\nSELECT d")]
    [InlineData("DROP\r\nTABLE t;\r\nGO\r\nDROP TABLE u", EndOfLine.Lf, "DROP\nTABLE t;\nGO\nDROP TABLE u")]
    [InlineData("SELECT a\n\n\n\nFROM t", EndOfLine.CrLf, "SELECT a\r\n\r\nFROM t")]
    [InlineData("\nSELECT a", EndOfLine.CrLf, "SELECT a")]
    public void LineBreaksAreConverted(string source, EndOfLine endOfLine, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default with { EndOfLine = endOfLine }));
    }

    [Theory]
    [InlineData("SELECT 'a\r\nb\rc',\r\nd", "SELECT\n    'a\r\nb\rc',\n    d")]
    [InlineData("SELECT $$a\r\nb$$\r\nFROM t", "SELECT $$a\r\nb$$\nFROM t")]
    [InlineData("SELECT \"a\r\nb\",\r\n[c\r\nd]", "SELECT\n    \"a\r\nb\",\n    [c\r\nd]")]
    [InlineData("SELECT a\r\n/*% var b = @\"c\r\nd\"; */\r\nFROM t", "SELECT a\n/*% var b = @\"c\r\nd\"; */\nFROM t")]
    [InlineData("SELECT a\r\n-- @formatter:off\r\n, b\r\n-- @formatter:on\r\nFROM t", "SELECT a\n-- @formatter:off\r\n, b\n-- @formatter:on\nFROM t")]
    [InlineData("COPY t FROM stdin;\r\n1\r\n\\.\r\nSELECT a", "COPY t FROM stdin;\n1\r\n\\.\nSELECT a")]
    [InlineData("DELIMITER $$\r\nSELECT a$$\r\nDELIMITER ;\r\nSELECT a", "DELIMITER $$\r\nSELECT a$$\r\nDELIMITER ;\nSELECT a")]
    public void LineBreaksInValuesAreKept(string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default with { EndOfLine = EndOfLine.Lf }));
    }

    [Fact]
    public void LineBreaksAreKeptWithoutEndOfLine()
    {
        const string source = "/* a\rb */\r\nSELECT a\nFROM t\rWHERE b = 'c\nd'\r\n";

        Assert.Equal(source, FormattingSource.Format(source, FormatterOptions.Default));
    }

    [Theory]
    [InlineData("SELECT a, b\nFROM t", "SELECT\n    a,\n    b\nFROM t")]
    [InlineData("SELECT a, b\r\nFROM t", "SELECT\r\n    a,\r\n    b\r\nFROM t")]
    [InlineData("SELECT a, b\rFROM t", "SELECT\r    a,\r    b\rFROM t")]
    [InlineData("SELECT a; SELECT b", "SELECT a;\nSELECT b")]
    [InlineData("SELECT a, b\r\nFROM t\r\nWHERE c = 1\n", "SELECT\r\n    a,\r\n    b\r\nFROM t\r\nWHERE c = 1\n")]
    [InlineData("SELECT a, b\nFROM t\r\n", "SELECT\n    a,\n    b\nFROM t\r\n")]
    [InlineData("SELECT\r\n\r\na; SELECT b\nFROM t\n", "SELECT a;\nSELECT b\nFROM t\n")]
    public void NewLineBreaksUseMostCommonLineBreak(string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default));
    }

    [Theory]
    [InlineData(EndOfLine.Lf, "SELECT\n    a,\n    b\nFROM t")]
    [InlineData(EndOfLine.CrLf, "SELECT\r\n    a,\r\n    b\r\nFROM t")]
    public void NewLineBreaksUseEndOfLine(EndOfLine endOfLine, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format("SELECT a, b\rFROM t", FormatterOptions.Default with { EndOfLine = endOfLine }));
    }

    [Theory]
    [InlineData("SELECT a", true, null, "SELECT a\n")]
    [InlineData("SELECT a;  ", true, null, "SELECT a;\n")]
    [InlineData("SELECT a;\r\n-- b", true, null, "SELECT a;\r\n-- b\r\n")]
    [InlineData("SELECT a;\n\n  \n", true, null, "SELECT a;\n")]
    [InlineData("SELECT a;\r\n\n", true, null, "SELECT a;\r\n")]
    [InlineData("SELECT a\r\nFROM t\r\nWHERE b = 1\n\n", true, null, "SELECT a\r\nFROM t\r\nWHERE b = 1\n")]
    [InlineData("SELECT a;\r\n\n", true, EndOfLine.Lf, "SELECT a;\n")]
    [InlineData("SELECT a;", true, EndOfLine.CrLf, "SELECT a;\r\n")]
    [InlineData("SELECT a;\n \n", false, null, "SELECT a;")]
    [InlineData("SELECT a;\n-- b\n", false, EndOfLine.CrLf, "SELECT a;\r\n-- b")]
    [InlineData("SELECT a;\n\n", null, null, "SELECT a;\n\n")]
    [InlineData("SELECT a\nGO", true, null, "SELECT a\nGO\n")]
    [InlineData("\n\n", true, null, "\n\n")]
    public void FinalNewlineIsNormalized(string source, bool? insert, EndOfLine? endOfLine, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default with { InsertFinalNewline = insert, EndOfLine = endOfLine }));
    }

    [Theory]
    [InlineData("COPY t FROM stdin;", "COPY t FROM stdin;\n")]
    [InlineData("COPY t FROM stdin;\n1", "COPY t FROM stdin;\n1")]
    [InlineData("COPY t FROM stdin;\n1\n", "COPY t FROM stdin;\n1\n")]
    [InlineData("COPY t FROM stdin;\n1\\.", "COPY t FROM stdin;\n1\\.")]
    [InlineData("COPY t FROM stdin;\n1\n\\.", "COPY t FROM stdin;\n1\n\\.\n")]
    [InlineData("COPY t FROM stdin;\n1\n\\.\n\n", "COPY t FROM stdin;\n1\n\\.\n")]
    [InlineData("COPY t FROM stdin;;", "COPY t FROM stdin;;\n")]
    [InlineData("COPY t FROM stdin; -- a", "COPY t FROM stdin; -- a\n")]
    [InlineData("COPY t FROM stdin; -- a\n1", "COPY t FROM stdin; -- a\n1")]
    [InlineData("COPY t FROM stdin;\n\\.", "COPY t FROM stdin;\n\\.\n")]
    [InlineData("\\copy t from stdin\n1", "\\copy t from stdin\n1")]
    [InlineData("\\copy t from stdin\n1\n\\.", "\\copy t from stdin\n1\n\\.\n")]
    [InlineData("\\copy t from 'a.txt'", "\\copy t from 'a.txt'\n")]
    [InlineData("SELECT a;\nCOPY t FROM stdin;\n1", "SELECT a;\nCOPY t FROM stdin;\n1")]
    [InlineData("COPY t FROM 'a.txt';\n\\echo", "COPY t FROM 'a.txt';\n\\echo\n")]
    public void OpenDataIsNotExtended(string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default with { InsertFinalNewline = true }));
    }
}
