namespace BeaverKnife.FormatSql.Core.Configuration;

using System.Text;

using BeaverKnife.FormatSql.Core.Diagnostics;
using BeaverKnife.FormatSql.Core.Options;

public sealed class OptionsResolverTests
{
    private static readonly string[] Names = ["always", "ifWritten", "ifMultipleWhen", "ifMultiline", "ifLong", "never", "sameLine", "nextLine", "preserve", "multiline", "upper", "lower", "leading", "trailing", "outer", "inner"];

    [Fact]
    public void DefaultsAreUsedWithoutSettings()
    {
        using var temp = new TempDirectory();

        var result = OptionsResolver.Resolve(temp.Combine("Query.sql"));

        Assert.Empty(result.Diagnostics);
        Assert.Equal(FormatterOptions.Default, result.Options);
        Assert.Null(result.ConfigurationPath);
        Assert.False(result.IsExcluded);
        Assert.All(result.Values, static x => Assert.Equal(OptionOrigin.Default, x.Origin));
        Assert.Equal(ConfigurationKeys.All, result.Values.Select(static x => x.Key));
    }

    [Fact]
    public void AllKeysAreApplied()
    {
        using var temp = new TempDirectory();
        temp.Write(ConfigurationKeys.FileName, """
            {
              "$schema": "https://example.com/format-sql.schema.json",
              "exclude": [],
              "indentStyle": "tab",
              "indentSize": 2,
              "tabWidth": 8,
              "endOfLine": "lf",
              "encoding": "utf-8",
              "insertFinalNewline": true,
              "maxBlankLines": 2,
              "maxLineLength": 120,
              "indentComments": false,
              "letterCase": {
                "keywords": "lower",
                "functions": "upper",
                "dataTypes": "lower",
                "identifiers": "upper",
                "extraKeywords": [ "FALSE", "true" ],
                "ignoredKeywords": [ "Output" ]
              },
              "statements": {
                "break": "always"
              },
              "clauses": {
                "bodyPosition": "nextLine",
                "limitValuePosition": "nextLine"
              },
              "lists": {
                "break": "ifLong",
                "commaPosition": "leading"
              },
              "conditions": {
                "break": "ifWritten",
                "logicalOperatorPosition": "trailing",
                "addParentheses": "ifOr"
              },
              "parentheses": {
                "break": "ifWritten",
                "functionArgumentsClosePosition": "sameLine",
                "conditionContentPosition": "sameLine",
                "conditionClosePosition": "sameLine",
                "alignConditionContent": true
              },
              "caseExpressions": {
                "break": "ifMultipleWhen",
                "position": "nextLine"
              },
              "joins": {
                "breakBeforeCondition": "ifLong",
                "onPosition": "trailing",
                "indent": true
              },
              "subqueries": {
                "break": "ifLong",
                "openPosition": "nextLine",
                "derivedTableClosePosition": "inner"
              },
              "ctes": {
                "namePosition": "nextLine",
                "indentNames": false,
                "indentQueries": false
              },
              "insert": {
                "maxLineLength": 100,
                "breakSingleLineValuesStatements": "ifLong",
                "breakLists": "never",
                "columnsPosition": "nextLine",
                "valuesPosition": "nextLine",
                "breakMultiRowColumns": "ifWritten",
                "multiRowColumnsPosition": "nextLine"
              },
              "createTable": {
                "alignColumnDefinitions": true
              },
              "directives": {
                "break": "ifWritten",
                "indent": true
              }
            }
            """);

        var result = OptionsResolver.Resolve(temp.Combine("Query.sql"));

        Assert.Empty(result.Diagnostics);
        var expected = new FormatterOptions
        {
            IndentStyle = IndentStyle.Tab,
            IndentSize = 2,
            TabWidth = 8,
            EndOfLine = EndOfLine.Lf,
            Encoding = FileEncoding.Utf8,
            InsertFinalNewline = true,
            MaxBlankLines = 2,
            MaxLineLength = 120,
            IndentComments = false,
            KeywordCase = LetterCase.Lower,
            FunctionCase = LetterCase.Upper,
            DataTypeCase = LetterCase.Lower,
            IdentifierCase = LetterCase.Upper,
            BreakStatements = BreakMode.Always,
            ClauseBodyPosition = BodyPosition.NextLine,
            LimitValuePosition = LinePosition.NextLine,
            BreakListItems = BreakMode.IfLong,
            CommaPosition = TokenPosition.Leading,
            BreakConditions = BreakMode.IfWritten,
            LogicalOperatorPosition = TokenPosition.Trailing,
            AddConditionParentheses = ConditionParentheses.IfOr,
            BreakParentheses = BreakMode.IfWritten,
            FunctionArgumentsClosePosition = EndPosition.SameLine,
            ConditionParenthesisContentPosition = ContentPosition.SameLine,
            ConditionParenthesisClosePosition = EndPosition.SameLine,
            AlignConditionParenthesisContent = true,
            BreakCaseExpressions = BreakMode.IfMultipleWhen,
            CaseExpressionPosition = LinePosition.NextLine,
            BreakJoinConditions = BreakMode.IfLong,
            JoinOnPosition = TokenPosition.Trailing,
            IndentJoins = true,
            BreakSubqueries = BreakMode.IfLong,
            SubqueryOpenPosition = LinePosition.NextLine,
            DerivedTableClosePosition = ClosePosition.Inner,
            CteNamePosition = LinePosition.NextLine,
            IndentCteNames = false,
            IndentCteQueries = false,
            MaxInsertLineLength = 100,
            BreakInsertStatements = BreakMode.IfLong,
            BreakInsertLists = BreakMode.Never,
            InsertColumnsPosition = LinePosition.NextLine,
            InsertValuesPosition = LinePosition.NextLine,
            BreakInsertMultiRowColumns = BreakMode.IfWritten,
            InsertMultiRowColumnsPosition = LinePosition.NextLine,
            AlignColumnDefinitions = true,
            BreakDirectives = BreakMode.IfWritten,
            IndentDirectives = true
        };
        Assert.NotNull(result.Options);
        Assert.Equal(expected, result.Options with { ExtraKeywords = [], IgnoredKeywords = [] });
        Assert.Equal(["FALSE", "true"], result.Options.ExtraKeywords);
        Assert.Equal(["Output"], result.Options.IgnoredKeywords);
    }

