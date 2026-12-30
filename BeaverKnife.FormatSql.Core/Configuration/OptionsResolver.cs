namespace BeaverKnife.FormatSql.Core.Configuration;

using System.Globalization;
using System.Text.Json;

using BeaverKnife.FormatSql.Core.Diagnostics;
using BeaverKnife.FormatSql.Core.Options;
using BeaverKnife.FormatSql.Core.Syntax;

public static class OptionsResolver
{
    private const string Null = "null";

    private const string EmptyList = "[]";

    private static readonly (string Name, IndentStyle Value)[] IndentStyles =
    [
        ("space", IndentStyle.Space),
        ("tab", IndentStyle.Tab)
    ];

    private static readonly (string Name, EndOfLine Value)[] EndOfLines =
    [
        ("lf", EndOfLine.Lf),
        ("crlf", EndOfLine.CrLf)
    ];

    private static readonly (string Name, FileEncoding Value)[] Encodings =
    [
        ("utf-8", FileEncoding.Utf8),
        ("utf-8-bom", FileEncoding.Utf8Bom),
        ("utf-16le", FileEncoding.Utf16Le),
        ("utf-16be", FileEncoding.Utf16Be)
    ];

    private static readonly (string Name, LetterCase Value)[] LetterCases =
    [
        ("upper", LetterCase.Upper),
        ("lower", LetterCase.Lower),
        ("preserve", LetterCase.Preserve)
    ];

    private static readonly (string Name, BreakMode Value)[] StatementModes =
    [
        ("always", BreakMode.Always),
        ("ifWritten", BreakMode.IfWritten),
        ("ifLong", BreakMode.IfLong)
    ];

    private static readonly (string Name, BreakMode Value)[] JoinModes =
    [
        ("always", BreakMode.Always),
        ("ifWritten", BreakMode.IfWritten),
        ("ifMultiline", BreakMode.IfMultiline),
        ("ifLong", BreakMode.IfLong)
    ];

    private static readonly (string Name, BreakMode Value)[] CaseModes =
    [
        ("always", BreakMode.Always),
        ("ifWritten", BreakMode.IfWritten),
        ("ifMultipleWhen", BreakMode.IfMultipleWhen),
        ("ifLong", BreakMode.IfLong)
    ];

    private static readonly (string Name, BreakMode Value)[] ParenthesisModes =
    [
        ("ifWritten", BreakMode.IfWritten),
        ("ifLong", BreakMode.IfLong)
    ];

    private static readonly (string Name, BreakMode Value)[] InsertModes =
    [
        ("always", BreakMode.Always),
        ("ifWritten", BreakMode.IfWritten),
        ("ifLong", BreakMode.IfLong),
        ("never", BreakMode.Never)
    ];

    private static readonly (string Name, ConditionParentheses Value)[] ParenthesesModes =
    [
        ("never", ConditionParentheses.Never),
        ("ifOr", ConditionParentheses.IfOr),
        ("always", ConditionParentheses.Always)
    ];

    private static readonly (string Name, BreakMode Value)[] InsertStatementModes =
    [
        ("ifWritten", BreakMode.IfWritten),
        ("ifLong", BreakMode.IfLong)
    ];

    private static readonly (string Name, BreakMode Value)[] DirectiveModes =
    [
        ("always", BreakMode.Always),
        ("ifWritten", BreakMode.IfWritten)
    ];

    private static readonly (string Name, BodyPosition Value)[] BodyPositions =
    [
        ("sameLine", BodyPosition.SameLine),
        ("nextLine", BodyPosition.NextLine),
        ("ifMultiline", BodyPosition.IfMultiline)
    ];

    private static readonly (string Name, LinePosition Value)[] LinePositions =
    [
        ("sameLine", LinePosition.SameLine),
        ("nextLine", LinePosition.NextLine)
    ];

