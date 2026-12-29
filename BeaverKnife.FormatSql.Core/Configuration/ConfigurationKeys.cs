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

    public const string ClauseBodyPosition = "clauseBodyPosition";

    public const string LimitValuePosition = "limitValuePosition";

    public const string BreakListItems = "breakListItems";

    public const string CommaPosition = "commaPosition";

    public const string BreakConditions = "breakConditions";

    public const string LogicalOperatorPosition = "logicalOperatorPosition";

    public const string BreakJoinConditions = "breakJoinConditions";

    public const string JoinOnPosition = "joinOnPosition";

    public const string IndentJoins = "indentJoins";

    public const string BreakSubqueries = "breakSubqueries";

    public const string SubqueryOpenPosition = "subqueryOpenPosition";

    public const string DerivedTableClosePosition = "derivedTableClosePosition";

    public const string WithNamePosition = "withNamePosition";

    public const string IndentWithNames = "indentWithNames";

    public const string IndentWithQueries = "indentWithQueries";

    public const string BreakCase = "breakCase";

    public const string CasePosition = "casePosition";

    public const string BreakParentheses = "breakParentheses";

    public const string FunctionClosePosition = "functionClosePosition";

    public const string ParenthesisContentPosition = "parenthesisContentPosition";

    public const string ParenthesisClosePosition = "parenthesisClosePosition";

    public const string AlignParenthesisContent = "alignParenthesisContent";

    public const string AddConditionParentheses = "addConditionParentheses";

    public const string MaxInsertLineLength = "maxInsertLineLength";

    public const string BreakInsertStatements = "breakInsertStatements";

    public const string BreakInsertLists = "breakInsertLists";

    public const string InsertColumnsPosition = "insertColumnsPosition";

    public const string InsertValuesPosition = "insertValuesPosition";

    public const string BreakInsertMultiRowColumns = "breakInsertMultiRowColumns";

    public const string InsertMultiRowColumnsPosition = "insertMultiRowColumnsPosition";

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
        ClauseBodyPosition,
        LimitValuePosition,
        BreakListItems,
        CommaPosition,
        BreakConditions,
        LogicalOperatorPosition,
        BreakJoinConditions,
        JoinOnPosition,
        IndentJoins,
        BreakSubqueries,
        SubqueryOpenPosition,
        DerivedTableClosePosition,
        WithNamePosition,
        IndentWithNames,
        IndentWithQueries,
        BreakCase,
        CasePosition,
        BreakParentheses,
        FunctionClosePosition,
        ParenthesisContentPosition,
        ParenthesisClosePosition,
        AlignParenthesisContent,
        AddConditionParentheses,
        MaxInsertLineLength,
        BreakInsertStatements,
        BreakInsertLists,
        InsertColumnsPosition,
        InsertValuesPosition,
        BreakInsertMultiRowColumns,
        InsertMultiRowColumnsPosition,
        AlignColumnDefinitions,
        BreakDirectives,
        IndentDirectives
    ];
}
