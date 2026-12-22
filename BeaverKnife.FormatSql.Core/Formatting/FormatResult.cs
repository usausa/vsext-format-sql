namespace BeaverKnife.FormatSql.Core.Formatting;

using BeaverKnife.FormatSql.Core.Diagnostics;

public sealed record FormatResult(
    FormatStatus Status,
    IReadOnlyList<TextEdit> Edits,
    IReadOnlyList<Diagnostic> Diagnostics);
