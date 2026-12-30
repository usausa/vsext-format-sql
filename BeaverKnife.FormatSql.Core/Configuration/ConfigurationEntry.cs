namespace BeaverKnife.FormatSql.Core.Configuration;

using System.Text.Json;

internal sealed record ConfigurationEntry(string Key, JsonTokenType Kind, string Value, IReadOnlyList<string>? Items, int Line)
{
    public IReadOnlyList<ConfigurationEntry>? Members { get; init; }
}
