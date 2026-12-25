namespace BeaverKnife.FormatSql.Core.Formatting;

using BeaverKnife.FormatSql.Core.Configuration;
using BeaverKnife.FormatSql.Core.Options;
using BeaverKnife.FormatSql.Core.Syntax;

public sealed class OutputVerifierTests
{
    private const string Source = "SELECT a + b, f(c) FROM t";

    [Theory]
    [InlineData("a", "b")]
    [InlineData("a", "A")]
    [InlineData("a", "")]
    [InlineData("a", "a a")]
    [InlineData("+", "-")]
    [InlineData("SELECT", "SELECT DISTINCT")]
    [InlineData("SELECT", "SELET")]
    [InlineData("a + b", "b + a")]
    [InlineData("FROM t", "")]
    [InlineData("FROM t", "FROM t;")]
    [InlineData("FROM t", "FROM 't")]
    [InlineData("FROM t", "FROM t -- a")]
    public void TokenChangesAreRejected(string text, string replacement)
    {
        Assert.False(IsValid(Source, text, replacement, FormatterOptions.Default));
    }

    [Theory]
    [InlineData("SELECT", "\n  SELECT\t")]
    [InlineData("a + b", "a\n    +  b")]
    [InlineData("b, f", "b ,  f")]
    [InlineData("b, f", "b\n    , f")]
    [InlineData("FROM t", "FROM t\r\n\r\n")]
    public void OtherSpacesAreAccepted(string text, string replacement)
    {
        Assert.True(IsValid(Source, text, replacement, FormatterOptions.Default));
    }

    [Theory]
    [InlineData(LetterCase.Upper, "SELECT", "select", true)]
    [InlineData(LetterCase.Lower, "SELECT", "Select", true)]
    [InlineData(LetterCase.Preserve, "SELECT", "select", false)]
    [InlineData(LetterCase.Upper, "f(c)", "F(c)", false)]
    [InlineData(LetterCase.Upper, "FROM t", "FROM T", false)]
    public void OnlyKeywordsCanChangeCase(LetterCase keywordCase, string text, string replacement, bool expected)
    {
        Assert.Equal(expected, IsValid(Source, text, replacement, FormatterOptions.Default with { KeywordCase = keywordCase }));
    }

    [Theory]
    [InlineData(ConfigurationKeys.FunctionCase, "f(", "F(", true)]
    [InlineData(ConfigurationKeys.FunctionCase, "f(", "g(", false)]
    [InlineData(ConfigurationKeys.FunctionCase, "a::", "A::", false)]
    [InlineData(ConfigurationKeys.FunctionCase, "int", "INT", false)]
    [InlineData(ConfigurationKeys.DataTypeCase, "int", "INT", true)]
    [InlineData(ConfigurationKeys.DataTypeCase, "f(", "F(", false)]
    [InlineData(ConfigurationKeys.IdentifierCase, "a::", "A::", true)]
    [InlineData(ConfigurationKeys.IdentifierCase, "#t", "#T", true)]
    [InlineData(ConfigurationKeys.IdentifierCase, "int", "INT", false)]
    [InlineData(ConfigurationKeys.IdentifierCase, ".g", ".G", false)]
    [InlineData(ConfigurationKeys.IdentifierCase, "\"b\"", "\"B\"", false)]
    [InlineData(ConfigurationKeys.IdentifierCase, "@c", "@C", false)]
    [InlineData(ConfigurationKeys.IdentifierCase, "'d'", "'D'", false)]
    [InlineData(ConfigurationKeys.IdentifierCase, "/* e */", "/* E */", false)]
    public void OnlyWordsOfKeyCanChangeCase(string key, string text, string replacement, bool expected)
    {
        const string source = "SELECT a::int, f(\"b\"), x.g(@c), 'd' /* e */ FROM #t";

        Assert.Equal(expected, IsValid(source, text, replacement, OptionProperty.CreateOptions(key, LetterCase.Upper)));
        Assert.False(IsValid(source, text, replacement, FormatterOptions.Default));
    }

    [Fact]
    public void KeywordListsCanChangeCase()
    {
        var options = FormatterOptions.Default with { ExtraKeywords = ["f"], IgnoredKeywords = ["FROM"] };

        Assert.True(IsValid(Source, "f(c)", "F(c)", options));
        Assert.False(IsValid(Source, "FROM", "from", options));
        Assert.True(IsValid(Source, "FROM", "from", options with { IdentifierCase = LetterCase.Lower }));
    }

