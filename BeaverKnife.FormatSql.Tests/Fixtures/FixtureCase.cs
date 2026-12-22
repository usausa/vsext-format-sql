namespace BeaverKnife.FormatSql.Core.Fixtures;

using System.Text.Json;
using System.Text.Json.Serialization;

using BeaverKnife.FormatSql.Core.Formatting;
using BeaverKnife.FormatSql.Core.Options;

internal sealed record FixtureCase(
    string Name,
    string Input,
    string Expected,
    FormatterOptions Options,
    FormatStatus Status,
    IReadOnlyList<string> Diagnostics)
{
    private const string InputFileName = "input.sql";

    private const string ExpectedFileName = "expected.sql";

    private const string SettingsFileName = "fixture.json";

    private static readonly string Root = Path.Combine(AppContext.BaseDirectory, "Fixtures", "Cases");

    private static readonly JsonSerializerOptions SerializerOptions = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() },
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow
    };

    public static TheoryData<string> Discover()
    {
        var data = new TheoryData<string>();
        foreach (var path in Directory.EnumerateFiles(Root, InputFileName, SearchOption.AllDirectories).Order(StringComparer.Ordinal))
        {
            data.Add(Path.GetRelativePath(Root, Path.GetDirectoryName(path)!).Replace(Path.DirectorySeparatorChar, '/'));
        }

        return data;
    }

    public static FixtureCase Load(string name)
    {
        var directory = Path.Combine(Root, name);
        var input = File.ReadAllText(Path.Combine(directory, InputFileName));

        var expectedPath = Path.Combine(directory, ExpectedFileName);
        var expected = File.Exists(expectedPath) ? File.ReadAllText(expectedPath) : input;

        var settingsPath = Path.Combine(directory, SettingsFileName);
        var settings = File.Exists(settingsPath)
            ? JsonSerializer.Deserialize<FixtureSettings>(File.ReadAllText(settingsPath), SerializerOptions) ?? new FixtureSettings()
            : new FixtureSettings();

        return new FixtureCase(name, input, expected, settings.Options ?? FormatterOptions.Default, settings.Status, settings.Diagnostics);
    }

    public override string ToString() => Name;
}
