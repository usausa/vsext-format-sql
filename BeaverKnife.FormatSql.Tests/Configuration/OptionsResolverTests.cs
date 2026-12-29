namespace BeaverKnife.FormatSql.Core.Configuration;

using System.Text;

using BeaverKnife.FormatSql.Core.Diagnostics;
using BeaverKnife.FormatSql.Core.Options;

public sealed class OptionsResolverTests
{
    private static readonly string[] Names = ["always", "ifWritten", "ifMultiple", "ifMultiline", "ifLong", "never", "sameLine", "nextLine", "preserve", "multiline", "upper", "lower", "leading", "trailing", "outer", "inner"];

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
        Assert.Equal(ConfigurationKeys.All.Append(ConfigurationKeys.Exclude), result.Values.Select(static x => x.Key));
    }

    [Fact]
    public void AllKeysAreApplied()
    {
        using var temp = new TempDirectory();
        temp.Write(ConfigurationKeys.FileName, """
            {
              "$schema": "https://example.com/format-sql.schema.json",
              "indentStyle": "tab",
              "indentSize": 2,
              "tabWidth": 8,
              "endOfLine": "lf",
              "encoding": "utf-8",
              "insertFinalNewline": true,
              "maxBlankLines": 2,
              "indentComments": false,
              "maxLineLength": 120,
              "keywordCase": "lower",
              "functionCase": "upper",
              "dataTypeCase": "lower",
              "identifierCase": "upper",
              "extraKeywords": [ "FALSE", "true" ],
              "ignoredKeywords": [ "Output" ],
              "breakStatements": "always",
              "clauseBodyPosition": "nextLine",
              "limitValuePosition": "nextLine",
              "breakListItems": "ifLong",
              "commaPosition": "leading",
              "breakConditions": "ifWritten",
              "logicalOperatorPosition": "trailing",
              "breakJoinConditions": "ifLong",
              "joinOnPosition": "trailing",
              "indentJoins": true,
              "breakSubqueries": "ifLong",
              "subqueryOpenPosition": "nextLine",
              "derivedTableClosePosition": "inner",
              "withNamePosition": "nextLine",
              "indentWithNames": false,
              "indentWithQueries": false,
              "breakCase": "ifMultiple",
              "casePosition": "nextLine",
              "breakParentheses": "ifWritten",
              "functionClosePosition": "sameLine",
              "parenthesisContentPosition": "sameLine",
              "parenthesisClosePosition": "sameLine",
              "alignParenthesisContent": true,
              "addConditionParentheses": "ifOr",
              "maxInsertLineLength": 100,
              "breakInsertStatements": "ifLong",
              "breakInsertLists": "never",
              "insertColumnsPosition": "nextLine",
              "insertValuesPosition": "nextLine",
              "breakInsertMultiRowColumns": "ifWritten",
              "insertMultiRowColumnsPosition": "nextLine",
              "alignColumnDefinitions": true,
              "breakDirectives": "ifWritten",
              "indentDirectives": true,
              "exclude": []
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
            IndentComments = false,
            MaxLineLength = 120,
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
            BreakJoinConditions = BreakMode.IfLong,
            JoinOnPosition = TokenPosition.Trailing,
            IndentJoins = true,
            BreakSubqueries = BreakMode.IfLong,
            SubqueryOpenPosition = LinePosition.NextLine,
            DerivedTableClosePosition = ClosePosition.Inner,
            WithNamePosition = LinePosition.NextLine,
            IndentWithNames = false,
            IndentWithQueries = false,
            BreakCase = BreakMode.IfMultiple,
            CasePosition = LinePosition.NextLine,
            BreakParentheses = BreakMode.IfWritten,
            FunctionClosePosition = LinePosition.SameLine,
            ParenthesisContentPosition = ContentPosition.SameLine,
            ParenthesisClosePosition = EndPosition.SameLine,
            AlignParenthesisContent = true,
            AddConditionParentheses = ConditionParentheses.IfOr,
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
    [InlineData(ConfigurationKeys.BreakJoinConditions, "always", "ifWritten", "ifMultiline", "ifLong")]
    [InlineData(ConfigurationKeys.JoinOnPosition, "leading", "trailing")]
    [InlineData(ConfigurationKeys.BreakSubqueries, "always", "ifWritten", "ifLong")]
    [InlineData(ConfigurationKeys.SubqueryOpenPosition, "sameLine", "nextLine")]
    [InlineData(ConfigurationKeys.DerivedTableClosePosition, "outer", "inner")]
    [InlineData(ConfigurationKeys.WithNamePosition, "sameLine", "nextLine")]
    [InlineData(ConfigurationKeys.BreakCase, "always", "ifWritten", "ifMultiple", "ifLong")]
    [InlineData(ConfigurationKeys.CasePosition, "sameLine", "nextLine")]
    [InlineData(ConfigurationKeys.BreakParentheses, "ifWritten", "ifLong")]
    [InlineData(ConfigurationKeys.FunctionClosePosition, "sameLine", "nextLine")]
    [InlineData(ConfigurationKeys.ParenthesisContentPosition, "sameLine", "nextLine", "ifMultiple")]
    [InlineData(ConfigurationKeys.ParenthesisClosePosition, "sameLine", "nextLine", "ifWritten")]
    [InlineData(ConfigurationKeys.AddConditionParentheses, "never", "ifOr", "always")]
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
        var type = OptionProperty.Get(key).PropertyType;
        foreach (var name in Names)
        {
            temp.Write(ConfigurationKeys.FileName, $$"""{ "{{key}}": "{{name}}" }""");

            var result = OptionsResolver.Resolve(temp.Combine("Query.sql"));

            Assert.Equal(names.Contains(name) ? OptionProperty.CreateOptions(key, Enum.Parse(type, name, true)) : null, result.Options);
        }
    }

    [Theory]
    [InlineData(ConfigurationKeys.IndentComments)]
    [InlineData(ConfigurationKeys.AlignColumnDefinitions)]
    [InlineData(ConfigurationKeys.AlignParenthesisContent)]
    [InlineData(ConfigurationKeys.IndentJoins)]
    [InlineData(ConfigurationKeys.IndentWithNames)]
    [InlineData(ConfigurationKeys.IndentWithQueries)]
    [InlineData(ConfigurationKeys.IndentDirectives)]
    public void BooleansAreApplied(string key)
    {
        using var temp = new TempDirectory();
        temp.Write("True/" + ConfigurationKeys.FileName, $$"""{ "{{key}}": true }""");
        temp.Write("False/" + ConfigurationKeys.FileName, $$"""{ "{{key}}": false }""");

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
        temp.Write(ConfigurationKeys.FileName, $$"""{ "{{key}}": {{value}} }""");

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
        var config = temp.Write(ConfigurationKeys.FileName, $$"""{ "{{key}}": [ "go", "Go", "\u540d\u524d", "_a$1#@" ] }""");

        var result = OptionsResolver.Resolve(temp.Combine("Query.sql"));

        Assert.Empty(result.Diagnostics);
        string[] expected = ["go", "Go", "\u540d\u524d", "_a$1#@"];
        Assert.Equal(expected, OptionProperty.Get(key).GetValue(result.Options));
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
            "space", "4", "4", "null", "null", "null",
            "1", "true", "80",
            "upper", "preserve", "preserve", "preserve", "[]", "[]",
            "ifWritten", "ifMultiline", "sameLine", "always", "trailing", "always", "leading",
            "ifMultiline", "leading", "false",
            "always", "sameLine", "outer",
            "sameLine", "true", "true",
            "always", "sameLine",
            "ifLong", "nextLine", "nextLine", "nextLine", "false", "never",
            "null", "ifWritten", "ifLong", "sameLine", "sameLine", "ifLong", "sameLine",
            "false",
            "always", "false", "[]"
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
    public void OriginIsReported()
    {
        using var temp = new TempDirectory();
        var config = temp.Write(ConfigurationKeys.FileName, "{\n  \"indentSize\": 2,\n  \"indentStyle\": \"tab\"\n}\n");

        var result = OptionsResolver.Resolve(temp.Combine("Views/Query.sql"));

        var indentStyle = Assert.Single(result.Values, static x => x.Key == ConfigurationKeys.IndentStyle);
        Assert.Equal(new ResolvedValue(ConfigurationKeys.IndentStyle, "tab", OptionOrigin.File, config, 3), indentStyle);
    }

    [Theory]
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
    [InlineData(ConfigurationKeys.IndentComments, "\"true\"")]
    [InlineData(ConfigurationKeys.IndentComments, "null")]
    [InlineData(ConfigurationKeys.MaxLineLength, "0")]
    [InlineData(ConfigurationKeys.MaxLineLength, "1.5")]
    [InlineData(ConfigurationKeys.MaxLineLength, "\"80\"")]
    [InlineData(ConfigurationKeys.MaxLineLength, "2147483648")]
    [InlineData(ConfigurationKeys.MaxInsertLineLength, "0")]
    [InlineData(ConfigurationKeys.MaxInsertLineLength, "1.5")]
    [InlineData(ConfigurationKeys.MaxInsertLineLength, "\"80\"")]
    [InlineData(ConfigurationKeys.MaxInsertLineLength, "2147483648")]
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
    [InlineData(ConfigurationKeys.BreakParentheses, "\"always\"")]
    [InlineData(ConfigurationKeys.BreakInsertStatements, "\"always\"")]
    [InlineData(ConfigurationKeys.BreakInsertLists, "\"preserve\"")]
    [InlineData(ConfigurationKeys.BreakInsertMultiRowColumns, "\"preserve\"")]
    [InlineData(ConfigurationKeys.AddConditionParentheses, "true")]
    [InlineData(ConfigurationKeys.AddConditionParentheses, "\"ifLong\"")]
    [InlineData(ConfigurationKeys.ClauseBodyPosition, "\"always\"")]
    [InlineData(ConfigurationKeys.ParenthesisContentPosition, "\"ifMultiline\"")]
    [InlineData(ConfigurationKeys.AlignColumnDefinitions, "\"always\"")]
    [InlineData(ConfigurationKeys.CommaPosition, "\"end\"")]
    [InlineData(ConfigurationKeys.IndentJoins, "1")]
    [InlineData(ConfigurationKeys.BreakDirectives, "\"never\"")]
    [InlineData(ConfigurationKeys.Exclude, "\"obj\"")]
    [InlineData(ConfigurationKeys.Exclude, "[1]")]
    [InlineData(ConfigurationKeys.Exclude, "[\"\"]")]
    [InlineData(ConfigurationKeys.Exclude, "null")]
    [InlineData(ConfigurationKeys.Schema, "1")]
    public void InvalidValueIsConfigurationError(string key, string value)
    {
        using var temp = new TempDirectory();
        var config = temp.Write(ConfigurationKeys.FileName, $"{{\n  // comment\n  \"{key}\": {value}\n}}\n");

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
