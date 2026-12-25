namespace BeaverKnife.FormatSql.Core.Files;

using BeaverKnife.FormatSql.Core.Diagnostics;
using BeaverKnife.FormatSql.Core.Formatting;
using BeaverKnife.FormatSql.Core.Options;

public sealed record FileFormatResult(
    FileFormatStatus Status,
    IReadOnlyList<TextEdit> Edits,
    IReadOnlyList<Diagnostic> Diagnostics)
{
    public SourceDocument? Source { get; init; }

    public FileEncoding? OutputEncoding { get; init; }

    public ReadOnlyMemory<byte>? Content { get; init; }
}
