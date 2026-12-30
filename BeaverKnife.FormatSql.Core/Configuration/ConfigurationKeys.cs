namespace BeaverKnife.FormatSql.Core.Configuration;

public static class ConfigurationKeys
{
    public const string FileName = ".format-sql.json";

    public const char Separator = '.';

    public const string Schema = "$schema";

    public const string Exclude = "exclude";

    public const string IndentStyle = "indentStyle";

    public const string IndentSize = "indentSize";

    public const string TabWidth = "tabWidth";

    public const string EndOfLine = "endOfLine";

    public const string Encoding = "encoding";

    public const string InsertFinalNewline = "insertFinalNewline";

    public const string MaxBlankLines = "maxBlankLines";

    public const string MaxLineLength = "maxLineLength";

    public const string IndentComments = "indentComments";

    public const string KeywordCase = "letterCase.keywords";

    public const string FunctionCase = "letterCase.functions";

    public const string DataTypeCase = "letterCase.dataTypes";

    public const string IdentifierCase = "letterCase.identifiers";

    public const string ExtraKeywords = "letterCase.extraKeywords";

    public const string IgnoredKeywords = "letterCase.ignoredKeywords";

    public const string BreakStatements = "statements.break";

    public const string ClauseBodyPosition = "clauses.bodyPosition";

    public const string LimitValuePosition = "clauses.limitValuePosition";

    public const string BreakListItems = "lists.break";

    public const string CommaPosition = "lists.commaPosition";

    public const string BreakConditions = "conditions.break";

    public const string LogicalOperatorPosition = "conditions.logicalOperatorPosition";

    public const string AddConditionParentheses = "conditions.addParentheses";

    public const string BreakParentheses = "parentheses.break";

    public const string FunctionArgumentsClosePosition = "parentheses.functionArgumentsClosePosition";

    public const string ConditionParenthesisContentPosition = "parentheses.conditionContentPosition";

    public const string ConditionParenthesisClosePosition = "parentheses.conditionClosePosition";

    public const string AlignConditionParenthesisContent = "parentheses.alignConditionContent";

    public const string BreakCaseExpressions = "caseExpressions.break";

    public const string CaseExpressionPosition = "caseExpressions.position";

    public const string BreakJoinConditions = "joins.breakBeforeCondition";

    public const string JoinOnPosition = "joins.onPosition";

    public const string IndentJoins = "joins.indent";

    public const string BreakSubqueries = "subqueries.break";

    public const string SubqueryOpenPosition = "subqueries.openPosition";

    public const string DerivedTableClosePosition = "subqueries.derivedTableClosePosition";

    public const string CteNamePosition = "ctes.namePosition";

    public const string IndentCteNames = "ctes.indentNames";

    public const string IndentCteQueries = "ctes.indentQueries";

    public const string MaxInsertLineLength = "insert.maxLineLength";

    public const string BreakInsertStatements = "insert.breakSingleLineValuesStatements";

    public const string BreakInsertLists = "insert.breakLists";

    public const string InsertColumnsPosition = "insert.columnsPosition";

    public const string InsertValuesPosition = "insert.valuesPosition";

    public const string BreakInsertMultiRowColumns = "insert.breakMultiRowColumns";

    public const string InsertMultiRowColumnsPosition = "insert.multiRowColumnsPosition";

    public const string AlignColumnDefinitions = "createTable.alignColumnDefinitions";

    public const string BreakDirectives = "directives.break";

    public const string IndentDirectives = "directives.indent";

    public static IReadOnlyList<string> All { get; } =
    [
        Exclude,
        IndentStyle,
        IndentSize,
        TabWidth,
        EndOfLine,
        Encoding,
        InsertFinalNewline,
        MaxBlankLines,
        MaxLineLength,
        IndentComments,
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
        AddConditionParentheses,
        BreakParentheses,
        FunctionArgumentsClosePosition,
        ConditionParenthesisContentPosition,
        ConditionParenthesisClosePosition,
        AlignConditionParenthesisContent,
        BreakCaseExpressions,
        CaseExpressionPosition,
        BreakJoinConditions,
        JoinOnPosition,
        IndentJoins,
        BreakSubqueries,
        SubqueryOpenPosition,
        DerivedTableClosePosition,
        CteNamePosition,
        IndentCteNames,
        IndentCteQueries,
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

    private static HashSet<string> Groups { get; } = All.Where(static x => x.Contains(Separator, StringComparison.Ordinal)).Select(static x => x[..x.IndexOf(Separator, StringComparison.Ordinal)]).ToHashSet(StringComparer.Ordinal);

    public static bool IsGroup(string key) => Groups.Contains(key);
}
