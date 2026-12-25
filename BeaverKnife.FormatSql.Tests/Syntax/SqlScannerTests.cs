namespace BeaverKnife.FormatSql.Core.Syntax;

using System.Globalization;

using BeaverKnife.FormatSql.Core.Diagnostics;
using BeaverKnife.FormatSql.Core.Fixtures;
using BeaverKnife.FormatSql.Core.Formatting;
using BeaverKnife.FormatSql.Core.Options;

public sealed class SqlScannerTests
{
    private const char Marker = '\u00A7';

    public static TheoryData<string> Fixtures => FixtureCase.Discover();

    [Fact]
    public void AllTokenKindsAreScanned()
    {
        const string source = "-- c\r\nSELECT [Id], 'a'\r\nFROM Users /* u */\r\nWHERE (Id = @id) AND Age > 10;\r\n";

        Assert.Equal(
            [
                (SqlTokenKind.LineComment, "-- c"),
                (SqlTokenKind.Word, "SELECT"),
                (SqlTokenKind.Name, "[Id]"),
                (SqlTokenKind.Comma, ","),
                (SqlTokenKind.StringLiteral, "'a'"),
                (SqlTokenKind.Word, "FROM"),
                (SqlTokenKind.Word, "Users"),
                (SqlTokenKind.BlockComment, "/* u */"),
                (SqlTokenKind.Word, "WHERE"),
                (SqlTokenKind.OpenParenthesis, "("),
                (SqlTokenKind.Word, "Id"),
                (SqlTokenKind.Operator, "="),
                (SqlTokenKind.Variable, "@id"),
                (SqlTokenKind.CloseParenthesis, ")"),
                (SqlTokenKind.Word, "AND"),
                (SqlTokenKind.Word, "Age"),
                (SqlTokenKind.Operator, ">"),
                (SqlTokenKind.Number, "10"),
                (SqlTokenKind.Semicolon, ";")
            ],
            Scan(source).Select(x => (x.Kind, Text(source, x))));
    }

    [Theory]
    [InlineData("'a'")]
    [InlineData("''")]
    [InlineData("'it''s'")]
    [InlineData("''''")]
    [InlineData("'a\r\n  b'")]
    [InlineData("'-- a /* b'")]
    [InlineData(@"'a\b'")]
    [InlineData(@"'a\\'")]
    [InlineData("N'a'")]
    [InlineData("b'01'")]
    [InlineData("X'0F'")]
    [InlineData(@"E'a\'b'")]
    [InlineData(@"e'a\\'")]
    [InlineData("q'[it's]'")]
    [InlineData("q'{a}b}'")]
    [InlineData("Q'(a)'")]
    [InlineData("q'<a>'")]
    [InlineData("q'!a'b!'")]
    [InlineData("nq'[a]'")]
    [InlineData("q'[]'")]
    [InlineData(@"'\'")]
    [InlineData("$$$$")]
    [InlineData("$$a 'b$$")]
    [InlineData("$tag$a $$ b$tag$")]
    public void StringsAreSingleTokens(string source)
    {
        AssertSingle(SqlTokenKind.StringLiteral, source);
    }

    [Theory]
    [InlineData("\"a\"")]
    [InlineData("\"a \"\"b\"\"\"")]
    [InlineData("`a``b`")]
    [InlineData("[Order Date]")]
    [InlineData("[a]]b]")]
    [InlineData("[it's]")]
    [InlineData("[]")]
    public void QuotedNamesAreSingleTokens(string source)
    {
        AssertSingle(SqlTokenKind.Name, source);
    }

    [Theory]
    [InlineData("SELECT")]
    [InlineData("_a1")]
    [InlineData("\u540D\u524D")]
    [InlineData("\u0080")]
    [InlineData("a\u3000b")]
    [InlineData("V$SESSION")]
    [InlineData("SERIAL#")]
    [InlineData("a@b")]
    [InlineData("q")]
    [InlineData("2fa_enabled")]
    [InlineData("1_a")]
    [InlineData("1x5")]
    [InlineData("1fx")]
    [InlineData("1e5x")]
    [InlineData("1_000e")]
    public void WordsAreSingleTokens(string source)
    {
        AssertSingle(SqlTokenKind.Word, source);
    }

    [Theory]
    [InlineData("@p")]
    [InlineData("@1st")]
    [InlineData("@@ROWCOUNT")]
    [InlineData("@$id")]
    [InlineData("@#id")]
    [InlineData(":p")]
    [InlineData(":1")]
    [InlineData("$1")]
    [InlineData("$action")]
    [InlineData("?")]
    [InlineData("?1")]
    [InlineData("$(name)")]
    [InlineData("$(env.name)")]
    [InlineData("%s")]
    [InlineData("%d")]
    [InlineData("%(name)s")]
    [InlineData("%(select)s")]
    [InlineData("%(env.name)d")]
    public void VariablesAreSingleTokens(string source)
    {
        AssertSingle(SqlTokenKind.Variable, source);
    }

    [Theory]
    [InlineData("10")]
    [InlineData("1.5")]
    [InlineData("1.")]
    [InlineData(".5")]
    [InlineData("1e5")]
    [InlineData("1.5E-3")]
    [InlineData("1.e+5")]
    [InlineData("1_000.000_5")]
    [InlineData("1.5f")]
    [InlineData("1F")]
    [InlineData("2d")]
    [InlineData("2D")]
    [InlineData("0x1F")]
    [InlineData("0XFFFF_FFFF")]
    [InlineData("0x_1F")]
    [InlineData("0x")]
    [InlineData("0b101")]
    [InlineData("0B1")]
    [InlineData("0O17")]
    [InlineData("0o_17")]
    public void NumbersAreSingleTokens(string source)
    {
        AssertSingle(SqlTokenKind.Number, source);
    }

    [Theory]
    [InlineData("<>")]
    [InlineData("<=")]
    [InlineData("!=")]
    [InlineData("||")]
    [InlineData("::")]
    [InlineData(":=")]
    [InlineData("=>")]
    [InlineData("->")]
    [InlineData("->>")]
    [InlineData("+=")]
    [InlineData("<@")]
    [InlineData("@>")]
    [InlineData("<=>")]
    [InlineData("<->")]
    [InlineData("!~~*")]
    [InlineData("<<<->")]
    [InlineData("@")]
    [InlineData(":")]
    [InlineData(".")]
    public void OperatorsAreSingleTokens(string source)
    {
        AssertSingle(SqlTokenKind.Operator, source);
    }

