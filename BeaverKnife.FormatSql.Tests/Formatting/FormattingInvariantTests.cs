namespace BeaverKnife.FormatSql.Core.Formatting;

using BeaverKnife.FormatSql.Core.Fixtures;
using BeaverKnife.FormatSql.Core.Options;
using BeaverKnife.FormatSql.Core.Syntax;

public sealed class FormattingInvariantTests
{
    private static readonly Dictionary<string, Func<FormatterOptions, FormatterOptions>> Variants = new(StringComparer.Ordinal)
    {
        ["default"] = static x => x,
        ["always"] = static x => SetLayout(x, BreakMode.Always),
        ["never"] = static x => SetLayout(x, BreakMode.IfLong),
        ["preserve"] = static x => SetLayout(x, BreakMode.IfWritten) with { MaxBlankLines = null },
        ["multiline"] = static x => SetLayout(x, BreakMode.Always) with { BreakCaseExpressions = BreakMode.IfMultipleWhen, BreakJoinConditions = BreakMode.IfMultiline, ClauseBodyPosition = BodyPosition.IfMultiline },
        ["innerClose"] = static x => x with { DerivedTableClosePosition = ClosePosition.Inner, IndentJoins = true, SubqueryOpenPosition = LinePosition.NextLine },
        ["leadingCommas"] = static x => x with { CommaPosition = TokenPosition.Leading, JoinOnPosition = TokenPosition.Leading },
        ["trailingOperators"] = static x => x with { LogicalOperatorPosition = TokenPosition.Trailing, JoinOnPosition = TokenPosition.Trailing },
        ["leadingCommasPreserve"] = static x => SetLayout(x, BreakMode.IfWritten) with { CommaPosition = TokenPosition.Leading, LogicalOperatorPosition = TokenPosition.Trailing },
        ["singleLine"] = static x => SetLayout(x, BreakMode.IfLong) with { MaxLineLength = null },
        ["lower"] = static x => x with { KeywordCase = LetterCase.Lower, IndentJoins = true },
        ["keywordsPreserve"] = static x => x with { KeywordCase = LetterCase.Preserve },
        ["wordsUpper"] = static x => x with { FunctionCase = LetterCase.Upper, DataTypeCase = LetterCase.Upper, IdentifierCase = LetterCase.Upper },
        ["wordsLower"] = static x => x with { FunctionCase = LetterCase.Lower, DataTypeCase = LetterCase.Lower, IdentifierCase = LetterCase.Lower, BreakSubqueries = BreakMode.IfLong },
        ["wordLists"] = static x => x with { IdentifierCase = LetterCase.Upper, ExtraKeywords = ["Id", "COUNT", "int", "date"], IgnoredKeywords = ["select", "AS", "on", "null", "case", "with"] },
        ["unlimited"] = static x => x with { MaxLineLength = null },
        ["short"] = static x => x with { MaxLineLength = 24 },
        ["shortAlways"] = static x => SetLayout(x, BreakMode.Always) with { MaxLineLength = 40 },
        ["shortNever"] = static x => SetLayout(x, BreakMode.IfLong) with { MaxLineLength = 32 },
        ["shortPreserve"] = static x => SetLayout(x, BreakMode.IfWritten) with { MaxLineLength = 40 },
        ["shortTrailing"] = static x => SetLayout(x, BreakMode.IfLong) with { MaxLineLength = 24, LogicalOperatorPosition = TokenPosition.Trailing, JoinOnPosition = TokenPosition.Trailing, CommaPosition = TokenPosition.Leading },
        ["tab"] = static x => SetLayout(x, BreakMode.Always) with { IndentStyle = IndentStyle.Tab, TabWidth = 8 },
        ["indent2"] = static x => x with { IndentSize = 2 },
        ["noBlankLines"] = static x => x with { MaxBlankLines = 0 },
        ["unlimitedBlankLines"] = static x => x with { MaxBlankLines = null },
        ["noIndentComments"] = static x => x with { IndentComments = false },
        ["lf"] = static x => x with { EndOfLine = EndOfLine.Lf, InsertFinalNewline = true },
        ["crlf"] = static x => x with { EndOfLine = EndOfLine.CrLf, InsertFinalNewline = false },
        ["finalNewline"] = static x => x with { EndOfLine = null, InsertFinalNewline = true },
        ["inlineDirectives"] = static x => x with { BreakDirectives = BreakMode.IfWritten },
        ["indentDirectives"] = static x => x with { IndentDirectives = true },
        ["indentInlineDirectives"] = static x => SetLayout(x, BreakMode.IfWritten) with { IndentDirectives = true, CommaPosition = TokenPosition.Leading },
        ["withNames"] = static x => SetLayout(x, BreakMode.Always) with { IndentCteNames = false, IndentCteQueries = false },
        ["withQueries"] = static x => SetLayout(x, BreakMode.IfWritten) with { IndentCteQueries = false },
        ["usual"] = SetUsual,
        ["shortUsual"] = static x => SetUsual(x) with { MaxLineLength = 32, BreakInsertStatements = BreakMode.IfLong },
        ["usualTab"] = static x => SetUsual(x) with { IndentStyle = IndentStyle.Tab, TabWidth = 8, LogicalOperatorPosition = TokenPosition.Trailing },
        ["usualAligned"] = static x => SetUsual(x) with { MaxLineLength = 32, ConditionParenthesisContentPosition = ContentPosition.SameLine, ConditionParenthesisClosePosition = EndPosition.SameLine },
        ["contentIfWritten"] = static x => x with { MaxLineLength = 40, ConditionParenthesisContentPosition = ContentPosition.IfWritten },
        ["contentIfWrittenShort"] = static x => SetUsual(x) with { MaxLineLength = 32, BreakConditions = BreakMode.IfLong, AlignConditionParenthesisContent = false },
        ["closeIfWritten"] = static x => x with { MaxLineLength = 40, ConditionParenthesisClosePosition = EndPosition.IfWritten },
        ["closeIfWrittenAligned"] = static x => SetUsual(x) with { ConditionParenthesisContentPosition = ContentPosition.SameLine },
        ["contentSameLine"] = static x => x with { MaxLineLength = 40, ConditionParenthesisContentPosition = ContentPosition.SameLine },
        ["closeSameLine"] = static x => x with { MaxLineLength = 40, ConditionParenthesisClosePosition = EndPosition.SameLine },
        ["functionSameLine"] = static x => x with { MaxLineLength = 24, FunctionArgumentsClosePosition = EndPosition.SameLine },
        ["functionIfWritten"] = static x => x with { MaxLineLength = 24, FunctionArgumentsClosePosition = EndPosition.IfWritten },
        ["insertsShort"] = static x => x with { MaxInsertLineLength = 24, BreakInsertStatements = BreakMode.IfLong },
        ["insertsMultiRowAlways"] = static x => x with { MaxInsertLineLength = 24, BreakInsertStatements = BreakMode.IfLong, BreakInsertLists = BreakMode.IfLong, BreakInsertMultiRowColumns = BreakMode.Always },
        ["insertsMultiRowWritten"] = static x => x with { MaxInsertLineLength = 24, BreakInsertStatements = BreakMode.IfLong, BreakInsertLists = BreakMode.IfLong, BreakInsertMultiRowColumns = BreakMode.IfWritten },
        ["insertsMultiRowNever"] = static x => x with { MaxInsertLineLength = 24, BreakInsertStatements = BreakMode.IfLong, BreakInsertLists = BreakMode.IfWritten, BreakInsertMultiRowColumns = BreakMode.Never },
        ["insertsLong"] = static x => SetLayout(x, BreakMode.IfWritten) with { MaxLineLength = 24, MaxInsertLineLength = 60, BreakInsertStatements = BreakMode.IfLong },
        ["insertsNever"] = static x => x with { MaxLineLength = 40, BreakInsertStatements = BreakMode.IfLong, BreakInsertLists = BreakMode.Never },
        ["parenthesesIfOr"] = static x => SetUsual(x) with { AddConditionParentheses = ConditionParentheses.IfOr },
        ["parentheses"] = static x => x with { MaxLineLength = 40, AddConditionParentheses = ConditionParentheses.Always }
    };

