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

    public bool IndentComments { get; init; } = true;

    public int? MaxLineLength { get; init; } = 80;

    public LetterCase KeywordCase { get; init; } = LetterCase.Upper;

    public LetterCase FunctionCase { get; init; } = LetterCase.Preserve;

    public LetterCase DataTypeCase { get; init; } = LetterCase.Preserve;

    public LetterCase IdentifierCase { get; init; } = LetterCase.Preserve;

    public IReadOnlyList<string> ExtraKeywords { get; init; } = [];

    public IReadOnlyList<string> IgnoredKeywords { get; init; } = [];

    public LayoutMode BreakStatements { get; init; } = LayoutMode.Preserve;

    public LayoutMode BreakSubqueries { get; init; } = LayoutMode.Always;

    public LayoutMode BreakBeforeSubqueries { get; init; } = LayoutMode.Never;

    public LayoutMode BreakParentheses { get; init; } = LayoutMode.Never;

    public LayoutMode BreakCase { get; init; } = LayoutMode.Always;

    public LayoutMode BreakBeforeCase { get; init; } = LayoutMode.Never;

    public LayoutMode BreakClauseBodies { get; init; } = LayoutMode.Multiline;

    public LayoutMode BreakListItems { get; init; } = LayoutMode.Always;

    public LayoutMode BreakConditions { get; init; } = LayoutMode.Always;

    public LayoutMode BreakJoinTables { get; init; } = LayoutMode.Never;

    public LayoutMode BreakJoinConditions { get; init; } = LayoutMode.Multiline;

    public LayoutMode BreakLimits { get; init; } = LayoutMode.Never;

    public LayoutMode BreakInsertTables { get; init; } = LayoutMode.Never;

    public LayoutMode BreakInsertLists { get; init; } = LayoutMode.Never;

    public LayoutMode BreakWithNames { get; init; } = LayoutMode.Never;

    public TokenPosition CommaPosition { get; init; } = TokenPosition.Trailing;

    public TokenPosition LogicalOperatorPosition { get; init; } = TokenPosition.Leading;

    public TokenPosition JoinOnPosition { get; init; } = TokenPosition.Leading;

    public ClosePosition DerivedTableClosePosition { get; init; } = ClosePosition.Outer;

    public bool IndentJoins { get; init; }

    public bool IndentWithNames { get; init; } = true;

    public bool IndentWithQueries { get; init; } = true;

    public LayoutMode AlignColumnDefinitions { get; init; } = LayoutMode.Never;

    public DirectiveSyntax DirectiveSyntax { get; init; } = DirectiveSyntax.Accessor;

    public LayoutMode BreakDirectives { get; init; } = LayoutMode.Always;

    public bool IndentDirectives { get; init; }
}