    [Theory]
    [InlineData("SELECT a+b", "a+b", "a +b")]
    [InlineData("SELECT a+b", "a+b", "a+ b")]
    [InlineData("SELECT a + b", "a + b", "a+ b")]
    [InlineData("SELECT a + b", "a + b", "a +b")]
    [InlineData("SELECT a.b", "a.b", "a. b")]
    [InlineData("SELECT a::int", "a::int", "a ::int")]
    [InlineData("SELECT a, b", ", b", ",b")]
    [InlineData("SELECT (a)", "(a)", "( a)")]
    [InlineData("SELECT (a)", "(a)", "(a )")]
    [InlineData("SELECT f(a)", "f(a)", "f\n(a)")]
    [InlineData("SELECT f(a)", "f(a)", "f (a)")]
    [InlineData("SELECT f((a))", "f(", "f\n(")]
    [InlineData("SELECT f (a)", "f (a)", "f(a)")]
    [InlineData("SELECT a[1]", "a[1]", "a [1]")]
    [InlineData("SELECT - -1", "- -1", "--1")]
    [InlineData("SELECT U&'a'", "U&'a'", "U& 'a'")]
    [InlineData("SELECT U&'a'", "U&'a'", "U &'a'")]
    [InlineData("SELECT N'a'", "N'a'", "N 'a'")]
    [InlineData("SELECT date'a'", "date'a'", "date 'a'")]
    [InlineData("SELECT %s", "%s", "% s")]
    [InlineData("SELECT a WHERE b=~c", "=~", "= ~")]
    [InlineData("SELECT a WHERE b<@c", "<@c", "< @c")]
    [InlineData("SELECT a WHERE b@>c", "b@>", "b @>")]
    [InlineData("SELECT a, go, b", ", go", ",\ngo\n")]
    public void TouchingTokensAreNotSeparatedOrJoined(string source, string text, string replacement)
    {
        Assert.False(IsValid(source, text, replacement, FormatterOptions.Default));
    }

    [Theory]
    [InlineData("SELECT a,b", "a,b", "a, b")]
    [InlineData("SELECT a , b", "a ,", "a,")]
    [InlineData("SELECT ( a )", "( a )", "(a)")]
    [InlineData("SELECT a ;", "a ;", "a;")]
    [InlineData("SELECT a WHERE b=1", "b=1", "b = 1")]
    [InlineData("SELECT a WHERE b=-1", "=-1", "= -1")]
    [InlineData("SELECT a WHERE b IN(1)", "IN(1)", "IN (1)")]
    [InlineData("SELECT f(a)AS b", ")AS", ") AS")]
    [InlineData("SELECT'a', b", "T'a'", "T\n    'a'")]
    [InlineData("SELECT 'a'FROM t", "'F", "'\nF")]
    [InlineData("SELECT TOP 1(a), b", "1(", "1\n    (")]
    [InlineData("SELECT TOP @a(b), c", "@a(", "@a\n    (")]
    [InlineData("SELECT TOP (1)a, b", ")a", ")\n    a")]
    [InlineData("SELECT a-- b", "a--", "a --")]
    [InlineData("SELECT (a)", "(a", "(\n    a")]
    [InlineData("SELECT (a)", "a)", "a\n)")]
    [InlineData("SELECT f()", "()", "(\n)")]
    [InlineData("SELECT (/* a */b)", "(/", "(\n    /")]
    [InlineData("SELECT ((a))", "((", "(\n    (")]
    [InlineData("SELECT a+(b)", "+(", "+\n    (")]
    [InlineData("SELECT a WHERE b = ANY(c)", "ANY(", "ANY\n    (")]
    [InlineData("SELECT a WHERE b = ALL(c)", "ALL(", "ALL\n    (")]
    [InlineData("SELECT a WHERE b = SOME(c)", "SOME(", "SOME\n    (")]
    [InlineData("SELECT a;SELECT b", ";S", ";\nS")]
    [InlineData("SELECT f(a,;)", ",;", ",\n    ;")]
    [InlineData("INSERT INTO t(SELECT a)", "t(", "t\n(")]
    [InlineData("INSERT INTO t(a)VALUES (1)", ")V", ")\nV")]
    public void LayoutCanSeparateOrJoin(string source, string text, string replacement)
    {
        Assert.True(IsValid(source, text, replacement, FormatterOptions.Default));
    }