    private static readonly string[] Comments = ["/*% if (x) { */", " /*% } else { */ ", "\n/*% } */\n", " /*% } */\n", "\n/*% } */ ", " /*% if (x) { */ /* x */\n", "/* x */", "\n/* x */ ", " -- x\n", "\n-- x\n"];

    public static TheoryData<string> Names => new(FixtureCase.Discover().Select(static x => x.Data).Where(static x => FixtureCase.Load(x).Status == FormatStatus.Success));

    public static TheoryData<string> ForcedNames => new(Names.Select(static x => x.Data).Where(static x => x.StartsWith("Forced/", StringComparison.Ordinal)));

    public static TheoryData<string, string> Cases
    {
        get
        {
            var data = new TheoryData<string, string>();
            foreach (var name in Names.Select(static x => x.Data))
            {
                foreach (var variant in Variants.Keys)
                {
                    data.Add(name, variant);
                }
            }

            return data;
        }
    }

    [Theory]
    [MemberData(nameof(Cases))]
    public void FormattingKeepsInvariants(string name, string variant)
    {
        var fixture = FixtureCase.Load(name);
        var options = Variants[variant](fixture.Options);
        var output = FormattingSource.Format(fixture.Input, options);

        var before = Read(AddParentheses(fixture.Input, options));
        var after = Read(output);
        AssertTokens(before, after, options);
        AssertGaps(before, after, options);
        AssertTrailing(before, after, options);
        AssertLineBreaks(after, options);
    }

