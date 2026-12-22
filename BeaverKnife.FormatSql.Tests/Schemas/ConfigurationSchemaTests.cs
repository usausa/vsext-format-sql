namespace BeaverKnife.FormatSql.Core.Schemas;

using System.Text.Json;

using BeaverKnife.FormatSql.Core.Configuration;
using BeaverKnife.FormatSql.Core.Diagnostics;

public sealed class ConfigurationSchemaTests
{
    [Theory]
    [InlineData("{}")]
    [InlineData("""{ "$schema": "./format-sql.schema.json", "indentSize": 2 }""")]
    [InlineData("""{ "indentStyle": "tab", "indentSize": 2, "tabWidth": 8, "exclude": [] }""")]
    [InlineData("""{ "indentStyle": "space", "indentSize": 2147483647, "tabWidth": 2147483647 }""")]
    [InlineData("""{ "exclude": [ "Generated", "**/*.g.sql" ] }""")]
    [InlineData("""{ "endOfLine": "lf", "encoding": "utf-8", "insertFinalNewline": true }""")]
    [InlineData("""{ "endOfLine": "crlf", "encoding": "utf-16be", "insertFinalNewline": false }""")]
    [InlineData("""{ "encoding": "utf-8-bom" }""")]
    [InlineData("""{ "encoding": "utf-16le" }""")]
    [InlineData("""{ "endOfLine": null, "encoding": null, "insertFinalNewline": null }""")]
    public void ValidExamplesAreAccepted(string json)
    {
        Assert.True(SchemaValidator.Create(SchemaValidator.Configuration).Validate(json).IsValid);
        Assert.Empty(Resolve(json));
    }

    [Theory]
    [InlineData("[]")]
    [InlineData("""{ "unknown": 1 }""")]
    [InlineData("""{ "$schema": 1 }""")]
    [InlineData("""{ "indentStyle": "Tab" }""")]
    [InlineData("""{ "indentStyle": null }""")]
    [InlineData("""{ "indentSize": 0 }""")]
    [InlineData("""{ "indentSize": "4" }""")]
    [InlineData("""{ "indentSize": 1.5 }""")]
    [InlineData("""{ "indentSize": 2147483648 }""")]
    [InlineData("""{ "tabWidth": 0 }""")]
    [InlineData("""{ "tabWidth": null }""")]
    [InlineData("""{ "tabWidth": 2147483648 }""")]
    [InlineData("""{ "endOfLine": "cr" }""")]
    [InlineData("""{ "endOfLine": "CRLF" }""")]
    [InlineData("""{ "endOfLine": "null" }""")]
    [InlineData("""{ "encoding": "utf8" }""")]
    [InlineData("""{ "encoding": "shift_jis" }""")]
    [InlineData("""{ "encoding": "utf-16" }""")]
    [InlineData("""{ "insertFinalNewline": "true" }""")]
    [InlineData("""{ "insertFinalNewline": 1 }""")]
    [InlineData("""{ "exclude": "Generated" }""")]
    [InlineData("""{ "exclude": null }""")]
    [InlineData("""{ "exclude": [ "" ] }""")]
    [InlineData("""{ "exclude": [ " " ] }""")]
    [InlineData("""{ "exclude": [ 1 ] }""")]
    public void InvalidExamplesAreRejected(string json)
    {
        Assert.False(SchemaValidator.Create(SchemaValidator.Configuration).Validate(json).IsValid);
        Assert.NotEmpty(Resolve(json));
    }

    [Fact]
    public void KeysFollowConfigurationKeys()
    {
        var keys = ConfigurationKeys.All.Append(ConfigurationKeys.Exclude).ToList();

        using var configuration = JsonDocument.Parse(SchemaValidator.Read(SchemaValidator.Configuration));
        var properties = configuration.RootElement.GetProperty("properties").EnumerateObject().Select(static x => x.Name);
        Assert.Equal(keys.Prepend(ConfigurationKeys.Schema), properties);

        using var configShow = JsonDocument.Parse(SchemaValidator.Read(SchemaValidator.ConfigShow));
        var values = configShow.RootElement.GetProperty("$defs").GetProperty("value").GetProperty("properties").GetProperty("key").GetProperty("enum").EnumerateArray().Select(static x => x.GetString());
        Assert.Equal(keys, values);
    }

    [Fact]
    public void DefaultsFollowOptions()
    {
        using var temp = new TempDirectory();
        using var configuration = JsonDocument.Parse(SchemaValidator.Read(SchemaValidator.Configuration));
        var properties = configuration.RootElement.GetProperty("properties");

        var values = OptionsResolver.Resolve(temp.Combine("Query.sql")).Values.Where(static x => x.Key != ConfigurationKeys.TabWidth);
        Assert.All(values, x => Assert.Equal(GetDefault(properties.GetProperty(x.Key)), x.Items ?? [x.Value]));
    }

    private static IEnumerable<string?> GetDefault(JsonElement property)
    {
        var value = property.GetProperty("default");
        return value.ValueKind switch
        {
            JsonValueKind.Array => value.EnumerateArray().Select(static x => x.GetString()),
            JsonValueKind.String => [value.GetString()],
            _ => [value.GetRawText()]
        };
    }

    private static IReadOnlyList<Diagnostic> Resolve(string json)
    {
        using var temp = new TempDirectory();
        temp.Write(ConfigurationKeys.FileName, json);
        return OptionsResolver.Resolve(temp.Combine("Query.sql")).Diagnostics;
    }
}
