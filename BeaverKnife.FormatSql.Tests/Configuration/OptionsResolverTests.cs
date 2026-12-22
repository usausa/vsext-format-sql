namespace BeaverKnife.FormatSql.Core.Configuration;

using BeaverKnife.FormatSql.Core.Diagnostics;
using BeaverKnife.FormatSql.Core.Options;

public sealed class OptionsResolverTests
{
    [Fact]
    public void DefaultsAreUsedWithoutSettings()
    {
        using var temp = new TempDirectory();

        var result = OptionsResolver.Resolve(temp.Combine("Query.sql"));

        Assert.Empty(result.Diagnostics);
        Assert.Equal(FormatterOptions.Default, result.Options);
        Assert.Null(result.ConfigurationPath);
        Assert.False(result.IsExcluded);
        Assert.All(result.Values, static x => Assert.Equal(OptionOrigin.Default, x.Origin));
        Assert.Equal(ConfigurationKeys.All.Append(ConfigurationKeys.Exclude), result.Values.Select(static x => x.Key));
    }

    [Fact]
    public void AllKeysAreApplied()
    {
        using var temp = new TempDirectory();
        temp.Write(ConfigurationKeys.FileName, """
            {
              "$schema": "https://example.com/format-sql.schema.json",
              "indentStyle": "tab",
              "indentSize": 2,
              "tabWidth": 8,
              "endOfLine": "lf",
              "encoding": "utf-8",
              "insertFinalNewline": true,
              "exclude": []
            }
            """);

        var result = OptionsResolver.Resolve(temp.Combine("Query.sql"));

        Assert.Empty(result.Diagnostics);
        var expected = new FormatterOptions
        {
            IndentStyle = IndentStyle.Tab,
            IndentSize = 2,
            TabWidth = 8,
            EndOfLine = EndOfLine.Lf,
            Encoding = FileEncoding.Utf8,
            InsertFinalNewline = true
        };
        Assert.Equal(expected, result.Options);
    }

    [Theory]
    [InlineData("\"lf\"", "\"utf-8\"", "true", EndOfLine.Lf, FileEncoding.Utf8, true)]
    [InlineData("\"crlf\"", "\"utf-8-bom\"", "false", EndOfLine.CrLf, FileEncoding.Utf8Bom, false)]
    [InlineData("null", "\"utf-16le\"", "null", null, FileEncoding.Utf16Le, null)]
    [InlineData("null", "\"utf-16be\"", "null", null, FileEncoding.Utf16Be, null)]
    [InlineData("null", "null", "null", null, null, null)]
    public void FileKeysAreApplied(string endOfLine, string encoding, string insertFinalNewline, EndOfLine? expectedEndOfLine, FileEncoding? expectedEncoding, bool? expectedInsertFinalNewline)
    {
        using var temp = new TempDirectory();
        temp.Write(ConfigurationKeys.FileName, $$"""{ "endOfLine": {{endOfLine}}, "encoding": {{encoding}}, "insertFinalNewline": {{insertFinalNewline}} }""");

        var result = OptionsResolver.Resolve(temp.Combine("Query.sql"));

        Assert.Empty(result.Diagnostics);
        Assert.Equal(FormatterOptions.Default with { EndOfLine = expectedEndOfLine, Encoding = expectedEncoding, InsertFinalNewline = expectedInsertFinalNewline }, result.Options);
    }

    [Fact]
    public void DefaultsAreShown()
    {
        using var temp = new TempDirectory();

        var result = OptionsResolver.Resolve(temp.Combine("Query.sql"));

        Assert.Equal(["space", "4", "4", "null", "null", "null", "[]"], result.Values.Select(static x => x.Value));
    }

    [Fact]
    public void NearestFileIsUsedWithoutMerging()
    {
        using var temp = new TempDirectory();
        temp.Write(ConfigurationKeys.FileName, """{ "indentStyle": "tab", "indentSize": 2 }""");
        var nearest = temp.Write("src/Views/" + ConfigurationKeys.FileName, """{ "endOfLine": "lf" }""");

        var result = OptionsResolver.Resolve(temp.Combine("src/Views/Sub/Query.sql"));

        Assert.Equal(Path.GetFullPath(nearest), result.ConfigurationPath);
        Assert.Equal(FormatterOptions.Default with { EndOfLine = EndOfLine.Lf }, result.Options);
    }

