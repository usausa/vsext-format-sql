namespace BeaverKnife.FormatSql.Core.Cli;

using System.Text;
using System.Text.Json;

using BeaverKnife.FormatSql.Core.Configuration;
using BeaverKnife.FormatSql.Core.Files;
using BeaverKnife.FormatSql.Core.Options;

public sealed class CliApplicationTests
{
    private const string Source = "SELECT 1;\n";

    private const string EncodingConfiguration = """{ "encoding": "utf-8-bom" }""";

    private const string InvalidConfigurationPath = "Sub/" + ConfigurationKeys.FileName;

    private static readonly byte[] Invalid = [0x82, 0xA0];

    [Fact]
    public async Task CheckReturnsZeroWhenFormatted()
    {
        using var temp = new TempDirectory();
        temp.Write("Query.sql", Source);

        var result = await CliRunner.RunAsync(temp.Path, "check", ".");

        Assert.Equal(0, result.ExitCode);
        Assert.Contains("1 files: 1 unchanged", result.Output, StringComparison.Ordinal);
    }

    [Fact]
    public async Task CheckReturnsOneWhenFormattingIsNeeded()
    {
        using var temp = new TempDirectory();
        temp.Write(ConfigurationKeys.FileName, EncodingConfiguration);
        var path = temp.Write("Query.sql", Source);

        var result = await CliRunner.RunAsync(temp.Path, "check");

        Assert.Equal(1, result.ExitCode);
        Assert.Contains("Query.sql: needs formatting", result.Output, StringComparison.Ordinal);
        Assert.Equal(Encoding.UTF8.GetBytes(Source), await File.ReadAllBytesAsync(path, TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task DryRunDoesNotWrite()
    {
        using var temp = new TempDirectory();
        temp.Write(ConfigurationKeys.FileName, EncodingConfiguration);
        var path = temp.Write("Query.sql", Source);

        var result = await CliRunner.RunAsync(temp.Path, "format", "--dry-run");

        Assert.Equal(0, result.ExitCode);
        Assert.Contains("Query.sql: needs formatting", result.Output, StringComparison.Ordinal);
        Assert.Equal(Encoding.UTF8.GetBytes(Source), await File.ReadAllBytesAsync(path, TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task WriteFormatsFiles()
    {
        using var temp = new TempDirectory();
        temp.Write(ConfigurationKeys.FileName, EncodingConfiguration);
        var path = temp.Write("Query.sql", Source);

        var result = await CliRunner.RunAsync(temp.Path, "format", "--write");

        Assert.Equal(0, result.ExitCode);
        Assert.Contains("Query.sql: formatted", result.Output, StringComparison.Ordinal);
        Assert.Equal(SourceDocument.Encode(Source, FileEncoding.Utf8Bom), await File.ReadAllBytesAsync(path, TestContext.Current.CancellationToken));
        Assert.Equal(0, (await CliRunner.RunAsync(temp.Path, "check")).ExitCode);
    }

    [Fact]
    public async Task UnformattedFileIsFormatted()
    {
        using var temp = new TempDirectory();
        temp.Write(ConfigurationKeys.FileName, """{ "letterCase": { "keywords": "lower" } }""");
        var path = temp.Write("Query.sql", "SELECT  1;\n");

        var check = await CliRunner.RunAsync(temp.Path, "check");
        var diff = await CliRunner.RunAsync(temp.Path, "format", "--dry-run", "--format", "diff");

        Assert.Equal(1, check.ExitCode);
        Assert.Contains("Query.sql: needs formatting", check.Output, StringComparison.Ordinal);
        Assert.Equal(0, diff.ExitCode);
        Assert.Contains("-SELECT  1;", diff.Output, StringComparison.Ordinal);
        Assert.Contains("+select 1;", diff.Output, StringComparison.Ordinal);
        Assert.Equal("SELECT  1;\n", await File.ReadAllTextAsync(path, TestContext.Current.CancellationToken));

        Assert.Equal(0, (await CliRunner.RunAsync(temp.Path, "format", "--write")).ExitCode);
        Assert.Equal("select 1;\n", await File.ReadAllTextAsync(path, TestContext.Current.CancellationToken));
        Assert.Equal(0, (await CliRunner.RunAsync(temp.Path, "check")).ExitCode);
    }

    [Fact]
    public async Task WritePreservesByteOrderMarkAndLineBreaks()
    {
        using var temp = new TempDirectory();
        var path = temp.WriteBytes("Query.sql", SourceDocument.Encode("select 1;\r\nselect 2;\n", FileEncoding.Utf8Bom));

        var result = await CliRunner.RunAsync(temp.Path, "format", "--write");

        Assert.Equal(0, result.ExitCode);
        Assert.Equal(SourceDocument.Encode("SELECT 1;\r\nSELECT 2;\n", FileEncoding.Utf8Bom), await File.ReadAllBytesAsync(path, TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task WriteContinuesAfterFailure()
    {
        using var temp = new TempDirectory();
        temp.Write(ConfigurationKeys.FileName, EncodingConfiguration);
        var invalid = temp.WriteBytes("A.sql", Invalid);
        var valid = temp.Write("B.sql", Source);

        var result = await CliRunner.RunAsync(temp.Path, "format", "--write");

        Assert.Equal(2, result.ExitCode);
        Assert.Contains("A.sql: error SQLFORMAT103", result.Output, StringComparison.Ordinal);
        Assert.Equal(Invalid, await File.ReadAllBytesAsync(invalid, TestContext.Current.CancellationToken));
        Assert.Equal(SourceDocument.Encode(Source, FileEncoding.Utf8Bom), await File.ReadAllBytesAsync(valid, TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task UnreadableSqlIsReportedWithPosition()
    {
        using var temp = new TempDirectory();
        temp.Write("Query.sql", "SELECT 1;\r\nSELECT 'a\r\n");

        var result = await CliRunner.RunAsync(temp.Path, "check");

        Assert.Equal(2, result.ExitCode);
        Assert.Contains("Query.sql(2,8): error SQLFORMAT100: The string is not closed.", result.Output, StringComparison.Ordinal);
    }

    [Fact]
    public async Task ErrorTakesPriorityOverDifferences()
    {
        using var temp = new TempDirectory();
        temp.Write(ConfigurationKeys.FileName, EncodingConfiguration);
        temp.WriteBytes("A.sql", Invalid);
        temp.Write("B.sql", Source);

        var result = await CliRunner.RunAsync(temp.Path, "check");

        Assert.Equal(2, result.ExitCode);
        Assert.Contains("2 files: 0 unchanged, 1 need formatting, 0 formatted, 1 errors", result.Output, StringComparison.Ordinal);
    }

    [Fact]
    public async Task JsonReportsFiles()
    {
        using var temp = new TempDirectory();
        temp.Write(ConfigurationKeys.FileName, EncodingConfiguration);
        temp.Write("Views/Query.sql", Source);

        var result = await CliRunner.RunAsync(temp.Path, "check", "--format", "json");

        Assert.Equal(1, result.ExitCode);
        using var document = JsonDocument.Parse(result.Output);
        var root = document.RootElement;
        Assert.Equal(1, root.GetProperty("schemaVersion").GetInt32());
        Assert.Equal("check", root.GetProperty("command").GetString());
        var file = root.GetProperty("files")[0];
        Assert.Equal("Views/Query.sql", file.GetProperty("path").GetString());
        Assert.Equal("needs_formatting", file.GetProperty("status").GetString());
        Assert.Equal(SourceDocument.CreateTextHash(Source), file.GetProperty("sourceTextHash").GetString());
        Assert.Equal(1, root.GetProperty("summary").GetProperty("needsFormatting").GetInt32());
        Assert.Empty(result.Error);
    }

    [Fact]
    public async Task JsonReportsFileDiagnostics()
    {
        using var temp = new TempDirectory();
        temp.WriteBytes("Query.sql", Invalid);

        var result = await CliRunner.RunAsync(temp.Path, "check", "--format", "json");

        Assert.Equal(2, result.ExitCode);
        using var document = JsonDocument.Parse(result.Output);
        var file = document.RootElement.GetProperty("files")[0];
        Assert.Equal("error", file.GetProperty("status").GetString());
        Assert.Equal("SQLFORMAT103", file.GetProperty("diagnostics")[0].GetProperty("code").GetString());
        Assert.Equal(0, file.GetProperty("edits").GetArrayLength());
    }

    [Fact]
    public async Task StdinIsChecked()
    {
        using var temp = new TempDirectory();
        temp.Write(ConfigurationKeys.FileName, EncodingConfiguration);

        var result = await CliRunner.RunAsync(temp.Path, Encoding.UTF8.GetBytes(Source), TestContext.Current.CancellationToken, "check", "-", "--stdin-filename", "Views/Query.sql");

        Assert.Equal(1, result.ExitCode);
        Assert.Contains("Views/Query.sql: needs formatting", result.Output, StringComparison.Ordinal);
        Assert.False(File.Exists(temp.Combine("Views/Query.sql")));
    }

    [Fact]
    public async Task LargeStdinIsDecoded()
    {
        using var temp = new TempDirectory();
        var text = string.Concat(Enumerable.Repeat("SELECT N'\U0001F600\u3042';\n", 4000));
        byte[] bytes = [0xFF, 0xFE, .. Encoding.Unicode.GetBytes(text)];

        var result = await CliRunner.RunAsync(temp.Path, bytes, TestContext.Current.CancellationToken, "check", "-", "--stdin-filename", "Query.sql", "--format", "json");

        Assert.Equal(0, result.ExitCode);
        using var document = JsonDocument.Parse(result.Output);
        var file = document.RootElement.GetProperty("files")[0];
        Assert.Equal("unchanged", file.GetProperty("status").GetString());
        Assert.Equal(SourceDocument.CreateTextHash(text), file.GetProperty("sourceTextHash").GetString());
    }

    [Fact]
    public async Task StdoutWritesFormattedText()
    {
        using var temp = new TempDirectory();
        temp.Write(ConfigurationKeys.FileName, EncodingConfiguration);

        var result = await CliRunner.RunAsync(temp.Path, Encoding.UTF8.GetBytes(Source), TestContext.Current.CancellationToken, "format", "-", "--stdin-filename", "Views/Query.sql", "--stdout");

        Assert.Equal(0, result.ExitCode);
        Assert.Equal(SourceDocument.Encode(Source, FileEncoding.Utf8Bom), result.Content.ToArray());
        Assert.Empty(result.Output);
        Assert.Empty(result.Error);
        Assert.False(File.Exists(temp.Combine("Views/Query.sql")));
    }

    [Fact]
    public async Task StdoutWritesFormattedSql()
    {
        using var temp = new TempDirectory();

        var result = await CliRunner.RunAsync(temp.Path, "select  1;\n"u8.ToArray(), TestContext.Current.CancellationToken, "format", "-", "--stdin-filename", "Query.sql", "--stdout");

        Assert.Equal(0, result.ExitCode);
        Assert.Equal("SELECT 1;\n", Encoding.UTF8.GetString(result.Content.Span));
    }

    [Theory]
    [InlineData(FileEncoding.Utf8)]
    [InlineData(FileEncoding.Utf8Bom)]
    [InlineData(FileEncoding.Utf16Le)]
    [InlineData(FileEncoding.Utf16Be)]
    public async Task StdoutWritesUnchangedText(FileEncoding encoding)
    {
        using var temp = new TempDirectory();
        var input = SourceDocument.Encode(Source, encoding);

        var result = await CliRunner.RunAsync(temp.Path, input, TestContext.Current.CancellationToken, "format", "-", "--stdin-filename", "Query.sql", "--stdout");

        Assert.Equal(0, result.ExitCode);
        Assert.Equal(input, result.Content.ToArray());
        Assert.Empty(result.Error);
    }

    [Fact]
    public async Task StdoutWritesInputOfExcludedFile()
    {
        using var temp = new TempDirectory();
        temp.Write(ConfigurationKeys.FileName, """{ "encoding": "utf-8-bom", "exclude": [ "Generated" ] }""");
        var input = Encoding.UTF8.GetBytes(Source);

        var result = await CliRunner.RunAsync(temp.Path, input, TestContext.Current.CancellationToken, "format", "-", "--stdin-filename", "Generated/Query.sql", "--stdout");

        Assert.Equal(0, result.ExitCode);
        Assert.Equal(input, result.Content.ToArray());
        Assert.Contains("warning SQLFORMAT401: The file is excluded by .format-sql.json.", result.Error, StringComparison.Ordinal);
    }

    [Fact]
    public async Task StdoutWritesNothingOnError()
    {
        using var temp = new TempDirectory();

        var result = await CliRunner.RunAsync(temp.Path, Invalid, TestContext.Current.CancellationToken, "format", "-", "--stdin-filename", "Query.sql", "--stdout");

        Assert.Equal(2, result.ExitCode);
        Assert.True(result.Content.IsEmpty);
        Assert.Empty(result.Output);
        Assert.Contains("Query.sql: error SQLFORMAT103", result.Error, StringComparison.Ordinal);
    }

    [Fact]
    public async Task StdoutWritesNothingOnConfigurationError()
    {
        using var temp = new TempDirectory();
        temp.Write(ConfigurationKeys.FileName, """{ "indentSize": "zero" }""");

        var result = await CliRunner.RunAsync(temp.Path, Encoding.UTF8.GetBytes(Source), TestContext.Current.CancellationToken, "format", "-", "--stdin-filename", "Query.sql", "--stdout");

        Assert.Equal(2, result.ExitCode);
        Assert.True(result.Content.IsEmpty);
        Assert.Contains("SQLFORMAT200", result.Error, StringComparison.Ordinal);
    }

    [Fact]
    public async Task StdoutWritesNothingWhenCanceled()
    {
        using var temp = new TempDirectory();
        using var cancellation = new CancellationTokenSource();
        await cancellation.CancelAsync();

        var result = await CliRunner.RunAsync(temp.Path, Encoding.UTF8.GetBytes(Source), cancellation.Token, "format", "-", "--stdin-filename", "Query.sql", "--stdout");

        Assert.Equal(130, result.ExitCode);
        Assert.True(result.Content.IsEmpty);
    }

    [Fact]
    public async Task NoTargetIsError()
    {
        using var temp = new TempDirectory();
        temp.Write("Readme.txt", "text");

        var result = await CliRunner.RunAsync(temp.Path, "check");

        Assert.Equal(2, result.ExitCode);
        Assert.Contains("SQLFORMAT401", result.Output, StringComparison.Ordinal);
    }

    [Fact]
    public async Task MissingPathIsError()
    {
        using var temp = new TempDirectory();
        temp.Write("Query.sql", Source);

        var result = await CliRunner.RunAsync(temp.Path, "check", "Query.sql", "Missing.sql");

        Assert.Equal(2, result.ExitCode);
        Assert.Contains("Missing.sql: error SQLFORMAT401", result.Output, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("format")]
    [InlineData("format --dry-run --write")]
    [InlineData("check --write")]
    [InlineData("check --format diff")]
    [InlineData("format --write --format diff")]
    [InlineData("format --dry-run --format sarif")]
    [InlineData("config show Query.sql --format diff")]
    [InlineData("config show Query.sql --format sarif")]
    [InlineData("check -")]
    [InlineData("check - Query.sql --stdin-filename Query.sql")]
    [InlineData("format - --write --stdin-filename Query.sql")]
    [InlineData("check Query.sql --stdin-filename Query.sql")]
    [InlineData("format --stdout")]
    [InlineData("format - --stdout")]
    [InlineData("format - --stdout --dry-run --stdin-filename Query.sql")]
    [InlineData("format - --stdout --format text --stdin-filename Query.sql")]
    [InlineData("check - --stdout --stdin-filename Query.sql")]
    [InlineData("check --format xml")]
    [InlineData("check --unknown")]
    [InlineData("unknown")]
    public async Task InvalidArgumentsReturnTwo(string arguments)
    {
        using var temp = new TempDirectory();
        temp.Write(ConfigurationKeys.FileName, EncodingConfiguration);
        var path = temp.Write("Query.sql", Source);

        var result = await CliRunner.RunAsync(temp.Path, arguments.Split(' '));

        Assert.Equal(2, result.ExitCode);
        Assert.Contains("SQLFORMAT400", result.Error, StringComparison.Ordinal);
        Assert.Equal(Encoding.UTF8.GetBytes(Source), await File.ReadAllBytesAsync(path, TestContext.Current.CancellationToken));
    }

    [Theory]
    [InlineData("format", "format --format json")]
    [InlineData("config show", "config show --format json")]
    public async Task InvalidArgumentsAreReportedAsJson(string command, string arguments)
    {
        using var temp = new TempDirectory();

        var result = await CliRunner.RunAsync(temp.Path, arguments.Split(' '));

        Assert.Equal(2, result.ExitCode);
        using var document = JsonDocument.Parse(result.Output);
        Assert.Equal(command, document.RootElement.GetProperty("command").GetString());
        Assert.Equal("SQLFORMAT400", document.RootElement.GetProperty("diagnostics")[0].GetProperty("code").GetString());
        Assert.Empty(result.Error);
    }

    [Fact]
    public async Task CancellationReturns130()
    {
        using var temp = new TempDirectory();
        temp.Write(ConfigurationKeys.FileName, EncodingConfiguration);
        var path = temp.Write("Query.sql", Source);
        using var cancellation = new CancellationTokenSource();
        await cancellation.CancelAsync();

        var result = await CliRunner.RunAsync(temp.Path, [], cancellation.Token, "format", "--write");

        Assert.Equal(130, result.ExitCode);
        Assert.Equal(Encoding.UTF8.GetBytes(Source), await File.ReadAllBytesAsync(path, TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task CancellationStopsWaitingForStandardInput()
    {
        using var temp = new TempDirectory();
        using var cancellation = new CancellationTokenSource();
        var started = new TaskCompletionSource();
        var closed = new TaskCompletionSource();
        var task = CliRunner.RunAsync(
            temp.Path,
            () =>
            {
                started.SetResult();
                closed.Task.Wait(CancellationToken.None);
                return [];
            },
            cancellation.Token,
            "check",
            "-",
            "--stdin-filename",
            "Query.sql");
        await started.Task.WaitAsync(TestContext.Current.CancellationToken).ConfigureAwait(true);

        await cancellation.CancelAsync();
        var completed = await Task.WhenAny(task, Task.Delay(TimeSpan.FromSeconds(10), TestContext.Current.CancellationToken)).ConfigureAwait(true);
        closed.SetResult();

        Assert.Same(task, completed);
        Assert.Equal(130, (await task.ConfigureAwait(true)).ExitCode);
    }

    [Fact]
    public async Task UnexpectedExceptionIsInternalError()
    {
        using var temp = new TempDirectory();

        var result = await CliRunner.RunAsync(temp.Path, static () => throw new InvalidOperationException("Failed to read."), TestContext.Current.CancellationToken, "check", "-", "--stdin-filename", "Query.sql");

        Assert.Equal(2, result.ExitCode);
        Assert.Empty(result.Output);
        Assert.StartsWith("error SQLFORMAT900: System.InvalidOperationException: Failed to read.", result.Error, StringComparison.Ordinal);
    }

    [Fact]
    public async Task ExcludedFilesAreSkipped()
    {
        using var temp = new TempDirectory();
        temp.Write(ConfigurationKeys.FileName, """{ "encoding": "utf-8-bom", "exclude": [ "Generated" ] }""");
        temp.WriteBytes("Query.sql", SourceDocument.Encode(Source, FileEncoding.Utf8Bom));
        var excluded = temp.Write("Generated/Query.sql", Source);

        var result = await CliRunner.RunAsync(temp.Path, "format", "--write");

        Assert.Equal(0, result.ExitCode);
        Assert.Contains("1 files: 1 unchanged", result.Output, StringComparison.Ordinal);
        Assert.DoesNotContain("warning", result.Output, StringComparison.Ordinal);
        Assert.Equal(Encoding.UTF8.GetBytes(Source), await File.ReadAllBytesAsync(excluded, TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task ExcludedExplicitFileIsReported()
    {
        using var temp = new TempDirectory();
        temp.Write(ConfigurationKeys.FileName, """{ "exclude": [ "Generated" ] }""");
        temp.Write("Generated/Query.sql", Source);

        var result = await CliRunner.RunAsync(temp.Path, "check", "Generated/Query.sql");

        Assert.Equal(0, result.ExitCode);
        Assert.Contains("warning SQLFORMAT401: The file is excluded by .format-sql.json.", result.Output, StringComparison.Ordinal);
        Assert.DoesNotContain("No target files.", result.Output, StringComparison.Ordinal);
    }

    [Fact]
    public async Task ExcludedExplicitFileIsReportedWithExcludeOption()
    {
        using var temp = new TempDirectory();
        temp.Write("Query.sql", Source);

        var result = await CliRunner.RunAsync(temp.Path, "check", "Query.sql", "--exclude", "*.sql");

        Assert.Equal(0, result.ExitCode);
        Assert.Contains("warning SQLFORMAT401: The file is excluded by --exclude.", result.Output, StringComparison.Ordinal);
    }

    [Fact]
    public async Task ExcludedStandardInputIsReported()
    {
        using var temp = new TempDirectory();
        temp.Write(ConfigurationKeys.FileName, """{ "exclude": [ "Generated" ] }""");

        var result = await CliRunner.RunAsync(temp.Path, Encoding.UTF8.GetBytes(Source), TestContext.Current.CancellationToken, "check", "-", "--stdin-filename", "Generated/Query.sql");

        Assert.Equal(0, result.ExitCode);
        Assert.Contains("warning SQLFORMAT401: The file is excluded by .format-sql.json.", result.Output, StringComparison.Ordinal);
    }

    [Fact]
    public async Task ExcludedFileDoesNotHideMissingPath()
    {
        using var temp = new TempDirectory();
        temp.Write(ConfigurationKeys.FileName, """{ "exclude": [ "Generated" ] }""");
        temp.Write("Generated/Query.sql", Source);

        var result = await CliRunner.RunAsync(temp.Path, "check", "Generated/Query.sql", "Missing.sql");

        Assert.Equal(2, result.ExitCode);
    }

    [Fact]
    public async Task ConfigShowReportsOrigins()
    {
        using var temp = new TempDirectory();
        temp.Write(ConfigurationKeys.FileName, "{\n  \"indentSize\": 2,\n  \"insertFinalNewline\": true,\n  \"exclude\": [ \"Generated\" ]\n}\n");

        var result = await CliRunner.RunAsync(temp.Path, "config", "show", "Generated/Query.sql", "--format", "json");

        Assert.Equal(0, result.ExitCode);
        using var document = JsonDocument.Parse(result.Output);
        Assert.Equal("config show", document.RootElement.GetProperty("command").GetString());
        Assert.Equal(ConfigurationKeys.FileName, document.RootElement.GetProperty("configurationPath").GetString());
        Assert.True(document.RootElement.GetProperty("excluded").GetBoolean());
        var values = document.RootElement.GetProperty("values").EnumerateArray().ToDictionary(static x => x.GetProperty("key").GetString()!);
        Assert.Equal("file", values[ConfigurationKeys.IndentSize].GetProperty("origin").GetString());
        Assert.Equal(ConfigurationKeys.FileName, values[ConfigurationKeys.IndentSize].GetProperty("path").GetString());
        Assert.Equal(2, values[ConfigurationKeys.IndentSize].GetProperty("line").GetInt32());
        Assert.Equal(2, values[ConfigurationKeys.IndentSize].GetProperty("value").GetInt32());
        Assert.True(values[ConfigurationKeys.InsertFinalNewline].GetProperty("value").GetBoolean());
        Assert.Equal(["Generated"], values[ConfigurationKeys.Exclude].GetProperty("value").EnumerateArray().Select(static x => x.GetString()));
        Assert.Equal("space", values[ConfigurationKeys.IndentStyle].GetProperty("value").GetString());
        Assert.Equal("default", values[ConfigurationKeys.IndentStyle].GetProperty("origin").GetString());
        Assert.Equal(JsonValueKind.Null, values[ConfigurationKeys.EndOfLine].GetProperty("value").ValueKind);
    }

    [Fact]
    public async Task ConfigShowReportsInvalidConfiguration()
    {
        using var temp = new TempDirectory();
        temp.Write(ConfigurationKeys.FileName, """{ "indentSize": "zero" }""");

        var result = await CliRunner.RunAsync(temp.Path, "config", "show", "Query.sql");

        Assert.Equal(2, result.ExitCode);
        Assert.Contains("SQLFORMAT200", result.Output, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("check")]
    [InlineData("format --write")]
    [InlineData("format --dry-run --format diff")]
    public async Task ConfigurationErrorIsReportedOnceWithDisplayPath(string arguments)
    {
        using var temp = new TempDirectory();
        WriteInvalidConfiguration(temp);

        var result = await CliRunner.RunAsync(temp.Path, arguments.Split(' '));

        Assert.Equal(2, result.ExitCode);
        var lines = (result.Output + result.Error).ReplaceLineEndings("\n").Split('\n');
        var line = Assert.Single(lines, static x => x.Contains("SQLFORMAT200", StringComparison.Ordinal));
        Assert.StartsWith(InvalidConfigurationPath + "(2): error SQLFORMAT200: ", line, StringComparison.Ordinal);
    }

    [Fact]
    public async Task JsonReportsConfigurationErrorWithDisplayPath()
    {
        using var temp = new TempDirectory();
        WriteInvalidConfiguration(temp);

        var result = await CliRunner.RunAsync(temp.Path, "check", "--format", "json");

        Assert.Equal(2, result.ExitCode);
        using var document = JsonDocument.Parse(result.Output);
        var files = document.RootElement.GetProperty("files").EnumerateArray().ToList();
        Assert.Equal(2, files.Count);
        Assert.All(files, static x => Assert.Equal(InvalidConfigurationPath, x.GetProperty("diagnostics")[0].GetProperty("location").GetProperty("path").GetString()));
    }

    [Fact]
    public async Task ConfigShowReportsConfigurationErrorWithDisplayPath()
    {
        using var temp = new TempDirectory();
        WriteInvalidConfiguration(temp);

        var text = await CliRunner.RunAsync(temp.Path, "config", "show", "Sub/A.sql");
        var json = await CliRunner.RunAsync(temp.Path, "config", "show", "Sub/A.sql", "--format", "json");

        Assert.Equal(2, text.ExitCode);
        Assert.Contains(InvalidConfigurationPath + "(2): error SQLFORMAT200: ", text.Output, StringComparison.Ordinal);
        Assert.Equal(2, json.ExitCode);
        using var document = JsonDocument.Parse(json.Output);
        Assert.Equal(InvalidConfigurationPath, document.RootElement.GetProperty("diagnostics")[0].GetProperty("location").GetProperty("path").GetString());
    }

    [Fact]
    public async Task VersionIsPrinted()
    {
        using var temp = new TempDirectory();

        var result = await CliRunner.RunAsync(temp.Path, "--version");

        Assert.Equal(0, result.ExitCode);
        Assert.Matches(@"^\d+\.\d+\.\d+\s*$", result.Output);
    }

    private static void WriteInvalidConfiguration(TempDirectory temp)
    {
        temp.Write(InvalidConfigurationPath, "{\n  \"indentSize\": \"zero\"\n}\n");
        temp.Write("Sub/A.sql", Source);
        temp.Write("Sub/B.sql", Source);
    }
}
