namespace BeaverKnife.FormatSql.Tools.Reports;

using BeaverKnife.FormatSql.Core.Diagnostics;
using BeaverKnife.FormatSql.Core.Formatting;
using BeaverKnife.FormatSql.Core.Options;

internal sealed record FileResult(
    string Path,
    FileStatus Status,
    string? SourceTextHash,
    IReadOnlyList<Diagnostic> Diagnostics,
    IReadOnlyList<TextEdit> Edits)
{
    public string? Source { get; init; }

    public FileEncoding? SourceEncoding { get; init; }

    public FileEncoding? OutputEncoding { get; init; }

    public ReadOnlyMemory<byte>? Content { get; init; }

    public bool IsEncodingChanged => (SourceEncoding is not null) && (OutputEncoding is not null) && (SourceEncoding != OutputEncoding);
}