    [Fact]
    public void TabWidthDefaultsToIndentSize()
    {
        using var temp = new TempDirectory();
        temp.Write(ConfigurationKeys.FileName, """{ "indentSize": 3 }""");

        var result = OptionsResolver.Resolve(temp.Combine("Query.sql"));

        Assert.Equal(3, result.Options?.TabWidth);
    }

    [Fact]
    public void CommentsAndTrailingCommasAreAllowed()
    {
        using var temp = new TempDirectory();
        temp.WriteBytes(ConfigurationKeys.FileName, [0xEF, 0xBB, 0xBF, .. "{\n  // comment\n  \"indentSize\": 2,\n}\n"u8]);

        var result = OptionsResolver.Resolve(temp.Combine("Query.sql"));

        Assert.Empty(result.Diagnostics);
        Assert.Equal(2, result.Options?.IndentSize);
    }

    [Fact]
    public void OriginIsReported()
    {
        using var temp = new TempDirectory();
        var config = temp.Write(ConfigurationKeys.FileName, "{\n  \"indentSize\": 2,\n  \"indentStyle\": \"tab\"\n}\n");

        var result = OptionsResolver.Resolve(temp.Combine("Views/Query.sql"));

        var indentStyle = Assert.Single(result.Values, static x => x.Key == ConfigurationKeys.IndentStyle);
        Assert.Equal(new ResolvedValue(ConfigurationKeys.IndentStyle, "tab", OptionOrigin.File, config, 3), indentStyle);
    }

