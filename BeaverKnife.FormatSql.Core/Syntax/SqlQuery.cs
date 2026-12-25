namespace BeaverKnife.FormatSql.Core.Syntax;

public readonly record struct SqlQuery(int Start, int End, int ClauseOffset, int ClauseCount, bool IsSubquery);