    [Theory]
    [InlineData("-- a 'b /*", SqlTokenKind.LineComment)]
    [InlineData("--", SqlTokenKind.LineComment)]
    [InlineData("/* a 'b -- c */", SqlTokenKind.BlockComment)]
    [InlineData("/* a\r\n   b */", SqlTokenKind.BlockComment)]
    [InlineData("/**/", SqlTokenKind.BlockComment)]
    [InlineData("/***/", SqlTokenKind.BlockComment)]
    public void CommentsAreSingleTokens(string source, SqlTokenKind kind)
    {
        AssertSingle(kind, source);
    }

    [Theory]
    [InlineData("a=@p", "a = @p")]
    [InlineData("a=:p", "a = :p")]
    [InlineData("a=?", "a = ?")]
    [InlineData("a=-1", "a = - 1")]
    [InlineData("a=.5", "a = .5")]
    [InlineData("(.5,.5);.5", "( .5 , .5 ) ; .5")]
    [InlineData("/* a */.5", "/* a */ .5")]
    [InlineData("a<@p", "a < @p")]
    [InlineData("a<@(b)", "a <@ ( b )")]
    [InlineData("a<-1", "a < - 1")]
    [InlineData("a||@p", "a || @p")]
    [InlineData("a||/* b */c", "a || /* b */ c")]
    [InlineData("?||'%'", "? || '%'")]
    [InlineData("a=%s", "a = %s")]
    [InlineData("a%s", "a %s")]
    [InlineData("a.%s_b", "a . % s_b")]
    [InlineData("%s.a", "%s . a")]
    [InlineData("a<%s", "a <% s")]
    [InlineData("a<%(b)s", "a < %(b)s")]
    [InlineData("a%%s", "a % % s")]
    [InlineData("a% s", "a % s")]
    [InlineData("a%st", "a % st")]
    [InlineData("a%S", "a % S")]
    [InlineData("a%b'1'", "a % b'1'")]
    [InlineData("a%(b)", "a % ( b )")]
    [InlineData("a%(b)c", "a % ( b ) c")]
    [InlineData("a%(b)st", "a % ( b ) st")]
    [InlineData("a%(b, c)s", "a % ( b , c ) s")]
    [InlineData("a%()s", "a % ( ) s")]
    [InlineData("a::int", "a :: int")]
    [InlineData("a->>'b'", "a ->> 'b'")]
    [InlineData("a~<=~b", "a ~ <= ~ b")]
    [InlineData("u.*", "u . *")]
    [InlineData("db..t", "db . . t")]
    [InlineData("t1.5a", "t1 . 5a")]
    [InlineData("1..5", "1 . . 5")]
    [InlineData("1END", "1 END")]
    [InlineData("1.END", "1. END")]
    [InlineData("1e5END", "1e5 END")]
    [InlineData("1e+5a", "1e+5 a")]
    [InlineData("1e-5a", "1e-5 a")]
    [InlineData("1.5a", "1.5 a")]
    [InlineData("0OR 1", "0 OR 1")]
    [InlineData("0XOR 1", "0 XOR 1")]
    [InlineData("0BETWEEN", "0 BETWEEN")]
    [InlineData("a-->b", "a -->b")]
    [InlineData("aN'b'", "aN 'b'")]
    [InlineData("q' b'", "q ' b'")]
    [InlineData("date'b'", "date 'b'")]
    [InlineData("a$$b$$", "a$$b$$")]
    [InlineData("a$(b)c", "a $(b) c")]
    [InlineData("a$(b,c)", "a$ ( b , c )")]
    [InlineData("@@@a", "@ @@a")]
    [InlineData("a[1]", "a [1]")]
    [InlineData("a[b[1]][2]", "a [b[1]] [2]")]
    [InlineData("a['x]y']", "a ['x]y']")]
    [InlineData("a['', b[1]]", "a ['', b[1]]")]
    [InlineData("(a)[1:2]", "( a ) [1:2]")]
    [InlineData("(a)[b[1]]", "( a ) [b[1]]")]
    [InlineData("\"a\"[b[1]]", "\"a\" [b[1]]")]
    [InlineData("@a[b[1]]", "@a [b[1]]")]
    [InlineData("a::int[]", "a :: int []")]
    [InlineData("ARRAY[[1,2],[3,4]]", "ARRAY [[1,2],[3,4]]")]
    [InlineData("ARRAY [[1,2],[3,4]]", "ARRAY [[1,2],[3,4]]")]
    [InlineData("SELECT[a]FROM[b]", "SELECT [a] FROM [b]")]
    [InlineData("SELECT[it's]", "SELECT [it's]")]
    [InlineData("SELECT[a[b]", "SELECT [a[b]")]
    [InlineData("dbo.[a]]b]", "dbo . [a]]b]")]
    public void TouchingTokensAreSplit(string source, string expected)
    {
        Assert.Equal(expected, String.Join(' ', Scan(source).Select(x => Text(source, x))));
    }

    [Theory]
    [InlineData("a b", 0)]
    [InlineData("a\tb", 0)]
    [InlineData("a\nb", 1)]
    [InlineData("a\r\nb", 1)]
    [InlineData("a\rb", 1)]
    [InlineData("a \r\n\t\r\n b", 2)]
    [InlineData("a\n\rb", 2)]
    public void LineBreaksBeforeTokenAreCounted(string source, int expected)
    {
        var token = Scan(source)[1];

        Assert.Equal(expected, token.LineBreaks);
        Assert.True(token.HasLeadingSpace);
    }

    [Theory]
    [InlineData("a/* \r\n */(b)")]
    [InlineData("a.b::c")]
    public void TouchingTokensHaveNoSpace(string source)
    {
        Assert.All(Scan(source), static x => Assert.Equal((0, false), (x.LineBreaks, x.HasLeadingSpace)));
    }

