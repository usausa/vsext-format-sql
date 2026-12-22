namespace BeaverKnife.FormatSql.Core.Configuration;

using BeaverKnife.FormatSql.Core.Diagnostics;
using BeaverKnife.FormatSql.Core.Options;

public sealed record ResolvedConfiguration(
    FormatterOptions? Options,
    IReadOnlyList<ResolvedValue> Values,
    IReadOnlyList<Diagnostic> Diagnostics)
{
    public string? ConfigurationPath { get; init; }

    public IReadOnlyList<string> Exclude { get; init; } = [];

    public bool IsExcluded { get; init; }
}