    private static readonly (string Name, ContentPosition Value)[] ContentPositions =
    [
        ("sameLine", ContentPosition.SameLine),
        ("nextLine", ContentPosition.NextLine),
        ("ifWritten", ContentPosition.IfWritten)
    ];

    private static readonly (string Name, EndPosition Value)[] EndPositions =
    [
        ("sameLine", EndPosition.SameLine),
        ("nextLine", EndPosition.NextLine),
        ("ifWritten", EndPosition.IfWritten)
    ];

    private static readonly (string Name, TokenPosition Value)[] TokenPositions =
    [
        ("leading", TokenPosition.Leading),
        ("trailing", TokenPosition.Trailing)
    ];

    private static readonly (string Name, ClosePosition Value)[] ClosePositions =
    [
        ("outer", ClosePosition.Outer),
        ("inner", ClosePosition.Inner)
    ];

    private static readonly (string Name, bool Value)[] Booleans =
    [
        ("true", true),
        ("false", false)
    ];

    private static readonly Dictionary<string, JsonTokenType[]> ValueKinds = new(StringComparer.Ordinal)
    {
        [ConfigurationKeys.IndentStyle] = [JsonTokenType.String],
        [ConfigurationKeys.IndentSize] = [JsonTokenType.Number],
        [ConfigurationKeys.TabWidth] = [JsonTokenType.Number],
        [ConfigurationKeys.EndOfLine] = [JsonTokenType.String, JsonTokenType.Null],
        [ConfigurationKeys.Encoding] = [JsonTokenType.String, JsonTokenType.Null],
        [ConfigurationKeys.InsertFinalNewline] = [JsonTokenType.True, JsonTokenType.False, JsonTokenType.Null],
        [ConfigurationKeys.MaxBlankLines] = [JsonTokenType.Number, JsonTokenType.Null],
        [ConfigurationKeys.MaxLineLength] = [JsonTokenType.Number, JsonTokenType.Null],
        [ConfigurationKeys.IndentComments] = [JsonTokenType.True, JsonTokenType.False],
        [ConfigurationKeys.KeywordCase] = [JsonTokenType.String],
        [ConfigurationKeys.FunctionCase] = [JsonTokenType.String],
        [ConfigurationKeys.DataTypeCase] = [JsonTokenType.String],
        [ConfigurationKeys.IdentifierCase] = [JsonTokenType.String],
        [ConfigurationKeys.ExtraKeywords] = [JsonTokenType.StartArray],
        [ConfigurationKeys.IgnoredKeywords] = [JsonTokenType.StartArray],
        [ConfigurationKeys.BreakStatements] = [JsonTokenType.String],
        [ConfigurationKeys.ClauseBodyPosition] = [JsonTokenType.String],
        [ConfigurationKeys.LimitValuePosition] = [JsonTokenType.String],
        [ConfigurationKeys.BreakListItems] = [JsonTokenType.String],
        [ConfigurationKeys.CommaPosition] = [JsonTokenType.String],
        [ConfigurationKeys.BreakConditions] = [JsonTokenType.String],
        [ConfigurationKeys.LogicalOperatorPosition] = [JsonTokenType.String],
        [ConfigurationKeys.AddConditionParentheses] = [JsonTokenType.String],
        [ConfigurationKeys.BreakParentheses] = [JsonTokenType.String],
        [ConfigurationKeys.FunctionArgumentsClosePosition] = [JsonTokenType.String],
        [ConfigurationKeys.ConditionParenthesisContentPosition] = [JsonTokenType.String],
        [ConfigurationKeys.ConditionParenthesisClosePosition] = [JsonTokenType.String],
        [ConfigurationKeys.AlignConditionParenthesisContent] = [JsonTokenType.True, JsonTokenType.False],
        [ConfigurationKeys.BreakCaseExpressions] = [JsonTokenType.String],
        [ConfigurationKeys.CaseExpressionPosition] = [JsonTokenType.String],
        [ConfigurationKeys.BreakJoinConditions] = [JsonTokenType.String],
        [ConfigurationKeys.JoinOnPosition] = [JsonTokenType.String],
        [ConfigurationKeys.IndentJoins] = [JsonTokenType.True, JsonTokenType.False],
        [ConfigurationKeys.BreakSubqueries] = [JsonTokenType.String],
        [ConfigurationKeys.SubqueryOpenPosition] = [JsonTokenType.String],
        [ConfigurationKeys.DerivedTableClosePosition] = [JsonTokenType.String],
        [ConfigurationKeys.CteNamePosition] = [JsonTokenType.String],
        [ConfigurationKeys.IndentCteNames] = [JsonTokenType.True, JsonTokenType.False],
        [ConfigurationKeys.IndentCteQueries] = [JsonTokenType.True, JsonTokenType.False],
        [ConfigurationKeys.MaxInsertLineLength] = [JsonTokenType.Number, JsonTokenType.Null],
        [ConfigurationKeys.BreakInsertStatements] = [JsonTokenType.String],
        [ConfigurationKeys.BreakInsertLists] = [JsonTokenType.String],
        [ConfigurationKeys.InsertColumnsPosition] = [JsonTokenType.String],
        [ConfigurationKeys.InsertValuesPosition] = [JsonTokenType.String],
        [ConfigurationKeys.BreakInsertMultiRowColumns] = [JsonTokenType.String],
        [ConfigurationKeys.InsertMultiRowColumnsPosition] = [JsonTokenType.String],
        [ConfigurationKeys.AlignColumnDefinitions] = [JsonTokenType.True, JsonTokenType.False],
        [ConfigurationKeys.BreakDirectives] = [JsonTokenType.String],
        [ConfigurationKeys.IndentDirectives] = [JsonTokenType.True, JsonTokenType.False]
    };

