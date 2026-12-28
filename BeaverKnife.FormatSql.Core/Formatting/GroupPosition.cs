namespace BeaverKnife.FormatSql.Core.Formatting;

using BeaverKnife.FormatSql.Core.Syntax;

internal readonly record struct GroupPosition(SqlClause Clause, GroupTraits RowTraits, int Previous, bool IsBehindRange, bool IsCondition, int End)
{
    public bool IsTableClause => Clause.Kind is SqlClauseKind.From or SqlClauseKind.Join or SqlClauseKind.Using;

    public bool IsFirst => Previous < Clause.BodyStart;
}
