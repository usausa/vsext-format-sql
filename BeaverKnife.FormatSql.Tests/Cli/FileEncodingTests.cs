namespace BeaverKnife.FormatSql.Core.Cli;

using System.Text;
using System.Text.Json;

using BeaverKnife.FormatSql.Core.Configuration;
using BeaverKnife.FormatSql.Core.Options;
using BeaverKnife.FormatSql.Tools.Files;

public sealed class FileEncodingTests
{
    private const string Source = "SELECT 1;\n";

    [Theory]
    [InlineData(FileEncoding.Utf16Le, "utf-8", FileEncoding.Utf8, "utf-16le -> utf-8")]
    [InlineData(FileEncoding.Utf8, "utf-8-bom", FileEncoding.Utf8Bom, "utf-8 -> utf-8-bom")]
    [InlineData(FileEncoding.Utf8Bom, "utf-16be", FileEncoding.Utf16Be, "utf-8-bom -> utf-16be")]
    [InlineData(FileEncoding.Utf16Be, "utf-16le", FileEncoding.Utf16Le, "utf-16be -> utf-16le")]
    public async Task WriteConvertsEncoding(FileEncoding source, string name, FileEncoding target, string change)
    {
        const string text = "SELECT 1;\r\nSELECT N'\U0001F600\u3042';\n";
        using var temp = new TempDirectory();
        temp.Write(ConfigurationKeys.FileName, $$"""{ "encoding": "{{name}}" }""");
        var path = temp.WriteBytes("Query.sql", SourceDocument.Encode(text, source));

        var result = await CliRunner.RunAsync(temp.Path, "format", "--write");

        Assert.Equal(0, result.ExitCode);
        Assert.Contains("Query.sql: formatted (encoding " + change + ")", result.Output, StringComparison.Ordinal);
        Assert.Equal(SourceDocument.Encode(text, target), await File.ReadAllBytesAsync(path, TestContext.Current.CancellationToken));
        Assert.Equal(0, (await CliRunner.RunAsync(temp.Path, "check")).ExitCode);
    }

    [Fact]
    public async Task CheckReportsEncodingChange()
    {
        using var temp = new TempDirectory();
        temp.Write(ConfigurationKeys.FileName, """{ "encoding": "utf-8-bom" }""");
        temp.Write("Query.sql", Source);

        var result = await CliRunner.RunAsync(temp.Path, "check");

        Assert.Equal(1, result.ExitCode);
        Assert.Contains("Query.sql: needs formatting (encoding utf-8 -> utf-8-bom)", result.Output, StringComparison.Ordinal);
    }

    [Fact]
    public async Task MatchingEncodingIsUnchanged()
    {
        using var temp = new TempDirectory();
        temp.Write(ConfigurationKeys.FileName, """{ "encoding": "utf-16le" }""");
        temp.WriteBytes("Query.sql", SourceDocument.Encode(Source, FileEncoding.Utf16Le));

        var result = await CliRunner.RunAsync(temp.Path, "check");

        Assert.Equal(0, result.ExitCode);
        Assert.Contains("1 files: 1 unchanged", result.Output, StringComparison.Ordinal);
    }

    [Fact]
    public async Task TextThatCannotBeReadBackIsNotWritten()
    {
        using var temp = new TempDirectory();
        temp.Write(ConfigurationKeys.FileName, """{ "encoding": "utf-8" }""");
        var bytes = SourceDocument.Encode("\uFEFF" + Source, FileEncoding.Utf16Le);
        var path = temp.WriteBytes("Query.sql", bytes);

        var result = await CliRunner.RunAsync(temp.Path, "format", "--write");

        Assert.Equal(2, result.ExitCode);
        Assert.Contains("Query.sql: error SQLFORMAT900: The converted file cannot be read back.", result.Output, StringComparison.Ordinal);
        Assert.Equal(bytes, await File.ReadAllBytesAsync(path, TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task JsonReportsEncodings()
    {
        using var temp = new TempDirectory();
        temp.Write(ConfigurationKeys.FileName, """{ "encoding": "utf-8" }""");
        temp.WriteBytes("A.sql", SourceDocument.Encode(Source, FileEncoding.Utf16Le));
        temp.Write("B.sql", Source);
        temp.WriteBytes("C.sql", [0x82, 0xA0]);
        temp.Write("Invalid/" + ConfigurationKeys.FileName, """{ "indentSize": 0 }""");
        temp.Write("Invalid/D.sql", Source);

        var result = await CliRunner.RunAsync(temp.Path, "check", "--format", "json");

        Assert.Equal(2, result.ExitCode);
        using var document = JsonDocument.Parse(result.Output);
        var files = document.RootElement.GetProperty("files").EnumerateArray().ToDictionary(static x => x.GetProperty("path").GetString()!, StringComparer.Ordinal);
        AssertFile(files["A.sql"], "needs_formatting", "utf-16le", "utf-8");
        AssertFile(files["B.sql"], "unchanged", "utf-8", "utf-8");
        AssertFile(files["C.sql"], "error", null, null);
        AssertFile(files["Invalid/D.sql"], "error", "utf-8", null);
    }

    [Theory]
    [InlineData(FileEncoding.Utf8, "utf-8-bom", "encoding Query.sql: utf-8 -> utf-8-bom\n--- a/Query.sql\n+++ b/Query.sql\n@@ -1,1 +1,1 @@\n-SELECT 1;\n+\uFEFFSELECT 1;\n")]
    [InlineData(FileEncoding.Utf8Bom, "utf-8", "encoding Query.sql: utf-8-bom -> utf-8\n--- a/Query.sql\n+++ b/Query.sql\n@@ -1,1 +1,1 @@\n-\uFEFFSELECT 1;\n+SELECT 1;\n")]
    [InlineData(FileEncoding.Utf16Le, "utf-16be", "encoding Query.sql: utf-16le -> utf-16be\n")]
    public async Task DiffShowsEncodingChange(FileEncoding source, string name, string expected)
    {
        using var temp = new TempDirectory();
        temp.Write(ConfigurationKeys.FileName, $$"""{ "encoding": "{{name}}" }""");
        temp.WriteBytes("Query.sql", SourceDocument.Encode(Source, source));

        var result = await CliRunner.RunAsync(temp.Path, "format", "--dry-run", "--format", "diff");

        Assert.Equal(0, result.ExitCode);
        Assert.Equal(expected, result.Output);
    }

    [Fact]
    public async Task StdoutUsesEncoding()
    {
        using var temp = new TempDirectory();
        temp.Write(ConfigurationKeys.FileName, """{ "encoding": "utf-16le" }""");

        var result = await CliRunner.RunAsync(temp.Path, Encoding.UTF8.GetBytes(Source), TestContext.Current.CancellationToken, "format", "-", "--stdin-filename", "Query.sql", "--stdout");

        Assert.Equal(0, result.ExitCode);
        Assert.Equal(SourceDocument.Encode(Source, FileEncoding.Utf16Le), result.Content.ToArray());
    }

    private static void AssertFile(JsonElement file, string status, string? sourceEncoding, string? outputEncoding)
    {
        Assert.Equal(status, file.GetProperty("status").GetString());
        Assert.Equal(sourceEncoding, file.GetProperty("sourceEncoding").GetString());
        Assert.Equal(outputEncoding, file.GetProperty("outputEncoding").GetString());
    }
}
