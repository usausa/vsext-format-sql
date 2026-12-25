namespace BeaverKnife.FormatSql.Core.Syntax;

using BeaverKnife.FormatSql.Core.Diagnostics;

public sealed record SqlNestingResult(SqlNesting Nesting, Diagnostic? Diagnostic);
