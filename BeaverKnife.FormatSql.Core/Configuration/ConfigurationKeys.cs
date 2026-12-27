namespace BeaverKnife.FormatSql.Core.Configuration;

public static class ConfigurationKeys
{
    public const string FileName = ".format-sql.json";

    public const string Schema = "$schema";

    public const string IndentStyle = "indentStyle";

    public const string IndentSize = "indentSize";

    public const string TabWidth = "tabWidth";

    public const string EndOfLine = "endOfLine";

    public const string Encoding = "encoding";

    public const string InsertFinalNewline = "insertFinalNewline";

    public const string MaxBlankLines = "maxBlankLines";

    public const string IndentComments = "indentComments";

    public const string MaxLineLength = "maxLineLength";

    public const string KeywordCase = "keywordCase";

    public const string FunctionCase = "functionCase";

    public const string DataTypeCase = "dataTypeCase";

    public const string IdentifierCase = "identifierCase";

    public const string ExtraKeywords = "extraKeywords";

    public const string IgnoredKeywords = "ignoredKeywords";

    public const string BreakStatements = "breakStatements";

    public const string BreakSubqueries = "breakSubqueries";

    public const string BreakBeforeSubqueries = "breakBeforeSubqueries";

    public const string BreakParentheses = "breakParentheses";

    public const string BreakCase = "breakCase";

    public const string BreakBeforeCase = "breakBeforeCase";

    public const string BreakClauseBodies = "breakClauseBodies";

    public const string BreakListItems = "breakListItems";

    public const string BreakConditions = "breakConditions";

    public const string BreakJoinTables = "breakJoinTables";

    public const string BreakJoinConditions = "breakJoinConditions";

    public const string BreakLimits = "breakLimits";

    public const string BreakInsertTables = "breakInsertTables";

    public const string BreakInsertColumns = "breakInsertColumns";

    public const string BreakInsertLists = "breakInsertLists";

    public const string BreakWithNames = "breakWithNames";

    public const string CommaPosition = "commaPosition";

    public const string LogicalOperatorPosition = "logicalOperatorPosition";

    public const string JoinOnPosition = "joinOnPosition";

    public const string DerivedTableClosePosition = "derivedTableClosePosition";

    public const string IndentJoins = "indentJoins";

    public const string IndentWithNames = "indentWithNames";

    public const string IndentWithQueries = "indentWithQueries";

    public const string AlignColumnDefinitions = "alignColumnDefinitions";

    public const string BreakDirectives = "breakDirectives";

    public const string IndentDirectives = "indentDirectives";

    public const string Exclude = "exclude";

    public static IReadOnlyList<string> All { get; } =
    [
        IndentStyle,
        IndentSize,
        TabWidth,
        EndOfLine,
        Encoding,
        InsertFinalNewline,
        MaxBlankLines,
        IndentComments,
        MaxLineLength,
        KeywordCase,
        FunctionCase,
        DataTypeCase,
        IdentifierCase,
        ExtraKeywords,
        IgnoredKeywords,
        BreakStatements,
        BreakSubqueries,
        BreakBeforeSubqueries,
        BreakParentheses,
        BreakCase,
        BreakBeforeCase,
        BreakClauseBodies,
        BreakListItems,
        BreakConditions,
        BreakJoinTables,
        BreakJoinConditions,
        BreakLimits,
        BreakInsertTables,
        BreakInsertColumns,
        BreakInsertLists,
        BreakWithNames,
        CommaPosition,
        LogicalOperatorPosition,
        JoinOnPosition,
        DerivedTableClosePosition,
        IndentJoins,
        IndentWithNames,
        IndentWithQueries,
        AlignColumnDefinitions,
        BreakDirectives,
        IndentDirectives
    ];
}
