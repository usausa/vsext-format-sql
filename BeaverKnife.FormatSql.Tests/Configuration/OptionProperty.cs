namespace BeaverKnife.FormatSql.Core.Configuration;

using System.Reflection;

using BeaverKnife.FormatSql.Core.Options;

internal static class OptionProperty
{
    private static readonly Dictionary<string, string> Names = typeof(ConfigurationKeys).GetFields().Where(static x => x.FieldType == typeof(string)).ToDictionary(static x => (string)x.GetValue(null)!, static x => x.Name, StringComparer.Ordinal);

    public static PropertyInfo? Get(string key) => typeof(FormatterOptions).GetProperty(Names[key]);

    public static FormatterOptions CreateOptions(string key, object? value)
    {
        var options = new FormatterOptions();
        Get(key)!.SetValue(options, value);
        return options;
    }

    public static string CreateJson(string key, string value)
    {
        var names = key.Split(ConfigurationKeys.Separator);
        return names.Length == 1 ? $$"""{ "{{key}}": {{value}} }""" : $$"""{ "{{names[0]}}": { "{{names[1]}}": {{value}} } }""";
    }
}
