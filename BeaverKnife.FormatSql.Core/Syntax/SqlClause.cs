namespace BeaverKnife.FormatSql.Core.Syntax;

public readonly record struct SqlClause(SqlClauseKind Kind, int Start, int BodyStart, int End);
