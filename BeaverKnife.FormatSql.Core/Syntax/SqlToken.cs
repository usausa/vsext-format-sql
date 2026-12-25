namespace BeaverKnife.FormatSql.Core.Syntax;

public readonly record struct SqlToken(SqlTokenKind Kind, TextRange Range)
{
    public SqlKeyword Keyword { get; init; }

    public DirectiveKind Directive { get; init; }

    public int LineBreaks { get; init; }

    public bool HasLeadingSpace { get; init; }

    public bool IsSampleValue { get; init; }

    public bool IsAfterSampleValue { get; init; }

    public bool ExpectsOperand { get; init; }

    public bool IsBeforeData { get; init; }

    public bool IsComment => Kind is SqlTokenKind.LineComment or SqlTokenKind.BlockComment or SqlTokenKind.ExcludedRange;
}