    private static readonly Dictionary<string, ResolvedValue> Defaults = CreateDefaults();

    public static ResolvedConfiguration Resolve(string filePath)
    {
        var fullPath = Path.GetFullPath(filePath);
        var values = new Dictionary<string, ResolvedValue>(Defaults, StringComparer.Ordinal);
        var diagnostics = new List<Diagnostic>();
        var exclude = new List<GlobPattern>();

        var configurationPath = ConfigurationFileReader.Find(fullPath);
        if (configurationPath is not null)
        {
            Apply(ConfigurationFileReader.Read(configurationPath, diagnostics), null, configurationPath, values, exclude, diagnostics);
        }

        var options = CreateOptions(values, diagnostics);
        var resolved = ConfigurationKeys.All.Select(x => values[x]).ToList();
        return new ResolvedConfiguration(diagnostics.Count == 0 ? options : null, resolved, OrderByLine(diagnostics))
        {
            ConfigurationPath = configurationPath,
            Exclude = exclude.Select(static x => x.Pattern).ToList(),
            IsExcluded = (configurationPath is not null) && IsExcluded(configurationPath, fullPath, exclude)
        };
    }

    private static Dictionary<string, ResolvedValue> CreateDefaults()
    {
        var options = FormatterOptions.Default;
        var defaults = new (string Key, string Value)[]
        {
            (ConfigurationKeys.Exclude, EmptyList),
            (ConfigurationKeys.IndentStyle, GetName(IndentStyles, options.IndentStyle)),
            (ConfigurationKeys.IndentSize, FormatNumber(options.IndentSize)),
            (ConfigurationKeys.TabWidth, FormatNumber(options.TabWidth)),
            (ConfigurationKeys.EndOfLine, Null),
            (ConfigurationKeys.Encoding, Null),
            (ConfigurationKeys.InsertFinalNewline, Null),
            (ConfigurationKeys.MaxBlankLines, FormatNumber(options.MaxBlankLines)),
            (ConfigurationKeys.MaxLineLength, FormatNumber(options.MaxLineLength)),
            (ConfigurationKeys.IndentComments, GetName(Booleans, options.IndentComments)),
            (ConfigurationKeys.KeywordCase, GetName(LetterCases, options.KeywordCase)),
            (ConfigurationKeys.FunctionCase, GetName(LetterCases, options.FunctionCase)),
            (ConfigurationKeys.DataTypeCase, GetName(LetterCases, options.DataTypeCase)),
            (ConfigurationKeys.IdentifierCase, GetName(LetterCases, options.IdentifierCase)),
            (ConfigurationKeys.ExtraKeywords, EmptyList),
            (ConfigurationKeys.IgnoredKeywords, EmptyList),
            (ConfigurationKeys.BreakStatements, GetName(StatementModes, options.BreakStatements)),
            (ConfigurationKeys.ClauseBodyPosition, GetName(BodyPositions, options.ClauseBodyPosition)),
            (ConfigurationKeys.LimitValuePosition, GetName(LinePositions, options.LimitValuePosition)),
            (ConfigurationKeys.BreakListItems, GetName(StatementModes, options.BreakListItems)),
            (ConfigurationKeys.CommaPosition, GetName(TokenPositions, options.CommaPosition)),
            (ConfigurationKeys.BreakConditions, GetName(StatementModes, options.BreakConditions)),
            (ConfigurationKeys.LogicalOperatorPosition, GetName(TokenPositions, options.LogicalOperatorPosition)),
            (ConfigurationKeys.AddConditionParentheses, GetName(ParenthesesModes, options.AddConditionParentheses)),
            (ConfigurationKeys.BreakParentheses, GetName(ParenthesisModes, options.BreakParentheses)),
            (ConfigurationKeys.FunctionArgumentsClosePosition, GetName(EndPositions, options.FunctionArgumentsClosePosition)),
            (ConfigurationKeys.ConditionParenthesisContentPosition, GetName(ContentPositions, options.ConditionParenthesisContentPosition)),
            (ConfigurationKeys.ConditionParenthesisClosePosition, GetName(EndPositions, options.ConditionParenthesisClosePosition)),
            (ConfigurationKeys.AlignConditionParenthesisContent, GetName(Booleans, options.AlignConditionParenthesisContent)),
            (ConfigurationKeys.BreakCaseExpressions, GetName(CaseModes, options.BreakCaseExpressions)),
            (ConfigurationKeys.CaseExpressionPosition, GetName(LinePositions, options.CaseExpressionPosition)),
            (ConfigurationKeys.BreakJoinConditions, GetName(JoinModes, options.BreakJoinConditions)),
            (ConfigurationKeys.JoinOnPosition, GetName(TokenPositions, options.JoinOnPosition)),
            (ConfigurationKeys.IndentJoins, GetName(Booleans, options.IndentJoins)),
            (ConfigurationKeys.BreakSubqueries, GetName(StatementModes, options.BreakSubqueries)),
            (ConfigurationKeys.SubqueryOpenPosition, GetName(LinePositions, options.SubqueryOpenPosition)),
            (ConfigurationKeys.DerivedTableClosePosition, GetName(ClosePositions, options.DerivedTableClosePosition)),
            (ConfigurationKeys.CteNamePosition, GetName(LinePositions, options.CteNamePosition)),
            (ConfigurationKeys.IndentCteNames, GetName(Booleans, options.IndentCteNames)),
            (ConfigurationKeys.IndentCteQueries, GetName(Booleans, options.IndentCteQueries)),
            (ConfigurationKeys.MaxInsertLineLength, FormatNumber(options.MaxInsertLineLength)),
            (ConfigurationKeys.BreakInsertStatements, GetName(InsertStatementModes, options.BreakInsertStatements)),
            (ConfigurationKeys.BreakInsertLists, GetName(InsertModes, options.BreakInsertLists)),
            (ConfigurationKeys.InsertColumnsPosition, GetName(LinePositions, options.InsertColumnsPosition)),
            (ConfigurationKeys.InsertValuesPosition, GetName(LinePositions, options.InsertValuesPosition)),
            (ConfigurationKeys.BreakInsertMultiRowColumns, GetName(InsertModes, options.BreakInsertMultiRowColumns)),
            (ConfigurationKeys.InsertMultiRowColumnsPosition, GetName(LinePositions, options.InsertMultiRowColumnsPosition)),
            (ConfigurationKeys.AlignColumnDefinitions, GetName(Booleans, options.AlignColumnDefinitions)),
            (ConfigurationKeys.BreakDirectives, GetName(DirectiveModes, options.BreakDirectives)),
            (ConfigurationKeys.IndentDirectives, GetName(Booleans, options.IndentDirectives))
        };

        return defaults.ToDictionary(
            static x => x.Key,
            static x => CreateDefaultValue(x.Key, x.Value),
            StringComparer.Ordinal);
    }