    [Theory]
    [MemberData(nameof(Names))]
    public void LetterCaseKeepsLayout(string name)
    {
        var fixture = FixtureCase.Load(name);
        var expected = FormattingSource.Format(fixture.Input, fixture.Options);
        foreach (var variant in (string[])["lower", "keywordsPreserve", "wordsUpper", "wordsLower", "wordLists"])
        {
            var options = Variants[variant](fixture.Options) with { IndentJoins = fixture.Options.IndentJoins, BreakSubqueries = fixture.Options.BreakSubqueries };

            Assert.Equal(expected, FormattingSource.Format(fixture.Input, options), true);
        }
    }

    [Theory]
    [MemberData(nameof(ForcedNames))]
    public void OtherStylesBecomeSame(string name)
    {
        var fixture = FixtureCase.Load(name);
        foreach (var variant in (string[])["default", "singleLine", "always", "never", "preserve", "multiline", "innerClose", "leadingCommas", "trailingOperators", "lower", "tab", "indent2", "withNames"])
        {
            var source = FormattingSource.Format(fixture.Expected, Variants[variant](FormatterOptions.Default));

            Assert.Equal(RemoveBlankLines(fixture.Expected), RemoveBlankLines(FormattingSource.Format(source, fixture.Options)));
        }
    }

    [Theory]
    [InlineData("Default/UsualCompact")]
    [InlineData("Default/UsualJoin")]
    [InlineData("Default/UsualCase")]
    [InlineData("Default/UpdateFrom")]
    [InlineData("Default/InsertForms")]
    [InlineData("Default/ValuesForms")]
    [InlineData("Default/MergeForms")]
    [InlineData("Default/CteForms")]
    [InlineData("Default/SetOperators")]
    [InlineData("Default/TableForms")]
    [InlineData("Default/ViewForms")]
    [InlineData("Default/IndexForms")]
    [InlineData("Options/AlignColumnDefinitionsForms")]
    [InlineData("TwoWay/Commas")]
    [InlineData("TwoWay/Nested")]
    [InlineData("TwoWay/Values")]
    public void CommentsCanBeAnywhere(string name)
    {
        var fixture = FixtureCase.Load(name);
        var tokens = Read(fixture.Input).Tokens;
        Parallel.ForEach((string[])["default", "indentInlineDirectives", "trailingOperators", "never", "shortNever", "shortPreserve", "usual", "shortUsual", "parentheses"], variant =>
        {
            var options = Variants[variant](fixture.Options);
            foreach (var comment in Comments)
            {
                for (var i = 0; i < tokens.Length; i++)
                {
                    FormattingSource.Format(fixture.Input.Insert(tokens.Span[i].Range.Offset, comment), options);
                }

                FormattingSource.Format(fixture.Input + comment, options);
            }
        });
    }

