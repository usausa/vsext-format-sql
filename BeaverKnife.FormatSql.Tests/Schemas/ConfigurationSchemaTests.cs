namespace BeaverKnife.FormatSql.Core.Schemas;

using System.Text.Json;

using BeaverKnife.FormatSql.Core.Configuration;
using BeaverKnife.FormatSql.Core.Diagnostics;

public sealed class ConfigurationSchemaTests
{
    private static readonly string[] Values =
    [
        "\"preserve\"", "\"always\"", "\"ifWritten\"", "\"ifMultipleWhen\"", "\"ifMultiline\"", "\"ifLong\"", "\"never\"", "\"sameLine\"", "\"nextLine\"", "\"upper\"", "\"lower\"", "\"leading\"", "\"trailing\"", "\"outer\"", "\"inner\"",
        "\"space\"", "\"tab\"", "\"lf\"", "\"crlf\"", "\"utf-8\"", "\"utf-8-bom\"", "\"utf-16le\"", "\"utf-16be\"", "\"Always\"", "\"true\"", "\"1\"", "\"null\"", "\"\"",
        "true", "false", "null", "-1", "0", "1", "1.5", "100", "101", "2147483647", "2147483648", "[]", "[ \"always\" ]", "[ 1 ]", "{}",
        "[ \"\" ]", "[ \" \" ]", "[ \"a b\" ]", "[ \"a \" ]", "[ \"a.b\" ]", "[ \"1a\" ]", "[ \"$a\" ]", "[ \"#a\" ]", "[ \"@a\" ]", "[ \"a-b\" ]", "[ \"[a]\" ]", "[ \"a\", \"b,\" ]",
        "[ \"_\" ]", "[ \"Z9_$#@\" ]", "[ \"\u540d\u524d\" ]", "[ \"a\u3000\" ]", "[ \"a\", \"A\" ]"
    ];

    public static TheoryData<string> Keys => new(ConfigurationKeys.All);

    [Theory]
    [InlineData("{}")]
    [InlineData("""{ "$schema": "./format-sql.schema.json", "indentSize": 2 }""")]
    [InlineData("""{ "indentStyle": "tab", "indentSize": 2, "tabWidth": 8, "exclude": [] }""")]
    [InlineData("""{ "indentStyle": "space", "indentSize": 100, "tabWidth": 100 }""")]
    [InlineData("""{ "exclude": [ "Generated", "**/*.g.sql" ] }""")]
    [InlineData("""{ "letterCase": { "keywords": "lower", "functions": "upper", "dataTypes": "lower", "identifiers": "preserve" } }""")]
    [InlineData("""{ "letterCase": { "extraKeywords": [ "TRUE", "FALSE" ], "ignoredKeywords": [ "output" ] } }""")]
    [InlineData("""{ "letterCase": { "extraKeywords": [], "ignoredKeywords": [] } }""")]
    [InlineData("""{ "endOfLine": "lf", "encoding": "utf-8", "insertFinalNewline": true }""")]
    [InlineData("""{ "endOfLine": "crlf", "encoding": "utf-16be", "insertFinalNewline": false }""")]
    [InlineData("""{ "encoding": "utf-8-bom" }""")]
    [InlineData("""{ "encoding": "utf-16le" }""")]
    [InlineData("""{ "insert": {}, "joins": {} }""")]
    [InlineData("""{ "endOfLine": null, "encoding": null, "insertFinalNewline": null }""")]
    public void ValidExamplesAreAccepted(string json)
    {
        Assert.True(SchemaValidator.Create(SchemaValidator.Configuration).Validate(json).IsValid);
        Assert.Empty(Resolve(json));
    }