    [Theory]
    [InlineData(ConfigurationKeys.IndentStyle, "\"spaces\"")]
    [InlineData(ConfigurationKeys.IndentStyle, "\"Space\"")]
    [InlineData(ConfigurationKeys.IndentStyle, "null")]
    [InlineData(ConfigurationKeys.IndentSize, "0")]
    [InlineData(ConfigurationKeys.IndentSize, "1.5")]
    [InlineData(ConfigurationKeys.IndentSize, "2147483648")]
    [InlineData(ConfigurationKeys.IndentSize, "\"2\"")]
    [InlineData(ConfigurationKeys.IndentSize, "null")]
    [InlineData(ConfigurationKeys.TabWidth, "-1")]
    [InlineData(ConfigurationKeys.EndOfLine, "\"cr\"")]
    [InlineData(ConfigurationKeys.EndOfLine, "\"null\"")]
    [InlineData(ConfigurationKeys.EndOfLine, "true")]
    [InlineData(ConfigurationKeys.Encoding, "\"shift_jis\"")]
    [InlineData(ConfigurationKeys.Encoding, "\"UTF-8\"")]
    [InlineData(ConfigurationKeys.Encoding, "{}")]
    [InlineData(ConfigurationKeys.InsertFinalNewline, "\"true\"")]
    [InlineData(ConfigurationKeys.InsertFinalNewline, "1")]
    [InlineData(ConfigurationKeys.Exclude, "\"obj\"")]
    [InlineData(ConfigurationKeys.Exclude, "[1]")]
    [InlineData(ConfigurationKeys.Exclude, "[\"\"]")]
    [InlineData(ConfigurationKeys.Exclude, "null")]
    [InlineData(ConfigurationKeys.Schema, "1")]
    public void InvalidValueIsConfigurationError(string key, string value)
    {
        using var temp = new TempDirectory();
        var config = temp.Write(ConfigurationKeys.FileName, $"{{\n  // comment\n  \"{key}\": {value}\n}}\n");

        var result = OptionsResolver.Resolve(temp.Combine("Query.sql"));

        Assert.Null(result.Options);
        var diagnostic = Assert.Single(result.Diagnostics);
        Assert.Equal(DiagnosticCodes.InvalidConfiguration, diagnostic.Code);
        Assert.Equal(DiagnosticSeverity.Error, diagnostic.Severity);
        Assert.Null(diagnostic.Line);
        Assert.Equal(new DiagnosticLocation(config, 3, null), diagnostic.Location);
        Assert.StartsWith("Invalid value '", diagnostic.Message, StringComparison.Ordinal);
        Assert.EndsWith($"' for '{key}'.", diagnostic.Message, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("{\n  \"indent\": \"tab\"\n}", 2, "Unknown key 'indent'.")]
    [InlineData("{\n  \"IndentSize\": 2\n}", 2, "Unknown key 'IndentSize'.")]
    [InlineData("{\n  \"indentSize\": 2,\n  \"indentSize\": 3\n}", 3, "Duplicate key 'indentSize'.")]
    [InlineData("{\n  \"indentSize\": 2\n  \"tabWidth\": 3\n}", 3, "The configuration file is not valid JSON.")]
    [InlineData("[]", 1, "The configuration file must contain a JSON object.")]
    public void InvalidFileIsConfigurationError(string content, int line, string message)
    {
        using var temp = new TempDirectory();
        var config = temp.Write(ConfigurationKeys.FileName, content);

        var result = OptionsResolver.Resolve(temp.Combine("Query.sql"));

        Assert.Null(result.Options);
        var diagnostic = Assert.Single(result.Diagnostics);
        Assert.Equal(DiagnosticCodes.InvalidConfiguration, diagnostic.Code);
        Assert.Equal(new DiagnosticLocation(config, line, null), diagnostic.Location);
        Assert.Equal(message, diagnostic.Message);
    }

    [Fact]
    public void ContentAfterObjectIsConfigurationError()
    {
        using var temp = new TempDirectory();
        var config = temp.Write(ConfigurationKeys.FileName, "{}\n{}");

        var result = OptionsResolver.Resolve(temp.Combine("Query.sql"));

        Assert.Null(result.Options);
        var diagnostic = Assert.Single(result.Diagnostics);
        Assert.Equal(DiagnosticCodes.InvalidConfiguration, diagnostic.Code);
        Assert.Equal(new DiagnosticLocation(config, 2, null), diagnostic.Location);
    }

    [Fact]
    public void DiagnosticsAreOrderedByLine()
    {
        using var temp = new TempDirectory();
        temp.Write(ConfigurationKeys.FileName, "{\n  \"tabWidth\": 0,\n  \"indentStyle\": \"tabs\",\n  \"indent\": \"none\",\n  \"indentSize\": 0\n}\n");

        var result = OptionsResolver.Resolve(temp.Combine("Query.sql"));

        Assert.Null(result.Options);
        Assert.Equal([2, 3, 4, 5], result.Diagnostics.Select(static x => x.Location?.Line));
    }

    [Theory]
    [InlineData("Generated/Query.sql", true)]
    [InlineData("Views/Generated/Query.sql", true)]
    [InlineData("Views/Query.g.sql", true)]
    [InlineData("Legacy/Old/Query.sql", true)]
    [InlineData("Views/Legacy/Old/Query.sql", false)]
    [InlineData("Views/Query.sql", false)]
    public void ExcludeIsRelativeToConfigurationFile(string relativePath, bool excluded)
    {
        using var temp = new TempDirectory();
        temp.Write(ConfigurationKeys.FileName, """{ "exclude": [ "Generated", "**/*.g.sql", "Legacy/Old" ] }""");

        var result = OptionsResolver.Resolve(temp.Combine(relativePath));

        Assert.Equal(excluded, result.IsExcluded);
        Assert.Equal(["Generated", "**/*.g.sql", "Legacy/Old"], result.Exclude);
        var value = Assert.Single(result.Values, static x => x.Key == ConfigurationKeys.Exclude);
        Assert.Equal("[\"Generated\", \"**/*.g.sql\", \"Legacy/Old\"]", value.Value);
        Assert.Equal(result.Exclude, value.Items);
    }

    [Fact]
    public void ChangedSettingsAreReflected()
    {
        using var temp = new TempDirectory();
        temp.Write(ConfigurationKeys.FileName, """{ "indentSize": 2 }""");
        var file = temp.Combine("Query.sql");

        var first = OptionsResolver.Resolve(file);
        temp.Write(ConfigurationKeys.FileName, """{ "indentSize": 6 }""");
        var second = OptionsResolver.Resolve(file);

        Assert.Equal(2, first.Options?.IndentSize);
        Assert.Equal(6, second.Options?.IndentSize);
    }
}