    [Theory]
    [InlineData("Default/UsualCompact")]
    [InlineData("Default/UsualJoin")]
    [InlineData("Default/UsualCase")]
    [InlineData("Default/UpdateFrom")]
    [InlineData("Default/InsertForms")]
    [InlineData("Default/ValuesForms")]
    [InlineData("Default/MergeForms")]
    [InlineData("Default/CteForms")]
    [InlineData("Default/SetOperators")]
    [InlineData("Default/TableForms")]
    [InlineData("Default/ViewForms")]
    [InlineData("Default/IndexForms")]
    [InlineData("Options/AlignColumnDefinitionsForms")]
    [InlineData("TwoWay/Commas")]
    public void StatementsCanEndAnywhere(string name)
    {
        var fixture = FixtureCase.Load(name);
        var nesting = Read(fixture.Input);
        Parallel.ForEach((string[])["default", "indentInlineDirectives", "trailingOperators", "never", "shortNever", "shortPreserve", "usual", "shortUsual", "parentheses"], variant =>
        {
            var options = Variants[variant](fixture.Options);
            for (var i = 0; i < nesting.Tokens.Length; i++)
            {
                FormattingSource.Format(Cut(nesting, i), options);
            }
        });
    }

    private static string AddParentheses(string source, FormatterOptions options)
    {
        var token = TestContext.Current.CancellationToken;
        var nesting = Read(source);
        var edits = ParenthesisInserter.CreateEdits(nesting, ScriptLayout.Create(nesting, options, token), options.AddConditionParentheses, token);
        Assert.All(edits, static x => Assert.True((x.Length == 0) && (x.Replacement is "(" or ")")));
        return TextEdits.Apply(source, edits);
    }

    private static string RemoveBlankLines(string text) => text.Replace("\r\n\r\n", "\r\n", StringComparison.Ordinal);

    private static string Cut(SqlNesting nesting, int index)
    {
        var tokens = nesting.Tokens.Span[..(index + 1)];
        var depth = 0;
        foreach (var token in tokens)
        {
            depth += token.Kind switch
            {
                SqlTokenKind.OpenParenthesis => 1,
                SqlTokenKind.CloseParenthesis => -1,
                _ => 0
            };
        }

        var end = tokens[^1].Kind == SqlTokenKind.LineComment ? "\n" : string.Empty;
        return nesting.Source[..tokens[^1].Range.End] + end + new string(')', depth);
    }

    private static FormatterOptions SetLayout(FormatterOptions options, BreakMode mode)
    {
        var position = mode == BreakMode.Always ? LinePosition.NextLine : LinePosition.SameLine;
        return options with
        {
            BreakStatements = mode,
            BreakListItems = mode,
            BreakConditions = mode,
            BreakJoinConditions = mode,
            BreakSubqueries = mode,
            BreakCaseExpressions = mode,
            BreakParentheses = mode == BreakMode.IfWritten ? BreakMode.IfWritten : BreakMode.IfLong,
            BreakInsertStatements = mode == BreakMode.IfWritten ? BreakMode.IfWritten : BreakMode.IfLong,
            BreakInsertLists = mode,
            BreakInsertMultiRowColumns = mode,
            BreakDirectives = mode == BreakMode.IfWritten ? BreakMode.IfWritten : BreakMode.Always,
            ClauseBodyPosition = mode == BreakMode.Always ? BodyPosition.NextLine : BodyPosition.SameLine,
            LimitValuePosition = position,
            FunctionArgumentsClosePosition = position == LinePosition.NextLine ? EndPosition.NextLine : EndPosition.SameLine,
            InsertColumnsPosition = position,
            InsertValuesPosition = position,
            InsertMultiRowColumnsPosition = position,
            CteNamePosition = position,
            SubqueryOpenPosition = position,
            CaseExpressionPosition = position,
            AlignColumnDefinitions = mode == BreakMode.Always
        };
    }