    [Theory]
    [InlineData("\"lf\"", "\"utf-8\"", "true", EndOfLine.Lf, FileEncoding.Utf8, true)]
    [InlineData("\"crlf\"", "\"utf-8-bom\"", "false", EndOfLine.CrLf, FileEncoding.Utf8Bom, false)]
    [InlineData("null", "\"utf-16le\"", "null", null, FileEncoding.Utf16Le, null)]
    [InlineData("null", "\"utf-16be\"", "null", null, FileEncoding.Utf16Be, null)]
    [InlineData("null", "null", "null", null, null, null)]
    public void FileKeysAreApplied(string endOfLine, string encoding, string insertFinalNewline, EndOfLine? expectedEndOfLine, FileEncoding? expectedEncoding, bool? expectedInsertFinalNewline)
    {
        using var temp = new TempDirectory();
        temp.Write(ConfigurationKeys.FileName, $$"""{ "endOfLine": {{endOfLine}}, "encoding": {{encoding}}, "insertFinalNewline": {{insertFinalNewline}} }""");

        var result = OptionsResolver.Resolve(temp.Combine("Query.sql"));

        Assert.Empty(result.Diagnostics);
        Assert.Equal(FormatterOptions.Default with { EndOfLine = expectedEndOfLine, Encoding = expectedEncoding, InsertFinalNewline = expectedInsertFinalNewline }, result.Options);
    }

