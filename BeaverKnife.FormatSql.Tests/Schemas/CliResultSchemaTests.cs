namespace BeaverKnife.FormatSql.Core.Schemas;

using System.Text.Json.Nodes;

using BeaverKnife.FormatSql.Core.Cli;
using BeaverKnife.FormatSql.Core.Configuration;
using BeaverKnife.FormatSql.Core.Diagnostics;
using BeaverKnife.FormatSql.Core.Formatting;
using BeaverKnife.FormatSql.Core.Options;
using BeaverKnife.FormatSql.Tools.Files;
using BeaverKnife.FormatSql.Tools.Reports;

public sealed class CliResultSchemaTests
{
    private const string Source = "SELECT 1;\n";

    private static readonly byte[] Invalid = [0x82, 0xA0];

    [Theory]
    [InlineData("check", "--format", "json")]
    [InlineData("format", "--dry-run", "--format", "json")]
    [InlineData("format", "--write", "--format", "json")]
    [InlineData("check", "Generated/Query.sql", "--format", "json")]
    [InlineData("check", "Missing.sql", "--format", "json")]
    [InlineData("format", "--format", "json")]
    public async Task OutputMatchesSchema(params string[] args)
    {
        using var temp = CreateFiles();

        var result = await CliRunner.RunAsync(temp.Path, args);

        SchemaValidator.AssertValid(SchemaValidator.CliResult, result.Output);
    }

    [Theory]
    [InlineData("Query.sql")]
    [InlineData("Generated/Query.sql")]
    [InlineData("Invalid/Query.sql")]
    public async Task ConfigShowMatchesSchema(params string[] args)
    {
        using var temp = CreateFiles();

        var result = await CliRunner.RunAsync(temp.Path, ["config", "show", .. args, "--format", "json"]);

        SchemaValidator.AssertValid(SchemaValidator.ConfigShow, result.Output);
    }

    [Theory]
    [InlineData("summary", null)]
    [InlineData("command", "\"config\"")]
    [InlineData("files/0/status", "\"unchanged\"")]
    [InlineData("files/0/sourceTextHash", "\"sha256:0\"")]
    [InlineData("files/0/edits/0/offset", "-1")]
    [InlineData("files/0/sourceEncoding", null)]
    [InlineData("files/0/outputEncoding", "\"utf-16\"")]
    [InlineData("files/0/outputEncoding", "null")]
    [InlineData("files/1/outputEncoding", "\"utf-8\"")]
    [InlineData("files/1/diagnostics/0/code", "\"SQL100\"")]
    [InlineData("files/1/diagnostics/0/line", "0")]
    public void InvalidOutputIsRejected(string location, string? value)
    {
        var output = CreateOutput();
        var validator = SchemaValidator.Create(SchemaValidator.CliResult);
        Assert.True(validator.Validate(output).IsValid);

        Assert.False(validator.Validate(Modify(output, location, value)).IsValid);
    }

    [Theory]
    [InlineData("command", "\"check\"")]
    [InlineData("command", "\"config\"")]
    [InlineData("excluded", null)]
    [InlineData("values/0/value", "{}")]
    [InlineData("values/0/value", "[1]")]
    [InlineData("values/0/key", "\"unknown\"")]
    [InlineData("values/0/origin", "\"file\"")]
    [InlineData("values/0/path", "\"x\"")]
    [InlineData("values/1/line", "null")]
    public async Task InvalidConfigShowIsRejected(string location, string? value)
    {
        using var temp = CreateFiles();
        var result = await CliRunner.RunAsync(temp.Path, "config", "show", "Query.sql", "--format", "json");
        var validator = SchemaValidator.Create(SchemaValidator.ConfigShow);
        Assert.True(validator.Validate(result.Output).IsValid);

        Assert.False(validator.Validate(Modify(result.Output, location, value)).IsValid);
    }

    private static TempDirectory CreateFiles()
    {
        var temp = new TempDirectory();
        temp.Write(ConfigurationKeys.FileName, "{\n  \"indentSize\": 4,\n  \"encoding\": \"utf-8-bom\",\n  \"exclude\": [ \"Generated\" ]\n}\n");
        temp.Write("A.sql", Source);
        temp.WriteBytes("B.sql", Invalid);
        temp.WriteBytes("C.sql", SourceDocument.Encode(Source, FileEncoding.Utf8Bom));
        temp.Write("Generated/Query.sql", Source);
        temp.Write("Invalid/" + ConfigurationKeys.FileName, "{\n  \"indentSize\": 0\n}\n");
        temp.Write("Invalid/Query.sql", Source);
        return temp;
    }

    private static string CreateOutput()
    {
        var hash = SourceDocument.CreateTextHash(Source);
        var changed = new FileResult("A.sql", FileStatus.NeedsFormatting, hash, [], [new TextEdit(9, 1, "\r\n")]) { SourceEncoding = FileEncoding.Utf8, OutputEncoding = FileEncoding.Utf8 };
        var diagnostic = new Diagnostic(DiagnosticCodes.InvalidStructure, DiagnosticSeverity.Error, "Message.", 1, 1, 0, 1);
        var failed = new FileResult("B.sql", FileStatus.Error, hash, [diagnostic], []) { SourceEncoding = FileEncoding.Utf8 };
        using var writer = new StringWriter();
        JsonReportWriter.Write(writer, new CliResult("check", [changed, failed], []), "1.0.0");
        return writer.ToString();
    }

    private static string Modify(string json, string location, string? value)
    {
        var root = JsonNode.Parse(json)!;
        var segments = location.Split('/');
        var parent = segments[..^1].Aggregate(root, static (node, segment) => Int32.TryParse(segment, out var index) ? node[index]! : node[segment]!);
        var name = segments[^1];
        if (value is null)
        {
            parent.AsObject().Remove(name);
        }
        else
        {
            parent[name] = JsonNode.Parse(value);
        }

        return root.ToJsonString();
    }
}