    private static ResolvedValue CreateDefaultValue(string key, string value)
    {
        var kind = (key == ConfigurationKeys.Exclude) ? OptionValueKind.List : (value == Null) ? OptionValueKind.Null : ToKind(ValueKinds[key][0]);
        return new ResolvedValue(key, value, OptionOrigin.Default, null, null)
        {
            Kind = kind,
            Items = kind == OptionValueKind.List ? [] : null
        };
    }

    private static ResolvedValue CreateFileValue(ConfigurationEntry entry, string path) =>
        new(entry.Key, entry.Value, OptionOrigin.File, path, entry.Line)
        {
            Kind = ToKind(entry.Kind),
            Items = entry.Items
        };

    private static OptionValueKind ToKind(JsonTokenType kind) => kind switch
    {
        JsonTokenType.Number => OptionValueKind.Number,
        JsonTokenType.True or JsonTokenType.False => OptionValueKind.Boolean,
        JsonTokenType.Null => OptionValueKind.Null,
        JsonTokenType.StartArray => OptionValueKind.List,
        _ => OptionValueKind.Text
    };

    private static void Apply(IReadOnlyList<ConfigurationEntry> entries, string? group, string path, Dictionary<string, ResolvedValue> values, List<GlobPattern> exclude, List<Diagnostic> diagnostics)
    {
        var keys = new HashSet<string>(StringComparer.Ordinal);
        foreach (var item in entries)
        {
            var entry = group is null ? item : item with { Key = group + ConfigurationKeys.Separator + item.Key };
            if (!keys.Add(entry.Key))
            {
                diagnostics.Add(ConfigurationFileReader.CreateError(DiagnosticCodes.InvalidConfiguration, $"Duplicate key '{entry.Key}'.", path, entry.Line));
                continue;
            }

            if ((group is null) && ConfigurationKeys.IsGroup(entry.Key))
            {
                if (entry.Members is { } members)
                {
                    Apply(members, entry.Key, path, values, exclude, diagnostics);
                }
                else
                {
                    diagnostics.Add(CreateInvalidValue(entry, path));
                }

                continue;
            }

            if (entry.Key == ConfigurationKeys.Schema)
            {
                if (entry.Kind != JsonTokenType.String)
                {
                    diagnostics.Add(CreateInvalidValue(entry, path));
                }

                continue;
            }

            if (entry.Key == ConfigurationKeys.Exclude)
            {
                if ((entry.Items is not { } items) || items.Any(String.IsNullOrWhiteSpace))
                {
                    diagnostics.Add(CreateInvalidValue(entry, path));
                    continue;
                }

                exclude.AddRange(items.Select(static x => new GlobPattern(x)));
                values[entry.Key] = CreateFileValue(entry, path);
                continue;
            }

            if (((group is null) && entry.Key.Contains(ConfigurationKeys.Separator, StringComparison.Ordinal)) || !ValueKinds.TryGetValue(entry.Key, out var kinds))
            {
                diagnostics.Add(ConfigurationFileReader.CreateError(DiagnosticCodes.InvalidConfiguration, $"Unknown key '{entry.Key}'.", path, entry.Line));
                continue;
            }

            if (!kinds.Contains(entry.Kind))
            {
                diagnostics.Add(CreateInvalidValue(entry, path));
                continue;
            }

            values[entry.Key] = CreateFileValue(entry, path);
        }
    }