    [Theory]
    [InlineData(ConfigurationKeys.KeywordCase, "upper", "lower", "preserve")]
    [InlineData(ConfigurationKeys.FunctionCase, "upper", "lower", "preserve")]
    [InlineData(ConfigurationKeys.DataTypeCase, "upper", "lower", "preserve")]
    [InlineData(ConfigurationKeys.IdentifierCase, "upper", "lower", "preserve")]
    [InlineData(ConfigurationKeys.BreakStatements, "always", "ifWritten", "ifLong")]
    [InlineData(ConfigurationKeys.ClauseBodyPosition, "sameLine", "nextLine", "ifMultiline")]
    [InlineData(ConfigurationKeys.LimitValuePosition, "sameLine", "nextLine")]
    [InlineData(ConfigurationKeys.BreakListItems, "always", "ifWritten", "ifLong")]
    [InlineData(ConfigurationKeys.CommaPosition, "leading", "trailing")]
    [InlineData(ConfigurationKeys.BreakConditions, "always", "ifWritten", "ifLong")]
    [InlineData(ConfigurationKeys.LogicalOperatorPosition, "leading", "trailing")]
    [InlineData(ConfigurationKeys.AddConditionParentheses, "never", "ifOr", "always")]
    [InlineData(ConfigurationKeys.BreakParentheses, "ifWritten", "ifLong")]
    [InlineData(ConfigurationKeys.FunctionArgumentsClosePosition, "sameLine", "nextLine", "ifWritten")]
    [InlineData(ConfigurationKeys.ConditionParenthesisContentPosition, "sameLine", "nextLine", "ifWritten")]
    [InlineData(ConfigurationKeys.ConditionParenthesisClosePosition, "sameLine", "nextLine", "ifWritten")]
    [InlineData(ConfigurationKeys.BreakCaseExpressions, "always", "ifWritten", "ifMultipleWhen", "ifLong")]
    [InlineData(ConfigurationKeys.CaseExpressionPosition, "sameLine", "nextLine")]
    [InlineData(ConfigurationKeys.BreakJoinConditions, "always", "ifWritten", "ifMultiline", "ifLong")]
    [InlineData(ConfigurationKeys.JoinOnPosition, "leading", "trailing")]
    [InlineData(ConfigurationKeys.BreakSubqueries, "always", "ifWritten", "ifLong")]
    [InlineData(ConfigurationKeys.SubqueryOpenPosition, "sameLine", "nextLine")]
    [InlineData(ConfigurationKeys.DerivedTableClosePosition, "outer", "inner")]
    [InlineData(ConfigurationKeys.CteNamePosition, "sameLine", "nextLine")]
    [InlineData(ConfigurationKeys.BreakInsertStatements, "ifWritten", "ifLong")]
    [InlineData(ConfigurationKeys.BreakInsertLists, "always", "ifWritten", "ifLong", "never")]
    [InlineData(ConfigurationKeys.InsertColumnsPosition, "sameLine", "nextLine")]
    [InlineData(ConfigurationKeys.InsertValuesPosition, "sameLine", "nextLine")]
    [InlineData(ConfigurationKeys.BreakInsertMultiRowColumns, "always", "ifWritten", "ifLong", "never")]
    [InlineData(ConfigurationKeys.InsertMultiRowColumnsPosition, "sameLine", "nextLine")]
    [InlineData(ConfigurationKeys.BreakDirectives, "always", "ifWritten")]
    public void OnlyNamesOfKeyAreApplied(string key, params string[] names)
    {
        using var temp = new TempDirectory();
        var type = OptionProperty.Get(key)!.PropertyType;
        foreach (var name in Names)
        {
            temp.Write(ConfigurationKeys.FileName, OptionProperty.CreateJson(key, $"\"{name}\""));

            var result = OptionsResolver.Resolve(temp.Combine("Query.sql"));

            Assert.Equal(names.Contains(name) ? OptionProperty.CreateOptions(key, Enum.Parse(type, name, true)) : null, result.Options);
        }
    }

    [Theory]
    [InlineData(ConfigurationKeys.IndentComments)]
    [InlineData(ConfigurationKeys.AlignConditionParenthesisContent)]
    [InlineData(ConfigurationKeys.IndentJoins)]
    [InlineData(ConfigurationKeys.IndentCteNames)]
    [InlineData(ConfigurationKeys.IndentCteQueries)]
    [InlineData(ConfigurationKeys.AlignColumnDefinitions)]
    [InlineData(ConfigurationKeys.IndentDirectives)]
    public void BooleansAreApplied(string key)
    {
        using var temp = new TempDirectory();
        temp.Write("True/" + ConfigurationKeys.FileName, OptionProperty.CreateJson(key, "true"));
        temp.Write("False/" + ConfigurationKeys.FileName, OptionProperty.CreateJson(key, "false"));

        Assert.Equal(OptionProperty.CreateOptions(key, true), OptionsResolver.Resolve(temp.Combine("True/Query.sql")).Options);
        Assert.Equal(OptionProperty.CreateOptions(key, false), OptionsResolver.Resolve(temp.Combine("False/Query.sql")).Options);
    }

