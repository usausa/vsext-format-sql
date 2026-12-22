namespace BeaverKnife.FormatSql.Core.Cli;

using BeaverKnife.FormatSql.Core.Formatting;
using BeaverKnife.FormatSql.Core.Options;
using BeaverKnife.FormatSql.Tools.Reports;

public sealed class DiffReportTests
{
    [Fact]
    public void DiffShowsChanges()
    {
        var file = CreateFile("a\nb\nc\n", [new TextEdit(2, 1, "B")]);

        Assert.Equal("--- a/Query.sql\n+++ b/Query.sql\n@@ -1,3 +1,3 @@\n a\n-b\n+B\n c\n", Write(file));
    }

    [Fact]
    public void DistantChangesAreSeparateHunks()
    {
        var file = CreateFile("1\n2\n3\n4\n5\n6\n7\n8\n9\n", [new TextEdit(0, 1, "a\nb"), new TextEdit(16, 1, "c")]);

        Assert.Equal("--- a/Query.sql\n+++ b/Query.sql\n@@ -1,4 +1,5 @@\n-1\n+a\n+b\n 2\n 3\n 4\n@@ -6,4 +7,4 @@\n 6\n 7\n 8\n-9\n+c\n", Write(file));
    }

    [Fact]
    public void DiffMarksMissingFinalLineBreak()
    {
        var file = CreateFile("a", [new TextEdit(0, 1, "b")]);

        Assert.Equal("--- a/Query.sql\n+++ b/Query.sql\n@@ -1,1 +1,1 @@\n-a\n\\ No newline at end of file\n+b\n\\ No newline at end of file\n", Write(file));
    }

    [Theory]
    [InlineData(FileEncoding.Utf8Bom, FileEncoding.Utf8Bom, "--- a/Query.sql\n+++ b/Query.sql\n@@ -1,1 +1,1 @@\n-\uFEFFa\n+\uFEFFb\n")]
    [InlineData(FileEncoding.Utf8, FileEncoding.Utf8Bom, "encoding Query.sql: utf-8 -> utf-8-bom\n--- a/Query.sql\n+++ b/Query.sql\n@@ -1,1 +1,1 @@\n-a\n+\uFEFFb\n")]
    [InlineData(FileEncoding.Utf8Bom, FileEncoding.Utf8, "encoding Query.sql: utf-8-bom -> utf-8\n--- a/Query.sql\n+++ b/Query.sql\n@@ -1,1 +1,1 @@\n-\uFEFFa\n+b\n")]
    public void ByteOrderMarkIsShownWithChanges(FileEncoding source, FileEncoding output, string expected)
    {
        var file = CreateFile("a\n", [new TextEdit(0, 1, "b")]) with { SourceEncoding = source, OutputEncoding = output };

        Assert.Equal(expected, Write(file));
    }

    private static FileResult CreateFile(string source, IReadOnlyList<TextEdit> edits) =>
        new("Query.sql", FileStatus.NeedsFormatting, null, [], edits)
        {
            Source = source,
            SourceEncoding = FileEncoding.Utf8,
            OutputEncoding = FileEncoding.Utf8
        };

    private static string Write(FileResult file)
    {
        using var writer = new StringWriter();
        DiffReportWriter.Write(writer, new CliResult("format", [file], []));
        return writer.ToString();
    }
}