    [Theory]
    [InlineData("SELECT * FROM #t")]
    [InlineData("SELECT * FROM /* a */ #t")]
    [InlineData("SELECT * FROM a, #t")]
    [InlineData("SELECT * FROM a AS b, [c].d e, @f g, #t")]
    [InlineData("SELECT * FROM (SELECT a = 1) b, #t")]
    [InlineData("SELECT * FROM a -- b\r\n, #t")]
    [InlineData("SELECT * FROM a /* b */, #t")]
    [InlineData("SELECT * FROM a /* @formatter:off */ b /* @formatter:on */, #t")]
    [InlineData("SELECT * FROM #t a, #t b")]
    [InlineData("SELECT * FROM a INNER JOIN #t ON #t.Id = a.Id")]
    [InlineData("SELECT #t.*, #t.[Id], #t.\"Id\"")]
    [InlineData("SELECT * FROM tempdb..#t")]
    [InlineData("SELECT * INTO #t FROM a")]
    [InlineData("INSERT INTO #t (Id) VALUES (1)")]
    [InlineData("insert #t (Id) VALUES (1)")]
    [InlineData("UPDATE #t SET Id = 1")]
    [InlineData("UPDATE TOP (1) #t SET Id = 1")]
    [InlineData("UPDATE a, #t SET Id = 1")]
    [InlineData("UPDATE STATISTICS #t")]
    [InlineData("DELETE #t")]
    [InlineData("MERGE #t USING #t ON 1 = 1")]
    [InlineData("CREATE TABLE #t(Id int)")]
    [InlineData("CREATE INDEX ix ON #t (Id)")]
    [InlineData("CREATE STATISTICS st ON #t (Id)")]
    [InlineData("CREATE PROC #t AS SELECT 1")]
    [InlineData("CREATE PROCEDURE #t AS SELECT 1")]
    [InlineData("DROP TABLE #t, #t")]
    [InlineData("DROP TABLE IF EXISTS #t")]
    [InlineData("SET IDENTITY_INSERT #t ON")]
    [InlineData("EXEC #t")]
    [InlineData("EXECUTE #t")]
    public void TemporaryTableNamesAreRead(string source)
    {
        var names = Scan(source).Where(x => source[x.Range.Offset] == '#').ToList();

        Assert.Equal(source.Count(static x => x == '#'), names.Count);
        Assert.All(names, x => Assert.Equal((SqlTokenKind.Name, "#t"), (x.Kind, Text(source, x))));
    }

    [Theory]
    [InlineData("a", true)]
    [InlineData("_", true)]
    [InlineData("Z9_$#@", true)]
    [InlineData("\u540d\u524d", true)]
    [InlineData("", false)]
    [InlineData(" ", false)]
    [InlineData("9a", false)]
    [InlineData("$a", false)]
    [InlineData("#a", false)]
    [InlineData("@a", false)]
    [InlineData("a b", false)]
    [InlineData("a.b", false)]
    [InlineData("a-", false)]
    [InlineData("[a]", false)]
    [InlineData("a\n", false)]
    public void SingleWordsAreRecognized(string text, bool expected)
    {
        Assert.Equal(expected, SqlScanner.IsWord(text));
    }

    [Fact]
    public void GlobalTemporaryTableNameIsRead()
    {
        const string source = "SELECT * FROM ##t";

        Assert.Equal("##t", Text(source, Scan(source)[^1]));
    }

    [Theory]
    [InlineData("\u00A7# a")]
    [InlineData("\u00A7#a")]
    [InlineData("a, \u00A7#b")]
    [InlineData("SELECT 1 \u00A7#a")]
    [InlineData("SELECT a, \u00A7#b")]
    [InlineData("SELECT [a], \u00A7#b")]
    [InlineData("SELECT #t.a, \u00A7#b")]
    [InlineData("SELECT a, f(b), \u00A7#c")]
    [InlineData("SELECT a FROM t \u00A7#a")]
    [InlineData("SELECT a FROM t; SELECT b, \u00A7#c")]
    [InlineData("SELECT a FROM t\r\nSELECT b, \u00A7#c")]
    [InlineData("SELECT a FROM t WHERE a = \u00A7#b")]
    [InlineData("SELECT a FROM t ORDER BY a, \u00A7#b")]
    [InlineData("SELECT a FROM t WHERE a = b, \u00A7#c")]
    [InlineData("SELECT a FROM t JOIN u ON b, \u00A7#c")]
    [InlineData("SELECT a FROM t HAVING b, \u00A7#c")]
    [InlineData("UPDATE t SET a, \u00A7#b")]
    [InlineData("DELETE FROM t WHERE a, \u00A7#b")]
    [InlineData("DELETE FROM t OUTPUT a, \u00A7#b")]
    [InlineData("DELETE FROM t RETURNING a, \u00A7#b")]
    [InlineData("INSERT INTO t VALUES a, \u00A7#b")]
    [InlineData("SELECT a FROM t WHERE EXISTS \u00A7#a")]
    [InlineData("SELECT a FROM t JOIN u ON \u00A7#a")]
    [InlineData("SELECT f(a, \u00A7#b")]
    [InlineData("SELECT f(a) \u00A7#b")]
    [InlineData("SELECT 1 \u00A7#1.2")]
    [InlineData("SELECT 1 \u00A7#a. b")]
    [InlineData("SELECT * FROM \u00A7# a")]
    [InlineData("SELECT * FROM \u00A7###a")]
    [InlineData("SELECT a \u00A7#>> '{b}'")]
    [InlineData("/* a \u00A7/* b */ c */")]
    [InlineData("/* a \u00A7/*/")]
    [InlineData("/*\u00A7/* a */ b */")]
    [InlineData("SELECT '\u00A7\\' -- it's")]
    [InlineData("SELECT '\u00A7\\' -- it's\r\n+ '\\' -- it's")]
    [InlineData("SELECT \"\u00A7\\\" -- a \"b")]
    public void AmbiguousInputIsUnsupported(string source)
    {
        AssertDiagnostic(DiagnosticCodes.UnsupportedInput, source);
    }

