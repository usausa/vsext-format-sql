namespace BeaverKnife.FormatSql.Core.Cli;

using System.Text.Json;

using BeaverKnife.FormatSql.Core.Configuration;
using BeaverKnife.FormatSql.Core.Diagnostics;
using BeaverKnife.FormatSql.Core.Formatting;
using BeaverKnife.FormatSql.Core.Options;
using BeaverKnife.FormatSql.Tools.Files;
using BeaverKnife.FormatSql.Tools.Reports;

public sealed class SarifReportTests
{
    private const string Source = "SELECT 1;\n";

    [Fact]
    public async Task FilesThatNeedFormattingAreResults()
    {
        using var temp = new TempDirectory();
        temp.Write(ConfigurationKeys.FileName, """{ "encoding": "utf-8-bom" }""");
        var path = temp.Write("Views/a b#%\u3042.sql", Source);
        temp.WriteBytes("C.sql", SourceDocument.Encode(Source, FileEncoding.Utf8Bom));

        var result = await CliRunner.RunAsync(temp.Path, "check", "--format", "sarif");

        Assert.Equal(1, result.ExitCode);
        Assert.Empty(result.Error);
        using var document = JsonDocument.Parse(result.Output);
        Assert.Equal("2.1.0", document.RootElement.GetProperty("version").GetString());
        var run = Assert.Single(document.RootElement.GetProperty("runs").EnumerateArray());
        var driver = run.GetProperty("tool").GetProperty("driver");
        Assert.Equal("format-sql", driver.GetProperty("name").GetString());
        Assert.Equal(DiagnosticCodes.FormattingRequired, Assert.Single(driver.GetProperty("rules").EnumerateArray()).GetProperty("id").GetString());
        var invocation = run.GetProperty("invocations")[0];
        Assert.True(invocation.GetProperty("executionSuccessful").GetBoolean());
        Assert.Equal(1, invocation.GetProperty("exitCode").GetInt32());
        Assert.Equal(new Uri(temp.Path + Path.DirectorySeparatorChar).AbsoluteUri, run.GetProperty("originalUriBaseIds").GetProperty("%SRCROOT%").GetProperty("uri").GetString());
        Assert.Equal("utf16CodeUnits", run.GetProperty("columnKind").GetString());
        var item = Assert.Single(run.GetProperty("results").EnumerateArray());
        Assert.Equal(DiagnosticCodes.FormattingRequired, item.GetProperty("ruleId").GetString());
        Assert.Equal("warning", item.GetProperty("level").GetString());
        Assert.Equal("The file needs formatting.", item.GetProperty("message").GetProperty("text").GetString());
        var location = item.GetProperty("locations")[0].GetProperty("physicalLocation");
        Assert.Equal("Views/a%20b%23%25%E3%81%82.sql", location.GetProperty("artifactLocation").GetProperty("uri").GetString());
        Assert.Equal(Path.GetFullPath(path), ResolvePath(run, location));
        AssertRegion(location, 1, 1);
    }

    [Theory]
    [InlineData("a\nb\n", 2, 1, "c", 2, 1)]
    [InlineData("a\r\nb\r\n", 3, 1, "c", 2, 1)]
    [InlineData("a\nbcd\n", 2, 3, "bce", 2, 3)]
    [InlineData("ab\n", 1, 0, " ", 1, 2)]
    public void ResultIsAtFirstDifference(string source, int offset, int length, string replacement, int line, int column)
    {
        var file = new FileResult("Query.sql", FileStatus.NeedsFormatting, null, [], [new TextEdit(offset, length, replacement)]) { Source = source };

        AssertRegion(WriteResult(file), line, column);
    }

    [Fact]
    public void FileDiagnosticIsAtItsPosition()
    {
        var diagnostic = new Diagnostic(DiagnosticCodes.InvalidStructure, DiagnosticSeverity.Error, "Message.", 2, 3, 12, 1);

        AssertRegion(WriteResult(new FileResult("Query.sql", FileStatus.Error, null, [diagnostic], [])), 2, 3);
    }

