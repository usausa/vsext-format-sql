namespace BeaverKnife.FormatSql.Core.Configuration;

using System.Reflection;

using BeaverKnife.FormatSql.Core.Options;

internal static class OptionProperty
{
    public static PropertyInfo Get(string key) => typeof(FormatterOptions).GetProperty(Char.ToUpperInvariant(key[0]) + key[1..])!;

    public static FormatterOptions CreateOptions(string key, object? value)
    {
        var options = new FormatterOptions();
        Get(key).SetValue(options, value);
        return options;
    }
}