    [Theory]
    [InlineData("SELECT a WHERE b = /*@ c */1", "*/1", "*/ 1", false)]
    [InlineData("SELECT a WHERE b = /*@ c */ 1", "*/ 1", "*/1", false)]
    [InlineData("SELECT a WHERE b = /*@ c */1", "*/1", "*/\n1", false)]
    [InlineData("SELECT /*@ a */1 ::int", "1 ::int", "1::int", false)]
    [InlineData("SELECT /*@ a */1 ;", "1 ;", "1;", false)]
    [InlineData("SELECT /*@ a */ 1 ;", "1 ;", "1;", false)]
    [InlineData("SELECT /*@ a */1 , b", "1 ,", "1,", true)]
    [InlineData("SELECT /*@ a */1 , b", "1 ,", "1\n,", true)]
    public void SampleValuesAreKept(string source, string text, string replacement, bool expected)
    {
        Assert.Equal(expected, IsValid(source, text, replacement, FormatterOptions.Default));
    }

    [Theory]
    [InlineData("SELECT a/*% } */+ b", "/+", "/ +", false)]
    [InlineData("SELECT a/*% } */+ b", "/+", "/\n+", true)]
    [InlineData("SELECT a/*% } */ + b", "/ +", "/+", false)]
    [InlineData("SELECT a/*% } */FROM t", "/F", "/ F", false)]
    [InlineData("SELECT a/*% } */FROM t", "/F", "/\nF", true)]
    [InlineData("SELECT a WHERE b/*% } */=1", "/=", "/ =", false)]
    [InlineData("SELECT a/*% } */, b", "/,", "/ ,", false)]
    [InlineData("SELECT a/*% } */, b", "/,", "/\n,", true)]
    [InlineData("SELECT a/*% } */ , b", "/ ,", "/,", false)]
    [InlineData("SELECT a/* b */ , c", "/ ,", "/,", true)]
    [InlineData("SELECT a/*% } */ ;", "/ ;", "/;", true)]
    [InlineData("SELECT (a/*% } */ )", "/ )", "/)", true)]
    [InlineData("SELECT a/*% } */-- b", "/-", "/ -", true)]
    [InlineData("SELECT a/*% } *//* b */", "//", "/ /", true)]
    [InlineData("SELECT a/*% if (b) { */", "a/", "a /", true)]
    [InlineData("SELECT /*@ a */1/*% } */+ 2", "1/", "1 /", true)]
    [InlineData("SELECT /*@ a */1/*% } */+ 2", "/+", "/ +", false)]
    public void TokensTouchingDirectivesAreKept(string source, string text, string replacement, bool expected)
    {
        Assert.Equal(expected, IsValid(source, text, replacement, FormatterOptions.Default));
    }

    [Theory]
    [InlineData(DirectiveSyntax.S2Dao, "/*IF b*/", false)]
    [InlineData(DirectiveSyntax.S2Dao, "/*ELSE*/", false)]
    [InlineData(DirectiveSyntax.S2Dao, "/*END*/", true)]
    [InlineData(DirectiveSyntax.Accessor, "/*% if (b) { */", true)]
    [InlineData(DirectiveSyntax.Doma, "/*%if b */", true)]
    public void PrefixCommasAreNotSeparated(DirectiveSyntax syntax, string directive, bool expected)
    {
        var options = FormatterOptions.Default with { DirectiveSyntax = syntax };

        Assert.Equal(expected, IsValid($"SELECT a{directive}, c", "/,", "/\n,", options));
        Assert.True(IsValid($"SELECT a{directive}+ c", "/+", "/\n+", options));
    }

    [Theory]
    [InlineData("SELECT a -- b\n, c", "b\n", "b ")]
    [InlineData("SELECT 'a'\n'b'", "\n", " ")]
    [InlineData("SELECT a FROM #t\nWHERE b = 1", "\n", " ")]
    [InlineData("SELECT a#\n, b", "\n", " ")]
    [InlineData("SELECT a#/*% } */\n, b", "\n", " ")]
    public void RequiredLineBreaksAreKept(string source, string text, string replacement)
    {
        Assert.False(IsValid(source, text, replacement, FormatterOptions.Default));
        Assert.True(IsValid(source, text, text + "\n  ", FormatterOptions.Default));
    }