    [Theory]
    [InlineData("[]")]
    [InlineData("""{ "unknown": 1 }""")]
    [InlineData("""{ "unknown": {} }""")]
    [InlineData("""{ "insert": null }""")]
    [InlineData("""{ "insert": "always" }""")]
    [InlineData("""{ "insert": { "unknown": 1 } }""")]
    [InlineData("""{ "insert": { "indentSize": 2 } }""")]
    [InlineData("""{ "insert.maxLineLength": 1 }""")]
    [InlineData("""{ "maxInsertLineLength": 1 }""")]
    [InlineData("""{ "$schema": 1 }""")]
    [InlineData("""{ "indentStyle": "Tab" }""")]
    [InlineData("""{ "indentStyle": null }""")]
    [InlineData("""{ "indentSize": 0 }""")]
    [InlineData("""{ "indentSize": "4" }""")]
    [InlineData("""{ "indentSize": 1.5 }""")]
    [InlineData("""{ "indentSize": 101 }""")]
    [InlineData("""{ "tabWidth": 0 }""")]
    [InlineData("""{ "tabWidth": null }""")]
    [InlineData("""{ "tabWidth": 101 }""")]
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
    [InlineData("""{ "letterCase": { "functions": "UPPER" } }""")]
    [InlineData("""{ "letterCase": { "dataTypes": null } }""")]
    [InlineData("""{ "letterCase": { "identifiers": true } }""")]
    [InlineData("""{ "letterCase": { "extraKeywords": "FALSE" } }""")]
    [InlineData("""{ "letterCase": { "extraKeywords": [ "GROUP BY" ] } }""")]
    [InlineData("""{ "letterCase": { "ignoredKeywords": null } }""")]
    [InlineData("""{ "letterCase": { "ignoredKeywords": [ "" ] } }""")]
    public void InvalidExamplesAreRejected(string json)
    {
        Assert.False(SchemaValidator.Create(SchemaValidator.Configuration).Validate(json).IsValid);
        Assert.NotEmpty(Resolve(json));
    }

    [Theory]
    [MemberData(nameof(Keys))]
    public void ValuesFollowResolver(string key)
    {
        using var temp = new TempDirectory();
        var validator = SchemaValidator.Create(SchemaValidator.Configuration);

        Assert.All(Values.Select(x => OptionProperty.CreateJson(key, x)), json => Assert.Equal(Resolve(temp, json).Count == 0, validator.Validate(json).IsValid));
    }

    [Fact]
    public void KeysFollowConfigurationKeys()
    {
        using var configuration = JsonDocument.Parse(SchemaValidator.Read(SchemaValidator.Configuration));
        var properties = configuration.RootElement.GetProperty("properties").EnumerateObject().SelectMany(static x => x.Value.TryGetProperty("properties", out var members) ? members.EnumerateObject().Select(y => x.Name + ConfigurationKeys.Separator + y.Name) : [x.Name]);
        Assert.Equal(ConfigurationKeys.All.Prepend(ConfigurationKeys.Schema), properties);

        using var configShow = JsonDocument.Parse(SchemaValidator.Read(SchemaValidator.ConfigShow));
        var values = configShow.RootElement.GetProperty("$defs").GetProperty("value").GetProperty("properties").GetProperty("key").GetProperty("enum").EnumerateArray().Select(static x => x.GetString());
        Assert.Equal(ConfigurationKeys.All, values);
    }

    [Fact]
    public void DefaultsFollowOptions()
    {
        using var temp = new TempDirectory();
        using var configuration = JsonDocument.Parse(SchemaValidator.Read(SchemaValidator.Configuration));
        var properties = configuration.RootElement.GetProperty("properties");

        var values = OptionsResolver.Resolve(temp.Combine("Query.sql")).Values.Where(static x => x.Key != ConfigurationKeys.TabWidth);
        Assert.All(values, x => Assert.Equal(GetDefault(GetProperty(properties, x.Key)), x.Items ?? [x.Value]));
    }

    private static JsonElement GetProperty(JsonElement properties, string key)
    {
        var names = key.Split(ConfigurationKeys.Separator);
        var property = properties.GetProperty(names[0]);
        return names.Length == 1 ? property : property.GetProperty("properties").GetProperty(names[1]);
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
        return Resolve(temp, json);
    }

    private static IReadOnlyList<Diagnostic> Resolve(TempDirectory temp, string json)
    {
        temp.Write(ConfigurationKeys.FileName, json);
        return OptionsResolver.Resolve(temp.Combine("Query.sql")).Diagnostics;
    }
}
