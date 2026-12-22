namespace BeaverKnife.FormatSql.Core.Fixtures;

using BeaverKnife.FormatSql.Core.Formatting;
using BeaverKnife.FormatSql.Core.Options;

internal sealed record FixtureSettings
{
    public FormatterOptions? Options { get; init; }

    public FormatStatus Status { get; init; } = FormatStatus.Success;

    public IReadOnlyList<string> Diagnostics { get; init; } = [];
}