    [Theory]
    [InlineData(ConfigurationKeys.MaxBlankLines, "0", 0)]
    [InlineData(ConfigurationKeys.MaxBlankLines, "2147483647", Int32.MaxValue)]
    [InlineData(ConfigurationKeys.MaxBlankLines, "null", null)]
    [InlineData(ConfigurationKeys.MaxLineLength, "1", 1)]
    [InlineData(ConfigurationKeys.MaxLineLength, "2147483647", Int32.MaxValue)]
    [InlineData(ConfigurationKeys.MaxLineLength, "null", null)]
    [InlineData(ConfigurationKeys.MaxInsertLineLength, "1", 1)]
    [InlineData(ConfigurationKeys.MaxInsertLineLength, "2147483647", Int32.MaxValue)]
    [InlineData(ConfigurationKeys.MaxInsertLineLength, "null", null)]
    public void NullableNumbersAreApplied(string key, string value, int? expected)
    {
        using var temp = new TempDirectory();
        temp.Write(ConfigurationKeys.FileName, OptionProperty.CreateJson(key, value));

        var result = OptionsResolver.Resolve(temp.Combine("Query.sql"));

        Assert.Empty(result.Diagnostics);
        Assert.Equal(OptionProperty.CreateOptions(key, expected), result.Options);
    }

    [Theory]
    [InlineData(ConfigurationKeys.ExtraKeywords)]
    [InlineData(ConfigurationKeys.IgnoredKeywords)]
    public void WordsAreApplied(string key)
    {
        using var temp = new TempDirectory();
        var config = temp.Write(ConfigurationKeys.FileName, OptionProperty.CreateJson(key, """[ "go", "Go", "\u540d\u524d", "_a$1#@" ]"""));

        var result = OptionsResolver.Resolve(temp.Combine("Query.sql"));

        Assert.Empty(result.Diagnostics);
        string[] expected = ["go", "Go", "\u540d\u524d", "_a$1#@"];
        Assert.Equal(expected, OptionProperty.Get(key)!.GetValue(result.Options));
        var value = Assert.Single(result.Values, x => x.Key == key);
        Assert.Equal(("[\"go\", \"Go\", \"\u540d\u524d\", \"_a$1#@\"]", OptionOrigin.File, config, 1), (value.Value, value.Origin, value.Path, value.Line));
        Assert.Equal(expected, value.Items);
    }

    [Fact]
    public void DefaultsAreShown()
    {
        using var temp = new TempDirectory();

        var result = OptionsResolver.Resolve(temp.Combine("Query.sql"));

        string[] expected =
        [
            "[]",
            "space", "4", "4", "null", "null", "null", "1", "80", "true",
            "upper", "preserve", "preserve", "preserve", "[]", "[]",
            "ifWritten",
            "ifMultiline", "sameLine",
            "always", "trailing",
            "always", "leading", "never",
            "ifLong", "nextLine", "nextLine", "nextLine", "false",
            "always", "sameLine",
            "ifMultiline", "leading", "false",
            "always", "sameLine", "outer",
            "sameLine", "true", "true",
            "null", "ifWritten", "ifLong", "sameLine", "sameLine", "ifLong", "sameLine",
            "false",
            "always", "false"
        ];
        Assert.Equal(expected, result.Values.Select(static x => x.Value));
    }

    [Fact]
    public void NearestFileIsUsedWithoutMerging()
    {
        using var temp = new TempDirectory();
        temp.Write(ConfigurationKeys.FileName, """{ "indentStyle": "tab", "indentSize": 2 }""");
        var nearest = temp.Write("src/Views/" + ConfigurationKeys.FileName, """{ "endOfLine": "lf" }""");

        var result = OptionsResolver.Resolve(temp.Combine("src/Views/Sub/Query.sql"));

        Assert.Equal(Path.GetFullPath(nearest), result.ConfigurationPath);
        Assert.Equal(FormatterOptions.Default with { EndOfLine = EndOfLine.Lf }, result.Options);
    }