    [Theory]
    [InlineData("SELECT \u00A7'a")]
    [InlineData("SELECT \u00A7N'a''")]
    [InlineData("SELECT \u00A7E'a\\'")]
    [InlineData("SELECT \u00A7'a\\")]
    [InlineData("SELECT \u00A7q'[a'")]
    [InlineData("SELECT \u00A7q'")]
    [InlineData("SELECT \u00A7$$a")]
    [InlineData("SELECT \u00A7$a$b$$")]
    [InlineData("SELECT \u00A7\"a")]
    [InlineData("SELECT \u00A7`a")]
    [InlineData("SELECT \u00A7[a")]
    [InlineData("SELECT a\u00A7[b")]
    [InlineData("SELECT \u00A7/* a")]
    [InlineData("SELECT \u00A7/*/")]
    [InlineData("SELECT \u00A7{{ a }}")]
    [InlineData("SELECT \u00A7${a}")]
    [InlineData("SELECT \u00A7#{a}")]
    [InlineData("SELECT a\u00A7}")]
    [InlineData("SELECT a\u00A7]")]
    [InlineData("SELECT \u00A7$")]
    [InlineData("SELECT a \u00A7\\ b")]
    [InlineData("SELECT a\u00A7\u001A")]
    [InlineData("SELECT 'a\\' \u00A7{")]
    [InlineData("SELECT 'a\\'b', \u00A7{")]
    public void UnreadableInputIsInvalid(string source)
    {
        AssertDiagnostic(DiagnosticCodes.InvalidStructure, source);
    }

    [Theory]
    [InlineData("SELECT {", "Unexpected character '{'.")]
    [InlineData("SELECT \u001A", "Unexpected character U+001A.")]
    [InlineData("SELECT 'a", "The string is not closed.")]
    [InlineData("SELECT q'[a", "The string is not closed.")]
    [InlineData("SELECT $$a", "The string is not closed.")]
    [InlineData("SELECT \"a", "The quoted name is not closed.")]
    [InlineData("SELECT [a", "The quoted name is not closed.")]
    [InlineData("SELECT /* a", "The comment is not closed.")]
    [InlineData("SELECT /* /* a */ */ 1", "'/*' in a comment can start a nested comment.")]
    [InlineData("SELECT 1 # a", "'#' can start a comment or a temporary table name.")]
    [InlineData("SELECT '\\' -- it's", "A backslash before a quote can be an escape or a part of the text.")]
    public void MessageShowsCause(string source, string expected)
    {
        Assert.Equal(expected, SqlScanner.Scan(source, DirectiveSyntax.Accessor, TestContext.Current.CancellationToken).Diagnostic?.Message);
    }

    [Fact]
    public void DiagnosticHasLineAndColumn()
    {
        var diagnostic = SqlScanner.Scan("SELECT 1;\r\nSELECT 'a\r\n", DirectiveSyntax.Accessor, TestContext.Current.CancellationToken).Diagnostic;

        Assert.Equal((2, 8, 18), (diagnostic?.Line, diagnostic?.Column, diagnostic?.Offset));
    }