    [Fact]
    public async Task DiagnosticsAreResults()
    {
        using var temp = new TempDirectory();
        temp.WriteBytes("A.sql", [0x82, 0xA0]);
        temp.Write("Invalid/" + ConfigurationKeys.FileName, "{\n  \"indentSize\": 0\n}\n");
        temp.Write("Invalid/B.sql", Source);
        temp.Write("Invalid/C.sql", Source);

        var result = await CliRunner.RunAsync(temp.Path, "check", "--format", "sarif");

        Assert.Equal(2, result.ExitCode);
        using var document = JsonDocument.Parse(result.Output);
        var run = document.RootElement.GetProperty("runs")[0];
        Assert.False(run.GetProperty("invocations")[0].GetProperty("executionSuccessful").GetBoolean());
        Assert.Equal(
            [DiagnosticCodes.UnsupportedEncoding, DiagnosticCodes.InvalidConfiguration],
            run.GetProperty("tool").GetProperty("driver").GetProperty("rules").EnumerateArray().Select(static x => x.GetProperty("id").GetString()));
        var results = run.GetProperty("results").EnumerateArray().ToList();
        Assert.Equal(2, results.Count);
        Assert.Equal(DiagnosticCodes.UnsupportedEncoding, results[0].GetProperty("ruleId").GetString());
        Assert.Equal("error", results[0].GetProperty("level").GetString());
        var encoding = results[0].GetProperty("locations")[0].GetProperty("physicalLocation");
        Assert.Equal("A.sql", encoding.GetProperty("artifactLocation").GetProperty("uri").GetString());
        Assert.False(encoding.TryGetProperty("region", out _));
        Assert.Equal(DiagnosticCodes.InvalidConfiguration, results[1].GetProperty("ruleId").GetString());
        var configuration = results[1].GetProperty("locations")[0].GetProperty("physicalLocation");
        Assert.Equal("Invalid/" + ConfigurationKeys.FileName, configuration.GetProperty("artifactLocation").GetProperty("uri").GetString());
        Assert.Equal(2, configuration.GetProperty("region").GetProperty("startLine").GetInt32());
    }

    [Fact]
    public async Task RunDiagnosticsAreNotifications()
    {
        using var temp = new TempDirectory();
        temp.Write("Query.sql", Source);

        var result = await CliRunner.RunAsync(temp.Path, "check", "Query.sql", "Missing.sql", "--format", "sarif");

        Assert.Equal(2, result.ExitCode);
        using var document = JsonDocument.Parse(result.Output);
        var run = document.RootElement.GetProperty("runs")[0];
        Assert.Equal(0, run.GetProperty("results").GetArrayLength());
        var driver = run.GetProperty("tool").GetProperty("driver");
        Assert.Equal(0, driver.GetProperty("rules").GetArrayLength());
        Assert.Equal(DiagnosticCodes.NoTarget, Assert.Single(driver.GetProperty("notifications").EnumerateArray()).GetProperty("id").GetString());
        var invocation = run.GetProperty("invocations")[0];
        Assert.False(invocation.GetProperty("executionSuccessful").GetBoolean());
        var notification = Assert.Single(invocation.GetProperty("toolExecutionNotifications").EnumerateArray());
        Assert.Equal(DiagnosticCodes.NoTarget, notification.GetProperty("descriptor").GetProperty("id").GetString());
        Assert.Equal("error", notification.GetProperty("level").GetString());
        Assert.Equal("Missing.sql", notification.GetProperty("locations")[0].GetProperty("physicalLocation").GetProperty("artifactLocation").GetProperty("uri").GetString());
    }

