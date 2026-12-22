namespace BeaverKnife.FormatSql.Core.Configuration;

using System.Globalization;
using System.Text.Json;

using BeaverKnife.FormatSql.Core.Diagnostics;
using BeaverKnife.FormatSql.Core.Options;

public static class OptionsResolver
{
    private const string Null = "null";

    private const string EmptyList = "[]";

    private static readonly (string Name, IndentStyle Value)[] IndentStyles =
    [
        ("space", IndentStyle.Space),
        ("tab", IndentStyle.Tab)
    ];

    private static readonly (string Name, EndOfLine Value)[] EndOfLines =
    [
        ("lf", EndOfLine.Lf),
        ("crlf", EndOfLine.CrLf)
    ];

    private static readonly (string Name, FileEncoding Value)[] Encodings =
    [
        ("utf-8", FileEncoding.Utf8),
        ("utf-8-bom", FileEncoding.Utf8Bom),
        ("utf-16le", FileEncoding.Utf16Le),
        ("utf-16be", FileEncoding.Utf16Be)
    ];

    private static readonly (string Name, bool Value)[] Booleans =
    [
        ("true", true),
        ("false", false)
    ];

    private static readonly Dictionary<string, JsonTokenType[]> ValueKinds = new(StringComparer.Ordinal)
    {
        [ConfigurationKeys.IndentStyle] = [JsonTokenType.String],
        [ConfigurationKeys.IndentSize] = [JsonTokenType.Number],
        [ConfigurationKeys.TabWidth] = [JsonTokenType.Number],
        [ConfigurationKeys.EndOfLine] = [JsonTokenType.String, JsonTokenType.Null],
        [ConfigurationKeys.Encoding] = [JsonTokenType.String, JsonTokenType.Null],
        [ConfigurationKeys.InsertFinalNewline] = [JsonTokenType.True, JsonTokenType.False, JsonTokenType.Null]
    };

    private static readonly Dictionary<string, ResolvedValue> Defaults = CreateDefaults();

    public static ResolvedConfiguration Resolve(string filePath)
    {
        var fullPath = Path.GetFullPath(filePath);
        var values = new Dictionary<string, ResolvedValue>(Defaults, StringComparer.Ordinal);
        var diagnostics = new List<Diagnostic>();
        var exclude = new List<GlobPattern>();

        var configurationPath = ConfigurationFileReader.Find(fullPath);
        if (configurationPath is not null)
        {
            ApplyFile(configurationPath, values, exclude, diagnostics);
        }

        var options = CreateOptions(values, diagnostics);
        var resolved = ConfigurationKeys.All.Append(ConfigurationKeys.Exclude).Select(x => values[x]).ToList();
        return new ResolvedConfiguration(diagnostics.Count == 0 ? options : null, resolved, OrderByLine(diagnostics))
        {
            ConfigurationPath = configurationPath,
            Exclude = exclude.Select(static x => x.Pattern).ToList(),
            IsExcluded = (configurationPath is not null) && IsExcluded(configurationPath, fullPath, exclude)
        };
    }

    private static Dictionary<string, ResolvedValue> CreateDefaults()
    {
        var options = FormatterOptions.Default;
        var defaults = new (string Key, string Value)[]
        {
            (ConfigurationKeys.IndentStyle, GetName(IndentStyles, options.IndentStyle)),
            (ConfigurationKeys.IndentSize, FormatNumber(options.IndentSize)),
            (ConfigurationKeys.TabWidth, FormatNumber(options.TabWidth)),
            (ConfigurationKeys.EndOfLine, Null),
            (ConfigurationKeys.Encoding, Null),
            (ConfigurationKeys.InsertFinalNewline, Null),
            (ConfigurationKeys.Exclude, EmptyList)
        };

        return defaults.ToDictionary(
            static x => x.Key,
            static x => CreateDefaultValue(x.Key, x.Value),
            StringComparer.Ordinal);
    }

    private static ResolvedValue CreateDefaultValue(string key, string value)
    {
        var kind = (key == ConfigurationKeys.Exclude) ? OptionValueKind.List : (value == Null) ? OptionValueKind.Null : ToKind(ValueKinds[key][0]);
        return new ResolvedValue(key, value, OptionOrigin.Default, null, null)
        {
            Kind = kind,
            Items = kind == OptionValueKind.List ? [] : null
        };
    }

    private static ResolvedValue CreateFileValue(ConfigurationEntry entry, string path) =>
        new(entry.Key, entry.Value, OptionOrigin.File, path, entry.Line)
        {
            Kind = ToKind(entry.Kind),
            Items = entry.Items
        };

    private static OptionValueKind ToKind(JsonTokenType kind) => kind switch
    {
        JsonTokenType.Number => OptionValueKind.Number,
        JsonTokenType.True or JsonTokenType.False => OptionValueKind.Boolean,
        JsonTokenType.Null => OptionValueKind.Null,
        JsonTokenType.StartArray => OptionValueKind.List,
        _ => OptionValueKind.Text
    };

