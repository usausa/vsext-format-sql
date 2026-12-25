namespace BeaverKnife.FormatSql.Core.Syntax;

public readonly record struct SqlStatement(SqlStatementKind Kind, int Start, int BodyStart, int End)
{
    public IReadOnlyList<int> InnerStarts { get; init; } = [];
}