    [Theory]
    [InlineData(@"SELECT 'C:\', 'a'", @"SELECT|'C:\'|,|'a'")]
    [InlineData(@"SELECT 'C:' + '\' + a + '\'", @"SELECT|'C:'|+|'\'|+|a|+|'\'")]
    [InlineData(@"SELECT 'it\'s', 'a'", @"SELECT|'it\'s'|,|'a'")]
    [InlineData(@"SELECT 'it\'s', 'a\'b'", @"SELECT|'it\'s'|,|'a\'b'")]
    [InlineData(@"SELECT ""a\""b"", 'c'", @"SELECT|""a\""b""|,|'c'")]
    [InlineData(@"SELECT E'it\'s', 'C:\'", @"SELECT|E'it\'s'|,|'C:\'")]
    [InlineData(@"SELECT 'a' ESCAPE '\' -- it's", @"SELECT|'a'|ESCAPE|'\'|-- it's")]
    [InlineData(@"SELECT 'a' ESCAPE '\''", @"SELECT|'a'|ESCAPE|'\''")]
    [InlineData(@"SELECT 'a' ESCAPE N'\' -- it's", @"SELECT|'a'|ESCAPE|N'\'|-- it's")]
    [InlineData(@"SELECT 'it\'s' LIKE 'a' ESCAPE '\\'", @"SELECT|'it\'s'|LIKE|'a'|ESCAPE|'\\'")]
    public void BackslashFollowsReadableForm(string source, string expected)
    {
        Assert.Equal(expected, String.Join('|', Scan(source).Select(x => Text(source, x))));
    }

    [Theory]
    [InlineData("/*@ id */1", "1", "")]
    [InlineData("/* id */1", "1", "")]
    [InlineData("/*# order */Id DESC", "Id", "DESC")]
    [InlineData("/*@ id */-1.5", "- 1.5", "")]
    [InlineData("/*@ id */1::int", "1 :: int", "")]
    [InlineData("/*@ id */1 ::int", "1", "::")]
    [InlineData("/*@ id */1;", "1", "")]
    [InlineData("/*@ id */1 ;", "1", ";")]
    [InlineData("/*@ id */1 , 2", "1", "")]
    [InlineData("(/*@ id */1 )", "1", "")]
    [InlineData("/*@ id */f(1) ;", "f", "")]
    [InlineData("/*@ name */'a'", "'a'", "")]
    [InlineData("/*@ name */'a'::text ;", "'a'", "")]
    [InlineData("/*@ name */N'a' ;", "N'a'", "")]
    [InlineData("/*@ name */$$a$$::text ;", "$$a$$ :: text", ";")]
    [InlineData("/*@ a */1/*@ b */'c' ;", "1 /*@ b */ 'c'", ";")]
    [InlineData("/*@ ids */(1, 2) ;", "", "")]
    [InlineData("/*% if (a) { */1 ;", "", "")]
    [InlineData("-- a\r\n1 ;", "", "")]
    public void SampleValueTouchesComment(string source, string value, string after)
    {
        AssertSampleValue(DirectiveSyntax.Accessor, source, value, after);
    }

    [Theory]
    [InlineData(DirectiveSyntax.Accessor, "/*@ id */ 1 ;", ";")]
    [InlineData(DirectiveSyntax.Accessor, "/*@ id */\r\n1\r\n;", ";")]
    [InlineData(DirectiveSyntax.Accessor, "/*# order */ t.[Id] ;", ";")]
    [InlineData(DirectiveSyntax.Accessor, "/* @id */ -@a ;", ";")]
    [InlineData(DirectiveSyntax.Accessor, "/*@ id */ a+1 ;", ";")]

    [InlineData(DirectiveSyntax.Accessor, "/*@ id */ t.from ;", ";")]
    [InlineData(DirectiveSyntax.Accessor, "/*@ id */ null::int ;", ";")]
    [InlineData(DirectiveSyntax.Accessor, "/*@ id */ a::time ;", ";")]
    [InlineData(DirectiveSyntax.Accessor, "/*@ id */ a::timestamp ;", ";")]
    [InlineData(DirectiveSyntax.Accessor, "/*@ id */ a::into ;", "")]
    [InlineData(DirectiveSyntax.Accessor, "/*@ id */ a::(int) ;", "")]
    [InlineData(DirectiveSyntax.Accessor, "/*@ id */ =1 ;", "")]
    [InlineData(DirectiveSyntax.Accessor, "/*@ id */ 1=b ;", "")]
    [InlineData(DirectiveSyntax.Accessor, "/*@ id */ [a]b ;", "")]
    [InlineData(DirectiveSyntax.Accessor, "/*@ id */ *from ;", "")]
    [InlineData(DirectiveSyntax.Accessor, "/*@ id */ 1;", "")]
    [InlineData(DirectiveSyntax.Accessor, "/*@ id */ 1 , 2 ;", "")]
    [InlineData(DirectiveSyntax.Accessor, "/*@ id */ 1 DESC ;", "")]
    [InlineData(DirectiveSyntax.Accessor, "/*@ name */ 'a' ;", "")]
    [InlineData(DirectiveSyntax.Accessor, "/*@ ids */ (1, 2) ;", "")]
    [InlineData(DirectiveSyntax.Accessor, "/*@ id */ f(1) ;", "")]
    [InlineData(DirectiveSyntax.Accessor, "/*@ id */ ;", "")]
    [InlineData(DirectiveSyntax.Accessor, "/* id */ 1 ;", "")]
    [InlineData(DirectiveSyntax.Accessor, "1 ;", "")]
    [InlineData(DirectiveSyntax.Accessor, " 1 ;", "")]
    [InlineData(DirectiveSyntax.Doma, "/*# order */ Id ;", "")]
    [InlineData(DirectiveSyntax.S2Dao, "/*@ id */ 1 ;", "")]
    public void SemicolonFollowsSeparateValue(DirectiveSyntax syntax, string source, string after)
    {
        AssertSampleValue(syntax, source, String.Empty, after);
    }

    [Theory]
    [InlineData(DirectiveSyntax.Accessor, "/*IF a */1 ;", "1", ";")]
    [InlineData(DirectiveSyntax.Doma, "/*IF a */1 ;", "1", ";")]
    [InlineData(DirectiveSyntax.S2Dao, "/*IF a */1 ;", "", "")]
    [InlineData(DirectiveSyntax.Accessor, "/*%if a */1 ;", "", "")]
    [InlineData(DirectiveSyntax.Doma, "/*%if a */1 ;", "", "")]
    [InlineData(DirectiveSyntax.S2Dao, "/*%if a */1 ;", "1", ";")]
    [InlineData(DirectiveSyntax.Accessor, "/*%expand*/* ;", "", "")]
    [InlineData(DirectiveSyntax.Doma, "/*%expand*/* ;", "*", ";")]
    public void DirectivesHaveNoSampleValue(DirectiveSyntax syntax, string source, string value, string after)
    {
        AssertSampleValue(syntax, source, value, after);
    }

    [Theory]
    [InlineData("/*@ a */1/*% } */", "1", "")]
    [InlineData("/*@ a */1/*% } */+ 2", "1", "")]
    [InlineData("/*@ a */1/*% } */ ;", "1", "")]
    [InlineData("/*@ a */1 /*% } */ ;", "1", "")]
    [InlineData("/*@ a */1 /*% } */+ 2 ;", "1", "")]
    [InlineData("/*@ a */(1/*% } */)", "", "")]
    [InlineData("/*@ a *//*% if (b) { */1 ;", "", "")]
    [InlineData("/*% if (a) { *//*@ b */1/* c */::int ;", "1 /* c */ :: int", ";")]
    public void DirectiveEndsSampleValue(string source, string value, string after)
    {
        AssertSampleValue(DirectiveSyntax.Accessor, source, value, after);
    }

    [Theory]
    [InlineData("GO", "{GO}")]
    [InlineData("go", "{go}")]
    [InlineData("Go 5", "{Go 5}")]
    [InlineData("GO  ", "{GO}")]
    [InlineData("GO 5  ", "{GO 5}")]
    [InlineData("  GO", "{GO}")]
    [InlineData("GO\r\nGO", "{GO} {GO}")]
    [InlineData("SELECT 1\r\nGO\r\nSELECT 2", "SELECT 1 {GO} SELECT 2")]
    [InlineData("SELECT 1\nGO\nSELECT 2", "SELECT 1 {GO} SELECT 2")]
    [InlineData("GO -- a", "{GO} -- a")]
    [InlineData("GO 5 -- a", "{GO 5} -- a")]
    [InlineData("GO/* a */", "{GO} /* a */")]
    [InlineData("SELECT a,\r\nGO", "SELECT a , {GO}")]
    [InlineData("SELECT 1)\r\nGO", "SELECT 1 ) {GO}")]
    [InlineData("/", "{/}")]
    [InlineData("SELECT 1\r\n  /  \r\nSELECT 2", "SELECT 1 {/} SELECT 2")]
    public void BatchEndsAreToolLines(string source, string expected)
    {
        AssertRanges(SqlTokenKind.ToolLine, source, expected);
    }

    [Theory]
    [InlineData("SELECT 1 GO")]
    [InlineData("GO5")]
    [InlineData("GO;")]
    [InlineData("GO a")]
    [InlineData("GO 5 a")]
    [InlineData("GOTO a")]
    [InlineData("GO.a")]
    [InlineData("SELECT (1\r\nGO\r\n)")]
    [InlineData("SELECT 1 /\r\n2")]
    [InlineData("SELECT 1\r\n/ 2")]
    [InlineData("SELECT (1\r\n/\r\n2)")]
    [InlineData("SELECT 1\r\n/ -- a\r\n2")]
    public void OtherLinesAreNotBatchEnds(string source)
    {
        Assert.DoesNotContain(Scan(source), static x => x.Kind == SqlTokenKind.ToolLine);
    }

    [Theory]
    [InlineData(":setvar a \"b\"")]
    [InlineData(":r .\\a.sql")]
    [InlineData(":connect a")]
    [InlineData(":on error exit")]
    [InlineData(":out a.txt")]
    [InlineData(":error a.txt")]
    [InlineData(":perftrace a.txt")]
    [InlineData(":xml on")]
    [InlineData(":XML ON")]
    [InlineData(":exit")]
    [InlineData(":exit(SELECT 1)")]
    [InlineData(":exit (SELECT 1")]
    [InlineData(":quit")]
    [InlineData(":ed")]
    [InlineData(":help")]
    [InlineData(":list")]
    [InlineData(":listvar")]
    [InlineData(":reset")]
    [InlineData(":serverlist")]
    [InlineData("!!dir")]
    [InlineData(":!!dir 'a")]
    [InlineData("\\d a")]
    [InlineData("\\echo 'a")]
    [InlineData("\\i a.sql")]
    [InlineData("\\copy a FROM b.csv")]
    [InlineData("\\copy a TO stdout")]
    [InlineData("\\.")]
    public void CommandsAreToolLines(string line)
    {
        AssertSingle(SqlTokenKind.ToolLine, line);

        var source = $"SELECT 1\r\n  {line}  \r\nSELECT 2";
        Assert.Equal(line, Text(source, Assert.Single(Scan(source), static x => x.Kind == SqlTokenKind.ToolLine)));
    }

    [Theory]
    [InlineData("SELECT\r\n:r a")]
    [InlineData("SELECT 1,\r\n:r a")]
    [InlineData("SELECT 1\r\nWHERE a =\r\n:on a")]
    [InlineData("WHERE a = 1 AND\r\n:exit")]
    [InlineData("VALUES (1,\r\n:quit\r\n)")]
    [InlineData("SELECT 1 :r a")]
    [InlineData(":setvar")]
    [InlineData(":r")]
    [InlineData(":r::int")]
    [InlineData(":r1 a")]
    [InlineData(":a b")]
    [InlineData(":list (1)")]
    [InlineData(":r = 1")]
    [InlineData(":setvar := 1")]
    [InlineData("a\r\n!= b")]
    public void OtherVariablesAreNotCommands(string source)
    {
        Assert.DoesNotContain(Scan(source), static x => x.Kind == SqlTokenKind.ToolLine);
    }

    [Theory]
    [InlineData("COPY a FROM stdin;\r\n1\t(b\r\n\\.\r\nSELECT 1", "COPY a FROM stdin ; {1\t(b\r\n\\.} SELECT 1")]
    [InlineData("copy a (b) from STDIN with (format csv); -- c\r\n1\r\n\\.", "copy a ( b ) from STDIN with ( format csv ) ; -- c {1\r\n\\.}")]
    [InlineData("COPY a FROM -- b\r\nstdin;\r\n1\r\n\\.", "COPY a FROM -- b stdin ; {1\r\n\\.}")]
    [InlineData("COPY a FROM stdin;\r\n1 \\.\r\n\\.a\r\n'\r\n\\.  \r\nSELECT 1", "COPY a FROM stdin ; {1 \\.\r\n\\.a\r\n'\r\n\\.} SELECT 1")]
    [InlineData("COPY a FROM stdin;\n\n1\n\\.\nSELECT 1", "COPY a FROM stdin ; {\n1\n\\.} SELECT 1")]
    [InlineData("COPY a FROM stdin;\r\n\\.\r\nSELECT 1", "COPY a FROM stdin ; {\\.} SELECT 1")]
    [InlineData("COPY a FROM stdin;\r\n1\r\n", "COPY a FROM stdin ; {1\r\n}")]
    [InlineData("COPY a FROM stdin;", "COPY a FROM stdin ;")]
    [InlineData("COPY a /* @formatter:off */ (b) /* @formatter:on */ FROM stdin;\r\n1\r\n\\.", "COPY a /* @formatter:off */ (b) /* @formatter:on */ FROM stdin ; {1\r\n\\.}")]
    [InlineData("COPY a (/* @formatter:off */ b; /* @formatter:on */) FROM stdin;\r\n1\r\n\\.", "COPY a ( /* @formatter:off */ b; /* @formatter:on */ ) FROM stdin ; {1\r\n\\.}")]
    [InlineData("COPY a FROM stdin; SELECT 1\r\nSELECT 2", "COPY a FROM stdin ; SELECT 1 SELECT 2")]
    [InlineData("COPY a FROM stdin; (\r\nSELECT 1)", "COPY a FROM stdin ; ( SELECT 1 )")]
    [InlineData("COPY a FROM stdin; )\r\nSELECT 1", "COPY a FROM stdin ; ) SELECT 1")]
    [InlineData("COPY a FROM 'b';\r\nSELECT 1", "COPY a FROM 'b' ; SELECT 1")]
    [InlineData("COPY a TO stdout;\r\nSELECT 1", "COPY a TO stdout ; SELECT 1")]
    [InlineData("SELECT stdin FROM stdin;\r\nSELECT 1", "SELECT stdin FROM stdin ; SELECT 1")]
    [InlineData("\\copy a FROM stdin\r\n1\t(b\r\n\\.\r\nSELECT 1", "{\\copy a FROM stdin\r\n1\t(b\r\n\\.} SELECT 1")]
    [InlineData("\\copy a from  STDIN with csv\r\n1", "{\\copy a from  STDIN with csv\r\n1}")]
    [InlineData("\\copy a from stdinx\r\nSELECT 1", "{\\copy a from stdinx} SELECT 1")]
    public void CopyDataIsSingleToken(string source, string expected)
    {
        AssertRanges(SqlTokenKind.ToolLine, source, expected);
    }

    [Fact]
    public void BlankLinesInFrontOfDataBelongToData()
    {
        Assert.Equal(1, Scan("COPY a FROM stdin;\r\n\r\n1\r\n\\.")[^1].LineBreaks);
    }

    [Theory]
    [InlineData("DELIMITER $$\r\nCREATE PROCEDURE a() SELECT '1$$\r\nDELIMITER ;\r\nSELECT 1", "{DELIMITER $$\r\nCREATE PROCEDURE a() SELECT '1$$\r\nDELIMITER ;} SELECT 1")]
    [InlineData("SELECT 1;\r\ndelimiter //\na//\n  delimiter ;  \nSELECT 1", "SELECT 1 ; {delimiter //\na//\n  delimiter ;} SELECT 1")]
    [InlineData("-- a\r\nDELIMITER //\r\na\r\n\r\n", "-- a {DELIMITER //\r\na}")]
    [InlineData("GO\r\nDELIMITER ;\r\nSELECT 1", "{GO} {DELIMITER ;} SELECT 1")]
    [InlineData("SELECT a\r\nDELIMITER, b", "SELECT a DELIMITER , b")]
    [InlineData("SELECT a\r\nDELIMITER b", "SELECT a DELIMITER b")]
    [InlineData("a\r\nDELIMITER b", "a DELIMITER b")]
    [InlineData("DELIMITER", "DELIMITER")]
    [InlineData("DELIMITERS a", "DELIMITERS a")]
    public void DelimiterRangeIsSingleToken(string source, string expected)
    {
        AssertRanges(SqlTokenKind.ToolLine, source, expected);
    }

    [Theory]
    [InlineData("SELECT 1\r\n-- @formatter:off\r\nSELECT  'a,  (\r\n-- @formatter:on\r\nFROM b", "SELECT 1 {-- @formatter:off\r\nSELECT  'a,  (} -- @formatter:on FROM b")]
    [InlineData("SELECT /* @formatter:off */ a,  b /* @formatter:on */ FROM c", "SELECT {/* @formatter:off */ a,  b} /* @formatter:on */ FROM c")]
    [InlineData("--@formatter:off a, b\na\n--@formatter:on a\nb", "{--@formatter:off a, b\na} --@formatter:on a b")]
    [InlineData("-- @formatter:off\r\na\r\n/*\r\n@formatter:on */ b", "{-- @formatter:off\r\na} /*\r\n@formatter:on */ b")]
    [InlineData("-- @formatter:off\r\na --  @formatter:on\r\nb", "{-- @formatter:off\r\na} --  @formatter:on b")]
    [InlineData("-- @formatter:off\r\na\r\n-- @formatter:onx\r\n--- @formatter:on\r\n@formatter:on\r\n-- @formatter:off\r\nb\r\n\r\n", "{-- @formatter:off\r\na\r\n-- @formatter:onx\r\n--- @formatter:on\r\n@formatter:on\r\n-- @formatter:off\r\nb}")]
    [InlineData("-- @formatter:off\r\na @formatter:on@formatter:on\r\n-- @formatter:on\r\nb", "{-- @formatter:off\r\na @formatter:on@formatter:on} -- @formatter:on b")]
    [InlineData("-- @formatter:off\r\n-- @formatter:on\r\na", "{-- @formatter:off} -- @formatter:on a")]
    [InlineData("-- @formatter:off\r\na --\r\n@formatter:on\r\nb", "{-- @formatter:off\r\na --\r\n@formatter:on\r\nb}")]
    [InlineData("-- @formatter:off", "{-- @formatter:off}")]
    [InlineData("-- @formatter:off\r\nGO\r\n-- @formatter:on\r\nGO", "{-- @formatter:off\r\nGO} -- @formatter:on GO")]
    [InlineData("(-- @formatter:off\r\n)\r\n-- @formatter:on\r\n)", "( {-- @formatter:off\r\n)} -- @formatter:on )")]
    public void ExcludedRangeIsSingleToken(string source, string expected)
    {
        AssertRanges(SqlTokenKind.ExcludedRange, source, expected);
    }

    [Theory]
    [InlineData("-- @formatter:on\r\na")]
    [InlineData("-- @formatter:offx\r\na")]
    [InlineData("-- @formatter:off_\r\na")]
    [InlineData("-- @Formatter:off\r\na")]
    [InlineData("-- a @formatter:off\r\na")]
    [InlineData("--- @formatter:off\r\na")]
    [InlineData("'-- @formatter:off'\r\na")]
    public void OtherCommentsAreNotExcluded(string source)
    {
        Assert.Equal(2, Scan(source).Length);
        Assert.DoesNotContain(Scan(source), static x => x.Kind == SqlTokenKind.ExcludedRange);
    }

    [Theory]
    [InlineData("SELECT a", SqlKeyword.Select, SqlKeyword.None)]
    [InlineData("order By", SqlKeyword.Order, SqlKeyword.By)]
    [InlineData("a.Limit", SqlKeyword.None, SqlKeyword.None, SqlKeyword.None)]
    [InlineData("Limit . a", SqlKeyword.None, SqlKeyword.None, SqlKeyword.None)]
    [InlineData("[Select] \"Select\" `Select`", SqlKeyword.None, SqlKeyword.None, SqlKeyword.None)]
    [InlineData("@select 'select'", SqlKeyword.None, SqlKeyword.None)]
    [InlineData("/* a */select", SqlKeyword.None, SqlKeyword.Select)]
    [InlineData("/* a */1::date", SqlKeyword.None, SqlKeyword.None, SqlKeyword.None, SqlKeyword.None)]
    [InlineData("/* a */1/* b */select from", SqlKeyword.None, SqlKeyword.None, SqlKeyword.None, SqlKeyword.None, SqlKeyword.From)]
    public void KeywordsAreRead(string source, params SqlKeyword[] expected)
    {
        Assert.Equal(expected, Scan(source).Select(static x => x.Keyword));
    }

    [Theory]
    [InlineData("a = b + ( c , d ) e", "0101101000")]
    [InlineData("SELECT * , a * b * c FROM t", "1010101010")]
    [InlineData("a * -- b\r\n * c", "01100")]
    [InlineData("a AND b = 'c' OR 1", "0101010")]
    [InlineData("a = - b", "0110")]
    [InlineData("UPDATE t SET a", "0010")]
    [InlineData("UPDATE SET a UPDATE Limit SET a", "0100010")]
    [InlineData("SELECT Limit LIMIT Limit OFFSET 1", "101010")]
    [InlineData("= -- @formatter:off\r\na\r\n-- @formatter:on\r\nb", "1000")]
    [InlineData("= -- a\r\n/* b */ c", "1110")]
    public void OperandsAreExpected(string source, string expected)
    {
        Assert.Equal(expected, String.Concat(Scan(source).Select(static x => x.ExpectsOperand ? '1' : '0')));
    }

    [Theory]
    [InlineData("a AND")]
    [InlineData("a AS")]
    [InlineData("a BETWEEN")]
    [InlineData("a IN")]
    [InlineData("a IS")]
    [InlineData("a JOIN")]
    [InlineData("a LIKE")]
    [InlineData("a NOT")]
    [InlineData("a OR")]
    [InlineData("a STRAIGHT_JOIN")]
    [InlineData("a APPLY")]
    [InlineData("a LIMIT")]
    [InlineData("a OFFSET")]
    [InlineData("a OUTPUT")]
    [InlineData("a RETURNING")]
    [InlineData("a SET")]
    [InlineData("a USING")]
    [InlineData("a WHERE")]
    [InlineData("a HAVING")]
    [InlineData("CASE")]
    [InlineData("CASE WHEN")]
    [InlineData("CASE WHEN a THEN")]
    [InlineData("CASE WHEN a THEN b ELSE")]
    [InlineData("SELECT DISTINCT")]
    [InlineData("EXISTS")]
    [InlineData("FROM")]
    [InlineData("INTO")]
    [InlineData("ORDER BY")]
    [InlineData("TABLE")]
    [InlineData("WITH")]
    [InlineData("WITH RECURSIVE")]
    public void WordsExpectOperands(string source)
    {
        Assert.True(Scan(source)[^1].ExpectsOperand);
    }

    [Theory]
    [InlineData("/*% if (a) { */", DirectiveSyntax.Accessor, DirectiveKind.Open)]
    [InlineData("/*%if a*/", DirectiveSyntax.Doma, DirectiveKind.Open)]
    [InlineData("/*END*/", DirectiveSyntax.S2Dao, DirectiveKind.Close)]
    [InlineData("/*END*/", DirectiveSyntax.Accessor, DirectiveKind.None)]
    [InlineData("--% if (a) {", DirectiveSyntax.Accessor, DirectiveKind.None)]
    public void DirectivesAreRead(string source, DirectiveSyntax syntax, DirectiveKind expected)
    {
        var tokens = SqlScanner.Scan(source, syntax, TestContext.Current.CancellationToken).Tokens.ToArray();

        Assert.Equal(expected, Assert.Single(tokens).Directive);
    }

    [Fact]
    public void ManyTokensAreScanned()
    {
        var source = String.Concat(Enumerable.Repeat("a,", 5000));

        var tokens = Scan(source);

        Assert.Equal(source.Length, tokens.Length);
        Assert.Equal(new TextRange(source.Length - 1, 1), tokens[^1].Range);
    }

    [Theory]
    [MemberData(nameof(Fixtures))]
    public void OnlySpacesAreBetweenTokens(string name)
    {
        var fixture = FixtureCase.Load(name);
        if (fixture.Status != FormatStatus.Success)
        {
            return;
        }

        var end = 0;
        foreach (var token in Scan(fixture.Input))
        {
            Assert.True(String.IsNullOrWhiteSpace(fixture.Input[end..token.Range.Offset]));
            Assert.True(token.Range.Length > 0);
            end = token.Range.End;
        }

        Assert.True(String.IsNullOrWhiteSpace(fixture.Input[end..]));
    }

    [Theory]
    [InlineData("")]
    [InlineData(" \r\n\t")]
    public void BlankSourceHasNoTokens(string source)
    {
        Assert.Empty(Scan(source));
    }

    [Fact]
    public void CanceledRequestThrows()
    {
        using var cts = new CancellationTokenSource();
        cts.Cancel();

        Assert.Throws<OperationCanceledException>(() => SqlScanner.Scan("SELECT 1;", DirectiveSyntax.Accessor, cts.Token));
    }

    private static void AssertSingle(SqlTokenKind kind, string source)
    {
        var token = Assert.Single(Scan(source));

        Assert.Equal(kind, token.Kind);
        Assert.Equal(new TextRange(0, source.Length), token.Range);
    }

    private static void AssertRanges(SqlTokenKind kind, string source, string expected)
    {
        Assert.Equal(expected, String.Join(' ', Scan(source).Select(x => x.Kind == kind ? $"{{{Text(source, x)}}}" : Text(source, x))));
    }

    private static void AssertDiagnostic(string code, string source)
    {
        var offset = source.IndexOf(Marker, StringComparison.Ordinal);

        var diagnostic = SqlScanner.Scan(source.Remove(offset, 1), DirectiveSyntax.Accessor, TestContext.Current.CancellationToken).Diagnostic;

        Assert.NotNull(diagnostic);
        Assert.Equal($"{code} {offset.ToString(CultureInfo.InvariantCulture)}", $"{diagnostic.Code} {diagnostic.Offset?.ToString(CultureInfo.InvariantCulture)}");
    }

    private static void AssertSampleValue(DirectiveSyntax syntax, string source, string value, string after)
    {
        var tokens = Scan(source, syntax);

        Assert.Equal(value, String.Join(' ', tokens.Where(static x => x.IsSampleValue).Select(x => Text(source, x))));
        Assert.Equal(after, String.Join(' ', tokens.Where(static x => x.IsAfterSampleValue).Select(x => Text(source, x))));
    }

    private static SqlToken[] Scan(string source, DirectiveSyntax syntax = DirectiveSyntax.Accessor)
    {
        var result = SqlScanner.Scan(source, syntax, TestContext.Current.CancellationToken);

        Assert.Null(result.Diagnostic);
        return result.Tokens.ToArray();
    }

    private static string Text(string source, SqlToken token) => source.Substring(token.Range.Offset, token.Range.Length);
}
