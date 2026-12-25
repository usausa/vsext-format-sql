namespace BeaverKnife.FormatSql.Core.Syntax;

public readonly record struct SqlDefinition(int Start, int Target, int? List, int? Query);