    [Fact]
    public void TabWidthDefaultsToIndentSize()
    {
        using var temp = new TempDirectory();
        temp.Write(ConfigurationKeys.FileName, """{ "indentSize": 3 }""");

        var result = OptionsResolver.Resolve(temp.Combine("Query.sql"));

        Assert.Equal(3, result.Options?.TabWidth);
        var tabWidth = Assert.Single(result.Values, static x => x.Key == ConfigurationKeys.TabWidth);
        Assert.Equal("3", tabWidth.Value);
        Assert.Equal(OptionOrigin.Default, tabWidth.Origin);
    }

    [Fact]
    public void CommentsAndTrailingCommasAreAllowed()
    {
        using var temp = new TempDirectory();
        temp.WriteBytes(ConfigurationKeys.FileName, [0xEF, 0xBB, 0xBF, .. "{\n  // comment\n  \"indentSize\": 2,\n}\n"u8]);

        var result = OptionsResolver.Resolve(temp.Combine("Query.sql"));

        Assert.Empty(result.Diagnostics);
        Assert.Equal(2, result.Options?.IndentSize);
    }

    [Fact]
    public void GroupsAreRead()
    {
        using var temp = new TempDirectory();
        var config = temp.Write(ConfigurationKeys.FileName, "{\n  \"joins\": {},\n  \"insert\": {\n    // comment\n    \"maxLineLength\": 100,\n  },\n  \"maxLineLength\": 120\n}\n");

        var result = OptionsResolver.Resolve(temp.Combine("Query.sql"));

        Assert.Empty(result.Diagnostics);
        Assert.Equal(FormatterOptions.Default with { MaxInsertLineLength = 100, MaxLineLength = 120 }, result.Options);
        ResolvedValue[] expected =
        [
            new(ConfigurationKeys.MaxLineLength, "120", OptionOrigin.File, config, 7) { Kind = OptionValueKind.Number },
            new(ConfigurationKeys.MaxInsertLineLength, "100", OptionOrigin.File, config, 5) { Kind = OptionValueKind.Number }
        ];
        Assert.Equal(expected, result.Values.Where(static x => x.Origin == OptionOrigin.File));
        Assert.Equal(ConfigurationKeys.All, result.Values.Select(static x => x.Key));
    }

    [Fact]
    public void OriginIsReported()
    {
        using var temp = new TempDirectory();
        var config = temp.Write(ConfigurationKeys.FileName, "{\n  \"indentSize\": 2,\n  \"indentStyle\": \"tab\"\n}\n");

        var result = OptionsResolver.Resolve(temp.Combine("Views/Query.sql"));

        var indentStyle = Assert.Single(result.Values, static x => x.Key == ConfigurationKeys.IndentStyle);
        Assert.Equal(new ResolvedValue(ConfigurationKeys.IndentStyle, "tab", OptionOrigin.File, config, 3), indentStyle);
    }

