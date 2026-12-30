namespace BeaverKnife.FormatSql.Core.Options;

public sealed record FormatterOptions
{
    public const int MaxSpaceCount = 100;

    public static FormatterOptions Default { get; } = new();

    public IndentStyle IndentStyle { get; init; } = IndentStyle.Space;

    public int IndentSize { get; init; } = 4;

    public int TabWidth { get; init; } = 4;

    public EndOfLine? EndOfLine { get; init; }

    public FileEncoding? Encoding { get; init; }

    public bool? InsertFinalNewline { get; init; }

    public int? MaxBlankLines { get; init; } = 1;

    public int? MaxLineLength { get; init; } = 80;

    public bool IndentComments { get; init; } = true;

    public LetterCase KeywordCase { get; init; } = LetterCase.Upper;

    public LetterCase FunctionCase { get; init; } = LetterCase.Preserve;

    public LetterCase DataTypeCase { get; init; } = LetterCase.Preserve;

    public LetterCase IdentifierCase { get; init; } = LetterCase.Preserve;

    public IReadOnlyList<string> ExtraKeywords { get; init; } = [];

    public IReadOnlyList<string> IgnoredKeywords { get; init; } = [];

    public BreakMode BreakStatements { get; init; } = BreakMode.IfWritten;

    public BodyPosition ClauseBodyPosition { get; init; } = BodyPosition.IfMultiline;

    public LinePosition LimitValuePosition { get; init; } = LinePosition.SameLine;

    public BreakMode BreakListItems { get; init; } = BreakMode.Always;

    public TokenPosition CommaPosition { get; init; } = TokenPosition.Trailing;

    public BreakMode BreakConditions { get; init; } = BreakMode.Always;

    public TokenPosition LogicalOperatorPosition { get; init; } = TokenPosition.Leading;

    public ConditionParentheses AddConditionParentheses { get; init; } = ConditionParentheses.Never;

    public BreakMode BreakParentheses { get; init; } = BreakMode.IfLong;

    public EndPosition FunctionArgumentsClosePosition { get; init; } = EndPosition.NextLine;

    public ContentPosition ConditionParenthesisContentPosition { get; init; } = ContentPosition.NextLine;

    public EndPosition ConditionParenthesisClosePosition { get; init; } = EndPosition.NextLine;

    public bool AlignConditionParenthesisContent { get; init; }

    public BreakMode BreakCaseExpressions { get; init; } = BreakMode.Always;

    public LinePosition CaseExpressionPosition { get; init; } = LinePosition.SameLine;

    public BreakMode BreakJoinConditions { get; init; } = BreakMode.IfMultiline;

    public TokenPosition JoinOnPosition { get; init; } = TokenPosition.Leading;

    public bool IndentJoins { get; init; }

    public BreakMode BreakSubqueries { get; init; } = BreakMode.Always;

    public LinePosition SubqueryOpenPosition { get; init; } = LinePosition.SameLine;

    public ClosePosition DerivedTableClosePosition { get; init; } = ClosePosition.Outer;

    public LinePosition CteNamePosition { get; init; } = LinePosition.SameLine;

    public bool IndentCteNames { get; init; } = true;

    public bool IndentCteQueries { get; init; } = true;

    public int? MaxInsertLineLength { get; init; }

    public BreakMode BreakInsertStatements { get; init; } = BreakMode.IfWritten;

    public BreakMode BreakInsertLists { get; init; } = BreakMode.IfLong;

    public LinePosition InsertColumnsPosition { get; init; } = LinePosition.SameLine;

    public LinePosition InsertValuesPosition { get; init; } = LinePosition.SameLine;

    public BreakMode BreakInsertMultiRowColumns { get; init; } = BreakMode.IfLong;

    public LinePosition InsertMultiRowColumnsPosition { get; init; } = LinePosition.SameLine;

    public bool AlignColumnDefinitions { get; init; }

    public BreakMode BreakDirectives { get; init; } = BreakMode.Always;

    public bool IndentDirectives { get; init; }
}