    private static FormatterOptions CreateOptions(Dictionary<string, ResolvedValue> values, List<Diagnostic> diagnostics)
    {
        var defaults = FormatterOptions.Default;

        var indentSizeValue = values[ConfigurationKeys.IndentSize];
        var indentSize = ParseNumber(indentSizeValue, 1, defaults.IndentSize, diagnostics, FormatterOptions.MaxSpaceCount);

        var tabWidthValue = values[ConfigurationKeys.TabWidth];
        if ((tabWidthValue.Origin == OptionOrigin.Default) && (indentSizeValue.Origin != OptionOrigin.Default))
        {
            tabWidthValue = tabWidthValue with { Value = FormatNumber(indentSize) };
            values[ConfigurationKeys.TabWidth] = tabWidthValue;
        }

        var tabWidth = ParseNumber(tabWidthValue, 1, defaults.TabWidth, diagnostics, FormatterOptions.MaxSpaceCount);

        return new FormatterOptions
        {
            IndentStyle = ParseName(values[ConfigurationKeys.IndentStyle], IndentStyles, defaults.IndentStyle, diagnostics),
            IndentSize = indentSize,
            TabWidth = tabWidth,
            EndOfLine = ParseNullableName(values[ConfigurationKeys.EndOfLine], EndOfLines, diagnostics),
            Encoding = ParseNullableName(values[ConfigurationKeys.Encoding], Encodings, diagnostics),
            InsertFinalNewline = ParseNullableName(values[ConfigurationKeys.InsertFinalNewline], Booleans, diagnostics),
            MaxBlankLines = ParseNullableNumber(values[ConfigurationKeys.MaxBlankLines], 0, diagnostics),
            MaxLineLength = ParseNullableNumber(values[ConfigurationKeys.MaxLineLength], 1, diagnostics),
            IndentComments = ParseName(values[ConfigurationKeys.IndentComments], Booleans, defaults.IndentComments, diagnostics),
            KeywordCase = ParseName(values[ConfigurationKeys.KeywordCase], LetterCases, defaults.KeywordCase, diagnostics),
            FunctionCase = ParseName(values[ConfigurationKeys.FunctionCase], LetterCases, defaults.FunctionCase, diagnostics),
            DataTypeCase = ParseName(values[ConfigurationKeys.DataTypeCase], LetterCases, defaults.DataTypeCase, diagnostics),
            IdentifierCase = ParseName(values[ConfigurationKeys.IdentifierCase], LetterCases, defaults.IdentifierCase, diagnostics),
            ExtraKeywords = ParseWords(values[ConfigurationKeys.ExtraKeywords], diagnostics),
            IgnoredKeywords = ParseWords(values[ConfigurationKeys.IgnoredKeywords], diagnostics),
            BreakStatements = ParseName(values[ConfigurationKeys.BreakStatements], StatementModes, defaults.BreakStatements, diagnostics),
            ClauseBodyPosition = ParseName(values[ConfigurationKeys.ClauseBodyPosition], BodyPositions, defaults.ClauseBodyPosition, diagnostics),
            LimitValuePosition = ParseName(values[ConfigurationKeys.LimitValuePosition], LinePositions, defaults.LimitValuePosition, diagnostics),
            BreakListItems = ParseName(values[ConfigurationKeys.BreakListItems], StatementModes, defaults.BreakListItems, diagnostics),
            CommaPosition = ParseName(values[ConfigurationKeys.CommaPosition], TokenPositions, defaults.CommaPosition, diagnostics),
            BreakConditions = ParseName(values[ConfigurationKeys.BreakConditions], StatementModes, defaults.BreakConditions, diagnostics),
            LogicalOperatorPosition = ParseName(values[ConfigurationKeys.LogicalOperatorPosition], TokenPositions, defaults.LogicalOperatorPosition, diagnostics),
            AddConditionParentheses = ParseName(values[ConfigurationKeys.AddConditionParentheses], ParenthesesModes, defaults.AddConditionParentheses, diagnostics),
            BreakParentheses = ParseName(values[ConfigurationKeys.BreakParentheses], ParenthesisModes, defaults.BreakParentheses, diagnostics),
            FunctionArgumentsClosePosition = ParseName(values[ConfigurationKeys.FunctionArgumentsClosePosition], EndPositions, defaults.FunctionArgumentsClosePosition, diagnostics),
            ConditionParenthesisContentPosition = ParseName(values[ConfigurationKeys.ConditionParenthesisContentPosition], ContentPositions, defaults.ConditionParenthesisContentPosition, diagnostics),
            ConditionParenthesisClosePosition = ParseName(values[ConfigurationKeys.ConditionParenthesisClosePosition], EndPositions, defaults.ConditionParenthesisClosePosition, diagnostics),
            AlignConditionParenthesisContent = ParseName(values[ConfigurationKeys.AlignConditionParenthesisContent], Booleans, defaults.AlignConditionParenthesisContent, diagnostics),
            BreakCaseExpressions = ParseName(values[ConfigurationKeys.BreakCaseExpressions], CaseModes, defaults.BreakCaseExpressions, diagnostics),
            CaseExpressionPosition = ParseName(values[ConfigurationKeys.CaseExpressionPosition], LinePositions, defaults.CaseExpressionPosition, diagnostics),
            BreakJoinConditions = ParseName(values[ConfigurationKeys.BreakJoinConditions], JoinModes, defaults.BreakJoinConditions, diagnostics),
            JoinOnPosition = ParseName(values[ConfigurationKeys.JoinOnPosition], TokenPositions, defaults.JoinOnPosition, diagnostics),
            IndentJoins = ParseName(values[ConfigurationKeys.IndentJoins], Booleans, defaults.IndentJoins, diagnostics),
            BreakSubqueries = ParseName(values[ConfigurationKeys.BreakSubqueries], StatementModes, defaults.BreakSubqueries, diagnostics),
            SubqueryOpenPosition = ParseName(values[ConfigurationKeys.SubqueryOpenPosition], LinePositions, defaults.SubqueryOpenPosition, diagnostics),
            DerivedTableClosePosition = ParseName(values[ConfigurationKeys.DerivedTableClosePosition], ClosePositions, defaults.DerivedTableClosePosition, diagnostics),
            CteNamePosition = ParseName(values[ConfigurationKeys.CteNamePosition], LinePositions, defaults.CteNamePosition, diagnostics),
            IndentCteNames = ParseName(values[ConfigurationKeys.IndentCteNames], Booleans, defaults.IndentCteNames, diagnostics),
            IndentCteQueries = ParseName(values[ConfigurationKeys.IndentCteQueries], Booleans, defaults.IndentCteQueries, diagnostics),
            MaxInsertLineLength = ParseNullableNumber(values[ConfigurationKeys.MaxInsertLineLength], 1, diagnostics),
            BreakInsertStatements = ParseName(values[ConfigurationKeys.BreakInsertStatements], InsertStatementModes, defaults.BreakInsertStatements, diagnostics),
            BreakInsertLists = ParseName(values[ConfigurationKeys.BreakInsertLists], InsertModes, defaults.BreakInsertLists, diagnostics),
            InsertColumnsPosition = ParseName(values[ConfigurationKeys.InsertColumnsPosition], LinePositions, defaults.InsertColumnsPosition, diagnostics),
            InsertValuesPosition = ParseName(values[ConfigurationKeys.InsertValuesPosition], LinePositions, defaults.InsertValuesPosition, diagnostics),
            BreakInsertMultiRowColumns = ParseName(values[ConfigurationKeys.BreakInsertMultiRowColumns], InsertModes, defaults.BreakInsertMultiRowColumns, diagnostics),
            InsertMultiRowColumnsPosition = ParseName(values[ConfigurationKeys.InsertMultiRowColumnsPosition], LinePositions, defaults.InsertMultiRowColumnsPosition, diagnostics),
            AlignColumnDefinitions = ParseName(values[ConfigurationKeys.AlignColumnDefinitions], Booleans, defaults.AlignColumnDefinitions, diagnostics),
            BreakDirectives = ParseName(values[ConfigurationKeys.BreakDirectives], DirectiveModes, defaults.BreakDirectives, diagnostics),
            IndentDirectives = ParseName(values[ConfigurationKeys.IndentDirectives], Booleans, defaults.IndentDirectives, diagnostics)
        };
    }