    private static FormatterOptions SetUsual(FormatterOptions options) => options with
    {
        MaxLineLength = 160,
        MaxInsertLineLength = 80,
        BreakJoinConditions = BreakMode.Always,
        BreakSubqueries = BreakMode.IfWritten,
        BreakCaseExpressions = BreakMode.IfWritten,
        BreakParentheses = BreakMode.IfWritten,
        BreakInsertStatements = BreakMode.IfLong,
        BreakInsertLists = BreakMode.Always,
        BreakInsertMultiRowColumns = BreakMode.Never,
        ClauseBodyPosition = BodyPosition.NextLine,
        LimitValuePosition = LinePosition.NextLine,
        InsertMultiRowColumnsPosition = LinePosition.NextLine,
        FunctionArgumentsClosePosition = EndPosition.IfWritten,
        ConditionParenthesisContentPosition = ContentPosition.IfWritten,
        ConditionParenthesisClosePosition = EndPosition.IfWritten,
        AlignConditionParenthesisContent = true,
        DerivedTableClosePosition = ClosePosition.Inner,
        JoinOnPosition = TokenPosition.Trailing,
        AlignColumnDefinitions = true
    };

    private static SqlNesting Read(string source)
    {
        var token = TestContext.Current.CancellationToken;
        return NestingReader.Read(source, SqlScanner.Scan(source, token).Tokens, token).Nesting;
    }

    private static void AssertTokens(SqlNesting before, SqlNesting after, FormatterOptions options)
    {
        Assert.Equal(before.Tokens.Length, after.Tokens.Length);
        var depth = 0;
        for (var i = 0; i < before.Tokens.Length; i++)
        {
            var token = before.Tokens.Span[i];
            depth += token.Kind switch
            {
                SqlTokenKind.OpenParenthesis => 1,
                SqlTokenKind.CloseParenthesis => -1,
                _ => 0
            };
            Assert.Equal(token.Kind, after.Tokens.Span[i].Kind);
            Assert.Equal(token.Directive, after.Tokens.Span[i].Directive);
            Assert.Equal(token.IsSampleValue, after.Tokens.Span[i].IsSampleValue);

            var expected = GetText(before, i);
            var actual = GetText(after, i);
            if (token.Kind == SqlTokenKind.BlockComment)
            {
                AssertComment(before, after, i, options);
            }
            else if (expected != actual)
            {
                Assert.True((token.Kind == SqlTokenKind.Word) || (expected[0] == '#'));
                Assert.Contains(actual, GetCases(token, depth > 0, options).Select(x => SetCase(expected, x)));
            }
        }
    }

    private static IEnumerable<LetterCase> GetCases(SqlToken token, bool canBeHint, FormatterOptions options)
    {
        yield return options.IdentifierCase;
        if (token.Kind != SqlTokenKind.Word)
        {
            yield break;
        }

        yield return options.FunctionCase;
        yield return options.DataTypeCase;
        if ((token.Keyword != SqlKeyword.None) || canBeHint || (options.ExtraKeywords.Count > 0))
        {
            yield return options.KeywordCase;
        }
    }

    private static string SetCase(string text, LetterCase letterCase) => letterCase switch
    {
        LetterCase.Upper => text.ToUpperInvariant(),
        LetterCase.Lower => String.Concat(text.Select(Char.ToLowerInvariant)),
        _ => text
    };

    private static void AssertComment(SqlNesting before, SqlNesting after, int index, FormatterOptions options)
    {
        var expected = Normalize(GetText(before, index), options.EndOfLine is not null);
        var actual = Normalize(GetText(after, index), options.EndOfLine is not null);
        if (!options.IndentComments || (expected == actual))
        {
            Assert.Equal(expected, actual);
            return;
        }

        var column = GetColumn(before, index, options);
        var outputColumn = GetColumn(after, index, options);
        var lines = expected.Split('\n');
        var outputLines = actual.Split('\n');
        Assert.Equal(lines.Length, outputLines.Length);
        Assert.Equal(lines[0], outputLines[0]);
        for (var i = 1; i < lines.Length; i++)
        {
            Assert.Equal(lines[i].TrimStart(' ', '\t'), outputLines[i].TrimStart(' ', '\t'));
            if (!String.IsNullOrWhiteSpace(lines[i]))
            {
                Assert.Equal(GetIndent(lines[i], options) - column, GetIndent(outputLines[i], options) - outputColumn);
            }
        }
    }