    [Theory]
    [InlineData(true, "\n   c", "\n c", true)]
    [InlineData(true, "\n   c", "\nc", true)]
    [InlineData(true, "\n   c", " c", false)]
    [InlineData(true, "\n   c", "\n\n   c", false)]
    [InlineData(true, "\n   c", "\n   d", false)]
    [InlineData(true, "b\n", "d\n", false)]
    [InlineData(true, "\n   c", "\r\n   c", false)]
    [InlineData(true, "/* b", "/*  b", false)]
    [InlineData(true, "b\n", "b \n", false)]
    [InlineData(false, "\n   c", "\n c", false)]
    public void OnlyIndentOfCommentLinesCanChange(bool indentComments, string text, string replacement, bool expected)
    {
        Assert.Equal(expected, IsValid("SELECT a /* b\n   c */", text, replacement, FormatterOptions.Default with { IndentComments = indentComments }));
    }

    [Theory]
    [InlineData("SELECT a /*% var b = @\"c\n  d\"; */", false)]
    [InlineData("SELECT a /*% var b = @\"c\";\n  var d = 1; */", true)]
    public void LinesOfMultilineTextAreKept(string source, bool expected)
    {
        Assert.Equal(expected, IsValid(source, "\n  ", "\n    ", FormatterOptions.Default));
    }

    [Theory]
    [InlineData("SELECT a /* b\r\n   c */", "\r\n", "\n", true)]
    [InlineData("SELECT a /* b\r\n   c */", "\r\n", " ", false)]
    [InlineData("SELECT a /* b\r\n   c */", "\r\n", "\n\n", false)]
    [InlineData("SELECT 'a\r\nb'", "\r\n", "\n", false)]
    [InlineData("SELECT a /*% var b = @\"c\r\nd\"; */", "\r\n", "\n", false)]
    [InlineData("DROP TABLE\r\nt", "\r\n", "\n", true)]
    [InlineData("DROP TABLE\r\nt", "\r\n", "\n\n", false)]
    public void ConvertedLineBreaksAreAccepted(string source, string text, string replacement, bool expected)
    {
        Assert.Equal(expected, IsValid(source, text, replacement, FormatterOptions.Default with { EndOfLine = EndOfLine.Lf }));
        Assert.False(IsValid(source, text, replacement, FormatterOptions.Default));
    }

    [Theory]
    [InlineData("DROP  TABLE", "DROP TABLE")]
    [InlineData("DROP  TABLE", "drop  TABLE")]
    [InlineData("t\n  a", "t\n a")]
    [InlineData("t\n  a", "t  a")]
    public void KeptStatementsAreNotChanged(string text, string replacement)
    {
        const string source = "SELECT a;  DROP  TABLE t\n  a;  SELECT b";

        Assert.False(IsValid(source, text, replacement, FormatterOptions.Default));
        Assert.True(IsValid(source, ";  DROP", ";\nDROP", FormatterOptions.Default));
        Assert.True(IsValid(source, ";  SELECT", ";\nSELECT", FormatterOptions.Default));
    }

    [Fact]
    public void InvalidEditsAreRejected()
    {
        Assert.False(IsValid(Source, [new TextEdit(Source.Length, 1, string.Empty)], FormatterOptions.Default));
        Assert.False(IsValid(Source, [new TextEdit(8, 1, "  "), new TextEdit(6, 1, "  ")], FormatterOptions.Default));
        Assert.True(IsValid(Source, [], FormatterOptions.Default));
    }

    private static bool IsValid(string source, string text, string replacement, FormatterOptions options) =>
        IsValid(source, [new TextEdit(source.IndexOf(text, StringComparison.Ordinal), text.Length, replacement)], options);

    private static bool IsValid(string source, IReadOnlyList<TextEdit> edits, FormatterOptions options)
    {
        var token = TestContext.Current.CancellationToken;
        var nesting = SyntaxSource.Read(source, options.DirectiveSyntax);
        return OutputVerifier.IsValid(source, nesting.Tokens.Span, ScriptLayout.Create(nesting, options, token), edits, options, token);
    }
}