    private static bool IsExcluded(string configurationPath, string filePath, List<GlobPattern> exclude)
    {
        if (exclude.Count == 0)
        {
            return false;
        }

        var relativePath = Path.GetRelativePath(Path.GetDirectoryName(configurationPath)!, filePath);
        return exclude.Any(x => x.IsMatch(relativePath));
    }

    private static List<Diagnostic> OrderByLine(List<Diagnostic> diagnostics) =>
        diagnostics.Count > 1 ? diagnostics.OrderBy(static x => x.Location?.Line ?? 0).ToList() : diagnostics;

    private static T ParseName<T>(ResolvedValue value, IEnumerable<(string Name, T Value)> table, T fallback, List<Diagnostic> diagnostics)
    {
        foreach (var (name, result) in table)
        {
            if (name.Equals(value.Value, StringComparison.Ordinal))
            {
                return result;
            }
        }

        diagnostics.Add(CreateInvalidValue(value));
        return fallback;
    }

    private static T? ParseNullableName<T>(ResolvedValue value, IEnumerable<(string Name, T Value)> table, List<Diagnostic> diagnostics)
        where T : struct =>
        value.Kind == OptionValueKind.Null ? null : ParseName(value, table, default(T), diagnostics);

    private static IReadOnlyList<string> ParseWords(ResolvedValue value, List<Diagnostic> diagnostics)
    {
        var words = value.Items ?? [];
        if (!words.All(SqlScanner.IsWord))
        {
            diagnostics.Add(CreateInvalidValue(value));
        }

        return words;
    }