    private static int GetColumn(SqlNesting nesting, int index, FormatterOptions options)
    {
        var prefix = nesting.Source.AsSpan(0, nesting.Tokens.Span[index].Range.Offset);
        return TextWidth.Measure(0, prefix[(prefix.LastIndexOfAny('\r', '\n') + 1)..], options.TabWidth);
    }

    private static int GetIndent(string line, FormatterOptions options) =>
        TextWidth.Measure(0, line.AsSpan(0, line.Length - line.TrimStart(' ', '\t').Length), options.TabWidth);

    private static void AssertGaps(SqlNesting before, SqlNesting after, FormatterOptions options)
    {
        var token = TestContext.Current.CancellationToken;
        var kept = ScriptLayout.Create(before, options, token).KeptStatements;
        var statements = StatementReader.Read(before, token);
        var indent = options.IndentStyle == IndentStyle.Tab ? "\t" : new string(' ', options.IndentSize);
        for (var i = 0; i < before.Tokens.Length; i++)
        {
            var expected = Normalize(GetGap(before, i), true);
            var actual = Normalize(GetGap(after, i), true);
            if (kept.Any(x => (i > x.BodyStart) && (i < x.End)))
            {
                Assert.Equal(expected, actual);
                continue;
            }

            var lineBreaks = actual.Count(static x => x == '\n');
            var limit = i == 0 ? 0 : (options.MaxBlankLines + 1) ?? Int32.MaxValue;
            Assert.True((lineBreaks == Math.Min(expected.Count(static x => x == '\n'), limit)) || (!expected.Contains('\n', StringComparison.Ordinal) && (lineBreaks == 1)) || (lineBreaks == 0));
            foreach (var statement in statements.Where(x => (i >= x.BodyStart) && (i < x.End) && !kept.Contains(x)))
            {
                var isAligned = (statement.Kind == SqlStatementKind.CreateTable) && options.AlignColumnDefinitions;
                Assert.True((actual is "" or " ") || (isAligned && (actual.Trim(' ').Length == 0)) || (actual.StartsWith('\n') && (actual.TrimStart('\n').Replace(indent, string.Empty, StringComparison.Ordinal).Trim(options.AlignConditionParenthesisContent ? ' ' : '\n').Length == 0)));
            }
        }
    }

    private static void AssertTrailing(SqlNesting before, SqlNesting after, FormatterOptions options)
    {
        var expected = GetGap(before, before.Tokens.Length);
        var actual = GetGap(after, after.Tokens.Length);
        if (options.InsertFinalNewline is not { } insertFinalNewline)
        {
            Assert.Equal(Normalize(expected, options.EndOfLine is not null), actual);
        }
        else if (insertFinalNewline)
        {
            Assert.Equal("\n", Normalize(actual, true));
        }
        else
        {
            Assert.Empty(actual);
        }
    }

    private static void AssertLineBreaks(SqlNesting nesting, FormatterOptions options)
    {
        if (LineBreak.Get(options.EndOfLine) is not { } lineBreak)
        {
            return;
        }

        for (var i = 0; i <= nesting.Tokens.Length; i++)
        {
            Assert.True(LineBreak.IndexOfOther(GetGap(nesting, i), lineBreak, out _) < 0);
            Assert.True((i == nesting.Tokens.Length) || (nesting.Tokens.Span[i].Kind != SqlTokenKind.BlockComment) || (LineBreak.IndexOfOther(GetText(nesting, i), lineBreak, out _) < 0));
        }
    }

    private static string GetText(SqlNesting nesting, int index)
    {
        var range = nesting.Tokens.Span[index].Range;
        return nesting.Source.Substring(range.Offset, range.Length);
    }

    private static string GetGap(SqlNesting nesting, int index)
    {
        var tokens = nesting.Tokens.Span;
        return nesting.Source[(index == 0 ? 0 : tokens[index - 1].Range.End)..(index == tokens.Length ? nesting.Source.Length : tokens[index].Range.Offset)];
    }

    private static string Normalize(string text, bool normalize) =>
        normalize ? text.Replace("\r\n", "\n", StringComparison.Ordinal).Replace('\r', '\n') : text;
}