    private static void ApplyFile(string path, Dictionary<string, ResolvedValue> values, List<GlobPattern> exclude, List<Diagnostic> diagnostics)
    {
        var keys = new HashSet<string>(StringComparer.Ordinal);
        foreach (var entry in ConfigurationFileReader.Read(path, diagnostics))
        {
            if (!keys.Add(entry.Key))
            {
                diagnostics.Add(ConfigurationFileReader.CreateError(DiagnosticCodes.InvalidConfiguration, $"Duplicate key '{entry.Key}'.", path, entry.Line));
                continue;
            }

            if (entry.Key == ConfigurationKeys.Schema)
            {
                if (entry.Kind != JsonTokenType.String)
                {
                    diagnostics.Add(CreateInvalidValue(entry, path));
                }

                continue;
            }

            if (entry.Key == ConfigurationKeys.Exclude)
            {
                if ((entry.Items is not { } items) || items.Any(String.IsNullOrWhiteSpace))
                {
                    diagnostics.Add(CreateInvalidValue(entry, path));
                    continue;
                }

                exclude.AddRange(items.Select(static x => new GlobPattern(x)));
                values[entry.Key] = CreateFileValue(entry, path);
                continue;
            }

            if (!ValueKinds.TryGetValue(entry.Key, out var kinds))
            {
                diagnostics.Add(ConfigurationFileReader.CreateError(DiagnosticCodes.InvalidConfiguration, $"Unknown key '{entry.Key}'.", path, entry.Line));
                continue;
            }

            if (!kinds.Contains(entry.Kind))
            {
                diagnostics.Add(CreateInvalidValue(entry, path));
                continue;
            }

            values[entry.Key] = CreateFileValue(entry, path);
        }
    }

    private static FormatterOptions CreateOptions(Dictionary<string, ResolvedValue> values, List<Diagnostic> diagnostics)
    {
        var defaults = FormatterOptions.Default;

        var indentSizeValue = values[ConfigurationKeys.IndentSize];
        var indentSize = ParseNumber(indentSizeValue, 1, defaults.IndentSize, diagnostics);

        var tabWidthValue = values[ConfigurationKeys.TabWidth];
        var tabWidth = (tabWidthValue.Origin == OptionOrigin.Default) && (indentSizeValue.Origin != OptionOrigin.Default)
            ? indentSize
            : ParseNumber(tabWidthValue, 1, defaults.TabWidth, diagnostics);

        return new FormatterOptions
        {
            IndentStyle = ParseName(values[ConfigurationKeys.IndentStyle], IndentStyles, defaults.IndentStyle, diagnostics),
            IndentSize = indentSize,
            TabWidth = tabWidth,
            EndOfLine = ParseNullableName(values[ConfigurationKeys.EndOfLine], EndOfLines, diagnostics),
            Encoding = ParseNullableName(values[ConfigurationKeys.Encoding], Encodings, diagnostics),
            InsertFinalNewline = ParseNullableName(values[ConfigurationKeys.InsertFinalNewline], Booleans, diagnostics)
        };
    }

    private static bool IsExcluded(string configurationPath, string filePath, List<GlobPattern> exclude)
    {
        if (exclude.Count == 0)
        {
            return false;
        }

        var relativePath = Path.GetRelativePath(Path.GetDirectoryName(configurationPath)!, filePath);
        return exclude.Any(x => x.IsMatch(relativePath));
    }

    private static List<Diagnostic> OrderByLine(List<Diagnostic> diagnostics) =>
        diagnostics.Count > 1 ? diagnostics.OrderBy(static x => x.Location?.Line ?? 0).ToList() : diagnostics;

    private static T ParseName<T>(ResolvedValue value, IEnumerable<(string Name, T Value)> table, T fallback, List<Diagnostic> diagnostics)
    {
        foreach (var (name, result) in table)
        {
            if (name.Equals(value.Value, StringComparison.Ordinal))
            {
                return result;
            }
        }

        diagnostics.Add(CreateInvalidValue(value));
        return fallback;
    }

    private static T? ParseNullableName<T>(ResolvedValue value, IEnumerable<(string Name, T Value)> table, List<Diagnostic> diagnostics)
        where T : struct =>
        value.Kind == OptionValueKind.Null ? null : ParseName(value, table, default(T), diagnostics);

    private static int ParseNumber(ResolvedValue value, int minimum, int fallback, List<Diagnostic> diagnostics)
    {
        if (Int32.TryParse(value.Value, NumberStyles.None, CultureInfo.InvariantCulture, out var number) && (number >= minimum))
        {
            return number;
        }

        diagnostics.Add(CreateInvalidValue(value));
        return fallback;
    }

    private static Diagnostic CreateInvalidValue(ResolvedValue value) =>
        ConfigurationFileReader.CreateError(DiagnosticCodes.InvalidConfiguration, $"Invalid value '{value.Value}' for '{value.Key}'.", value.Path, value.Line);

    private static Diagnostic CreateInvalidValue(ConfigurationEntry entry, string path) =>
        ConfigurationFileReader.CreateError(DiagnosticCodes.InvalidConfiguration, $"Invalid value '{entry.Value}' for '{entry.Key}'.", path, entry.Line);

    private static string GetName<T>(IEnumerable<(string Name, T Value)> table, T value) =>
        table.First(x => EqualityComparer<T>.Default.Equals(x.Value, value)).Name;

    private static string FormatNumber(int value) => value.ToString(CultureInfo.InvariantCulture);
}
