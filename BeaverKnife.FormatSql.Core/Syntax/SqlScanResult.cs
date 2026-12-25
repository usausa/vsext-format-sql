namespace BeaverKnife.FormatSql.Core.Syntax;

using BeaverKnife.FormatSql.Core.Diagnostics;

public sealed record SqlScanResult(ReadOnlyMemory<SqlToken> Tokens, Diagnostic? Diagnostic);