    [Theory]
    [InlineData("check", "--format", "sarif")]
    [InlineData("check", "--format", "sarif", "--write")]
    public async Task ResultsAreAbsentWhenNoFileIsChecked(params string[] args)
    {
        using var temp = new TempDirectory();

        var result = await CliRunner.RunAsync(temp.Path, args);

        Assert.Equal(2, result.ExitCode);
        Assert.Empty(result.Error);
        using var document = JsonDocument.Parse(result.Output);
        var run = document.RootElement.GetProperty("runs")[0];
        Assert.False(run.TryGetProperty("results", out _));
        var invocation = run.GetProperty("invocations")[0];
        Assert.False(invocation.GetProperty("executionSuccessful").GetBoolean());
        Assert.Equal(2, invocation.GetProperty("exitCode").GetInt32());
        Assert.NotEmpty(invocation.GetProperty("toolExecutionNotifications").EnumerateArray());
    }

    [Fact]
    public async Task PathsOutsideCurrentDirectoryAreAbsolute()
    {
        using var temp = new TempDirectory();
        temp.Write(ConfigurationKeys.FileName, """{ "encoding": "utf-8-bom" }""");
        var path = temp.Write("A.sql", Source);
        var work = Directory.CreateDirectory(temp.Combine("Work")).FullName;

        var result = await CliRunner.RunAsync(work, "check", "../A.sql", "--format", "sarif");

        Assert.Equal(1, result.ExitCode);
        using var document = JsonDocument.Parse(result.Output);
        var run = document.RootElement.GetProperty("runs")[0];
        var location = run.GetProperty("results")[0].GetProperty("locations")[0].GetProperty("physicalLocation");
        var artifact = location.GetProperty("artifactLocation");
        Assert.False(artifact.TryGetProperty("uriBaseId", out _));
        Assert.Equal(new Uri(path).AbsoluteUri, artifact.GetProperty("uri").GetString());
        Assert.Equal(Path.GetFullPath(path), ResolvePath(run, location));
    }

    [Fact]
    public void AllCodesHaveDescriptors()
    {
        var codes = typeof(DiagnosticCodes).GetFields().Select(static x => (string)x.GetRawConstantValue()!).ToList();
        var diagnostics = codes.Select(static x => new Diagnostic(x, DiagnosticSeverity.Error, "Message.", null, null, null, null)).ToList();
        using var writer = new StringWriter();

        SarifReportWriter.Write(writer, new CliResult("check", [], diagnostics), Path.GetTempPath(), 2, "1.0.0");

        using var document = JsonDocument.Parse(writer.ToString());
        var descriptors = document.RootElement.GetProperty("runs")[0].GetProperty("tool").GetProperty("driver").GetProperty("notifications").EnumerateArray().ToList();
        Assert.Equal(codes.Order(StringComparer.Ordinal), descriptors.Select(static x => x.GetProperty("id").GetString()));
        Assert.All(descriptors, static x => Assert.NotEmpty(x.GetProperty("name").GetString()!));
        Assert.All(descriptors, static x => Assert.NotEmpty(x.GetProperty("shortDescription").GetProperty("text").GetString()!));
    }

    private static JsonElement WriteResult(FileResult file)
    {
        using var writer = new StringWriter();
        SarifReportWriter.Write(writer, new CliResult("check", [file], []), Path.GetTempPath(), 1, "1.0.0");
        using var document = JsonDocument.Parse(writer.ToString());
        return document.RootElement.GetProperty("runs")[0].GetProperty("results")[0].GetProperty("locations")[0].GetProperty("physicalLocation").Clone();
    }

    private static void AssertRegion(JsonElement physicalLocation, int line, int column)
    {
        var region = physicalLocation.GetProperty("region");
        Assert.Equal(line, region.GetProperty("startLine").GetInt32());
        Assert.Equal(column, region.GetProperty("startColumn").GetInt32());
    }

    private static string ResolvePath(JsonElement run, JsonElement physicalLocation)
    {
        var artifact = physicalLocation.GetProperty("artifactLocation");
        var uri = new Uri(artifact.GetProperty("uri").GetString()!, UriKind.RelativeOrAbsolute);
        if (artifact.TryGetProperty("uriBaseId", out var baseId))
        {
            var root = run.GetProperty("originalUriBaseIds").GetProperty(baseId.GetString()!).GetProperty("uri").GetString()!;
            uri = new Uri(new Uri(root), uri);
        }

        return uri.LocalPath;
    }
}