    private static int ParseNumber(ResolvedValue value, int minimum, int fallback, List<Diagnostic> diagnostics, int maximum = Int32.MaxValue)
    {
        if (Int32.TryParse(value.Value, NumberStyles.None, CultureInfo.InvariantCulture, out var number) && (number >= minimum) && (number <= maximum))
        {
            return number;
        }

        diagnostics.Add(CreateInvalidValue(value));
        return fallback;
    }

    private static int? ParseNullableNumber(ResolvedValue value, int minimum, List<Diagnostic> diagnostics) =>
        value.Kind == OptionValueKind.Null ? null : ParseNumber(value, minimum, minimum, diagnostics);

    private static Diagnostic CreateInvalidValue(ResolvedValue value) =>
        ConfigurationFileReader.CreateError(DiagnosticCodes.InvalidConfiguration, $"Invalid value '{value.Value}' for '{value.Key}'.", value.Path, value.Line);

    private static Diagnostic CreateInvalidValue(ConfigurationEntry entry, string path) =>
        ConfigurationFileReader.CreateError(DiagnosticCodes.InvalidConfiguration, $"Invalid value '{entry.Value}' for '{entry.Key}'.", path, entry.Line);

    private static string GetName<T>(IEnumerable<(string Name, T Value)> table, T value) =>
        table.First(x => EqualityComparer<T>.Default.Equals(x.Value, value)).Name;

    private static string FormatNumber(int? value) => value?.ToString(CultureInfo.InvariantCulture) ?? Null;
}