    [Theory]
    [InlineData(ConfigurationKeys.Schema, "1")]
    [InlineData(ConfigurationKeys.Exclude, "\"obj\"")]
    [InlineData(ConfigurationKeys.Exclude, "[1]")]
    [InlineData(ConfigurationKeys.Exclude, "[\"\"]")]
    [InlineData(ConfigurationKeys.Exclude, "null")]
    [InlineData(ConfigurationKeys.IndentStyle, "\"spaces\"")]
    [InlineData(ConfigurationKeys.IndentStyle, "\"Space\"")]
    [InlineData(ConfigurationKeys.IndentStyle, "null")]
    [InlineData(ConfigurationKeys.IndentSize, "0")]
    [InlineData(ConfigurationKeys.IndentSize, "1.5")]
    [InlineData(ConfigurationKeys.IndentSize, "101")]
    [InlineData(ConfigurationKeys.IndentSize, "2147483648")]
    [InlineData(ConfigurationKeys.IndentSize, "\"2\"")]
    [InlineData(ConfigurationKeys.IndentSize, "null")]
    [InlineData(ConfigurationKeys.TabWidth, "-1")]
    [InlineData(ConfigurationKeys.TabWidth, "101")]
    [InlineData(ConfigurationKeys.EndOfLine, "\"cr\"")]
    [InlineData(ConfigurationKeys.EndOfLine, "\"null\"")]
    [InlineData(ConfigurationKeys.EndOfLine, "true")]
    [InlineData(ConfigurationKeys.Encoding, "\"shift_jis\"")]
    [InlineData(ConfigurationKeys.Encoding, "\"UTF-8\"")]
    [InlineData(ConfigurationKeys.Encoding, "{}")]
    [InlineData(ConfigurationKeys.InsertFinalNewline, "\"true\"")]
    [InlineData(ConfigurationKeys.InsertFinalNewline, "1")]
    [InlineData(ConfigurationKeys.MaxBlankLines, "-1")]
    [InlineData(ConfigurationKeys.MaxBlankLines, "\"1\"")]
    [InlineData(ConfigurationKeys.MaxBlankLines, "2147483648")]
    [InlineData(ConfigurationKeys.MaxLineLength, "0")]
    [InlineData(ConfigurationKeys.MaxLineLength, "1.5")]
    [InlineData(ConfigurationKeys.MaxLineLength, "\"80\"")]
    [InlineData(ConfigurationKeys.MaxLineLength, "2147483648")]
    [InlineData(ConfigurationKeys.IndentComments, "\"true\"")]
    [InlineData(ConfigurationKeys.IndentComments, "null")]
    [InlineData(ConfigurationKeys.KeywordCase, "\"Upper\"")]
    [InlineData(ConfigurationKeys.KeywordCase, "null")]
    [InlineData(ConfigurationKeys.FunctionCase, "\"capitalize\"")]
    [InlineData(ConfigurationKeys.DataTypeCase, "true")]
    [InlineData(ConfigurationKeys.IdentifierCase, "[]")]
    [InlineData(ConfigurationKeys.ExtraKeywords, "\"go\"")]
    [InlineData(ConfigurationKeys.ExtraKeywords, "null")]
    [InlineData(ConfigurationKeys.ExtraKeywords, "[ \"go\", 1 ]")]
    [InlineData(ConfigurationKeys.ExtraKeywords, "[ \"go\", \"GROUP BY\" ]")]
    [InlineData(ConfigurationKeys.IgnoredKeywords, "{}")]
    [InlineData(ConfigurationKeys.IgnoredKeywords, "[ \"\" ]")]
    [InlineData(ConfigurationKeys.IgnoredKeywords, "[ \"dbo.Name\" ]")]
    [InlineData(ConfigurationKeys.BreakStatements, "\"ifMultiline\"")]
    [InlineData(ConfigurationKeys.BreakStatements, "true")]
    [InlineData(ConfigurationKeys.ClauseBodyPosition, "\"always\"")]
    [InlineData(ConfigurationKeys.CommaPosition, "\"end\"")]
    [InlineData(ConfigurationKeys.AddConditionParentheses, "true")]
    [InlineData(ConfigurationKeys.AddConditionParentheses, "\"ifLong\"")]
    [InlineData(ConfigurationKeys.BreakParentheses, "\"always\"")]
    [InlineData(ConfigurationKeys.ConditionParenthesisContentPosition, "\"ifMultiline\"")]
    [InlineData(ConfigurationKeys.IndentJoins, "1")]
    [InlineData(ConfigurationKeys.MaxInsertLineLength, "0")]
    [InlineData(ConfigurationKeys.MaxInsertLineLength, "1.5")]
    [InlineData(ConfigurationKeys.MaxInsertLineLength, "\"80\"")]
    [InlineData(ConfigurationKeys.MaxInsertLineLength, "2147483648")]
    [InlineData(ConfigurationKeys.BreakInsertStatements, "\"always\"")]
    [InlineData(ConfigurationKeys.BreakInsertLists, "\"preserve\"")]
    [InlineData(ConfigurationKeys.BreakInsertMultiRowColumns, "\"preserve\"")]
    [InlineData(ConfigurationKeys.AlignColumnDefinitions, "\"always\"")]
    [InlineData(ConfigurationKeys.BreakDirectives, "\"never\"")]
    public void InvalidValueIsConfigurationError(string key, string value)
    {
        using var temp = new TempDirectory();
        var config = temp.Write(ConfigurationKeys.FileName, "// comment\n\n" + OptionProperty.CreateJson(key, value));

        var result = OptionsResolver.Resolve(temp.Combine("Query.sql"));

        Assert.Null(result.Options);
        var diagnostic = Assert.Single(result.Diagnostics);
        Assert.Equal(DiagnosticCodes.InvalidConfiguration, diagnostic.Code);
        Assert.Equal(DiagnosticSeverity.Error, diagnostic.Severity);
        Assert.Null(diagnostic.Line);
        Assert.Equal(new DiagnosticLocation(config, 3, null), diagnostic.Location);
        Assert.StartsWith("Invalid value '", diagnostic.Message, StringComparison.Ordinal);
        Assert.EndsWith($"' for '{key}'.", diagnostic.Message, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("{\n  \"indent\": \"tab\"\n}", 2, "Unknown key 'indent'.")]
    [InlineData("{\n  \"IndentSize\": 2\n}", 2, "Unknown key 'IndentSize'.")]
    [InlineData("{\n  \"indentSize\": 2,\n  \"indentSize\": 3\n}", 3, "Duplicate key 'indentSize'.")]
    [InlineData("{\n  \"indentSize\": 2\n  \"tabWidth\": 3\n}", 3, "The configuration file is not valid JSON.")]
    [InlineData("[]", 1, "The configuration file must contain a JSON object.")]
    [InlineData("{\n  \"insert\": {\n    \"foo\": 1\n  }\n}", 3, "Unknown key 'insert.foo'.")]
    [InlineData("{\n  \"insert\": {\n    \"$schema\": \"\"\n  }\n}", 3, "Unknown key 'insert.$schema'.")]
    [InlineData("{\n  \"insert\": {\n    \"indentSize\": 2\n  }\n}", 3, "Unknown key 'insert.indentSize'.")]
    [InlineData("{\n  \"inserts\": {\n    \"maxLineLength\": 1\n  }\n}", 2, "Unknown key 'inserts'.")]
    [InlineData("{\n  \"insert.maxLineLength\": 1\n}", 2, "Unknown key 'insert.maxLineLength'.")]
    [InlineData("{\n  \"breakParentheses\": \"ifLong\"\n}", 2, "Unknown key 'breakParentheses'.")]
    [InlineData("{\n  \"insert\": {\n    \"maxLineLength\": 1,\n    \"max\\u004cineLength\": 2\n  }\n}", 4, "Duplicate key 'insert.maxLineLength'.")]
    [InlineData("{\n  \"insert\": {},\n  \"insert\": {\n    \"foo\": 1\n  }\n}", 3, "Duplicate key 'insert'.")]
    [InlineData("{\n  \"insert\": null\n}", 2, "Invalid value 'null' for 'insert'.")]
    [InlineData("{\n  \"insert\": \"always\"\n}", 2, "Invalid value 'always' for 'insert'.")]
    [InlineData("{\n  \"insert\": []\n}", 2, "Invalid value '[]' for 'insert'.")]
    [InlineData("{\n  \"insert\": {\n    \"maxLineLength\": { \"foo\": 1 }\n  }\n}", 3, "Invalid value '{...}' for 'insert.maxLineLength'.")]
    [InlineData("{\n  \"indentSize\": { \"foo\": 1 }\n}", 2, "Invalid value '{...}' for 'indentSize'.")]
    [InlineData("{\n  \"insert\": {\n    \"maxLineLength\": 1\n    \"foo\": 1\n  }\n}", 4, "The configuration file is not valid JSON.")]
    public void InvalidFileIsConfigurationError(string content, int line, string message)
    {
        using var temp = new TempDirectory();
        var config = temp.Write(ConfigurationKeys.FileName, content);

        var result = OptionsResolver.Resolve(temp.Combine("Query.sql"));

        Assert.Null(result.Options);
        var diagnostic = Assert.Single(result.Diagnostics);
        Assert.Equal(DiagnosticCodes.InvalidConfiguration, diagnostic.Code);
        Assert.Equal(new DiagnosticLocation(config, line, null), diagnostic.Location);
        Assert.Equal(message, diagnostic.Message);
    }

    [Theory]
    [InlineData("{\n  \"exclude\": [ \"\u00e9\" ]\n}", "The configuration file is not UTF-8.")]
    [InlineData("{\n  \"\u00e9\": 1\n}", "The configuration file is not UTF-8.")]
    [InlineData("{\n  \"exclude\": [ \"\\ud800\" ]\n}", "The configuration file is not valid JSON.")]
    public void InvalidTextIsConfigurationError(string content, string message)
    {
        using var temp = new TempDirectory();
        var config = temp.WriteBytes(ConfigurationKeys.FileName, Encoding.Latin1.GetBytes(content));

        var result = OptionsResolver.Resolve(temp.Combine("Query.sql"));

        Assert.Null(result.Options);
        var diagnostic = Assert.Single(result.Diagnostics);
        Assert.Equal(DiagnosticCodes.InvalidConfiguration, diagnostic.Code);
        Assert.Equal(new DiagnosticLocation(config, null, null), diagnostic.Location);
        Assert.Equal(message, diagnostic.Message);
    }

    [Fact]
    public void ContentAfterObjectIsConfigurationError()
    {
        using var temp = new TempDirectory();
        var config = temp.Write(ConfigurationKeys.FileName, "{}\n{}");

        var result = OptionsResolver.Resolve(temp.Combine("Query.sql"));

        Assert.Null(result.Options);
        var diagnostic = Assert.Single(result.Diagnostics);
        Assert.Equal(DiagnosticCodes.InvalidConfiguration, diagnostic.Code);
        Assert.Equal(new DiagnosticLocation(config, 2, null), diagnostic.Location);
    }

    [Fact]
    public void DiagnosticsAreOrderedByLine()
    {
        using var temp = new TempDirectory();
        temp.Write(ConfigurationKeys.FileName, "{\n  \"tabWidth\": 0,\n  \"indentStyle\": \"tabs\",\n  \"indent\": \"none\",\n  \"indentSize\": 0\n}\n");

        var result = OptionsResolver.Resolve(temp.Combine("Query.sql"));

        Assert.Null(result.Options);
        Assert.Equal([2, 3, 4, 5], result.Diagnostics.Select(static x => x.Location?.Line));
    }

    [Theory]
    [InlineData("Generated/Query.sql", true)]
    [InlineData("Views/Generated/Query.sql", true)]
    [InlineData("Views/Query.g.sql", true)]
    [InlineData("Legacy/Old/Query.sql", true)]
    [InlineData("Views/Legacy/Old/Query.sql", false)]
    [InlineData("Views/Query.sql", false)]
    public void ExcludeIsRelativeToConfigurationFile(string relativePath, bool excluded)
    {
        using var temp = new TempDirectory();
        temp.Write(ConfigurationKeys.FileName, """{ "exclude": [ "Generated", "**/*.g.sql", "Legacy/Old" ] }""");

        var result = OptionsResolver.Resolve(temp.Combine(relativePath));

        Assert.Equal(excluded, result.IsExcluded);
        Assert.Equal(["Generated", "**/*.g.sql", "Legacy/Old"], result.Exclude);
        var value = Assert.Single(result.Values, static x => x.Key == ConfigurationKeys.Exclude);
        Assert.Equal("[\"Generated\", \"**/*.g.sql\", \"Legacy/Old\"]", value.Value);
        Assert.Equal(result.Exclude, value.Items);
    }

    [Fact]
    public void ChangedSettingsAreReflected()
    {
        using var temp = new TempDirectory();
        temp.Write(ConfigurationKeys.FileName, """{ "indentSize": 2 }""");
        var file = temp.Combine("Query.sql");

        var first = OptionsResolver.Resolve(file);
        temp.Write(ConfigurationKeys.FileName, """{ "indentSize": 6 }""");
        var second = OptionsResolver.Resolve(file);

        Assert.Equal(2, first.Options?.IndentSize);
        Assert.Equal(6, second.Options?.IndentSize);
    }
}
