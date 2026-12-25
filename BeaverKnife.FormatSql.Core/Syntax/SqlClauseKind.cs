namespace BeaverKnife.FormatSql.Core.Syntax;

public enum SqlClauseKind
{
    None,
    Create,
    Table,
    Definition,
    With,
    List,
    From,
    Condition,
    Join,
    Using,
    Inline,
    Limit,
    Offset,
    Insert,
    Values,
    Execute,
    Merge,
    When,
    Action,
    SetOperator
}
