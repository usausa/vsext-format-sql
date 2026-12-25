namespace BeaverKnife.FormatSql.Core.Formatting;

using BeaverKnife.FormatSql.Core.Syntax;

internal struct LogicalOperatorReader
{
    private bool isBetween;

    public static bool IsLogical(SqlKeyword keyword) => keyword is SqlKeyword.And or SqlKeyword.Or;

    public readonly bool IsOperator(SqlKeyword keyword) => IsLogical(keyword) && !(isBetween && (keyword == SqlKeyword.And));

    public bool Read(SqlKeyword keyword)
    {
        var isOperator = IsOperator(keyword);
        isBetween = (keyword == SqlKeyword.Between) || (isBetween && (keyword != SqlKeyword.And));
        return isOperator;
    }
}
