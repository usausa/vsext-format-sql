namespace BeaverKnife.FormatSql.Core.Formatting;

using BeaverKnife.FormatSql.Core.Options;
using BeaverKnife.FormatSql.Core.Syntax;

public sealed class TokenSpacingTests
{
    [Theory]
    [InlineData("SELECT a ,b , c", "SELECT a, b, c")]
    [InlineData("SELECT a;  SELECT b ;", "SELECT a;\nSELECT b;")]
    [InlineData("SELECT f( a )", "SELECT f(a)")]
    [InlineData("SELECT ( ( a ) )", "SELECT ((a))")]
    [InlineData("SELECT   a\t+  b", "SELECT a + b")]
    [InlineData("SELECT a+b, a +b, a+ b", "SELECT a+b, a +b, a+ b")]
    [InlineData("SELECT t.*, u . *, *", "SELECT t.*, u . *, *")]
    [InlineData("SELECT*FROM t", "SELECT*FROM t")]
    public void SpacesAreNormalized(string source, string expected)
    {
        Assert.Equal(expected, Format(source));
    }

    [Theory]
    [InlineData("SELECT a.b, c . d, e. f", "SELECT a.b, c . d, e. f")]
    [InlineData("SELECT a::int, b :: int", "SELECT a::int, b :: int")]
    [InlineData("SELECT a->'b', a ->> 'b', a#>>'{b}'", "SELECT a->'b', a ->> 'b', a#>>'{b}'")]
    [InlineData("SELECT a||b, a || b", "SELECT a||b, a || b")]
    [InlineData("SELECT @a:=1, @b+=1, f(a=>1)", "SELECT @a:=1, @b+=1, f(a=>1)")]
    [InlineData("SELECT - -1, -a, a - -1, a*-1, ~a", "SELECT - -1, -a, a - -1, a*-1, ~a")]
    [InlineData("SELECT a[1], b [1], c[1:2]", "SELECT a[1], b [1], c[1:2]")]
    [InlineData("SELECT N'a', U&'a', date'a', 'a' 'b'", "SELECT N'a', U&'a', date'a', 'a' 'b'")]
    [InlineData("SELECT a FROM t FOR XML PATH('b'), ROOT('c')", "SELECT a FROM t FOR XML PATH('b'), ROOT('c')")]
    [InlineData("SELECT a FROM t FOR XML RAW('b')", "SELECT a FROM t FOR XML RAW('b')")]
    [InlineData("SELECT a FROM t FOR XML RAW  ('b')", "SELECT a FROM t FOR XML RAW ('b')")]
    [InlineData("SELECT a FROM t FOR XML AUTO, XMLSCHEMA('b'), ROOT ('c')", "SELECT a FROM t FOR XML AUTO, XMLSCHEMA('b'), ROOT ('c')")]
    public void OtherSpacesAreKept(string source, string expected)
    {
        Assert.Equal(expected, Format(source));
    }

    [Theory]
    [InlineData("a=1", "a = 1")]
    [InlineData("a= 1", "a = 1")]
    [InlineData("a <>b", "a <> b")]
    [InlineData("a!=b", "a != b")]
    [InlineData("a<b", "a < b")]
    [InlineData("a<=b", "a <= b")]
    [InlineData("a>b", "a > b")]
    [InlineData("a>=b", "a >= b")]
    [InlineData("a==b", "a == b")]
    [InlineData("a<=>b", "a <=> b")]
    [InlineData("a!<b", "a !< b")]
    [InlineData("a!>b", "a !> b")]
    [InlineData("a^=b", "a ^= b")]
    [InlineData("a~=b", "a ~= b")]
    [InlineData("a=-1", "a = -1")]
    [InlineData("a<+1", "a < +1")]
    [InlineData("a=@b", "a = @b")]
    [InlineData("a=:b", "a = :b")]
    [InlineData("a=%s", "a = %s")]
    [InlineData("a<%(b)s", "a < %(b)s")]
    [InlineData("a='b'", "a = 'b'")]
    [InlineData("(a)=(b)", "(a) = (b)")]
    public void ComparisonOperatorsAreSeparated(string source, string expected)
    {
        Assert.Equal($"SELECT a FROM t WHERE {expected}", Format($"SELECT a FROM t WHERE {source}"));
    }

    [Theory]
    [InlineData("a=~b", "a =~b")]
    [InlineData("a<%s", "a<%s")]
    [InlineData("a~=-1", "a ~= -1")]
    [InlineData("a<@b", "a <@b")]
    [InlineData("a<@@b", "a <@@b")]
    [InlineData("a<=@b", "a <= @b")]
    [InlineData("a!<@b", "a !< @b")]
    [InlineData("a@>'b'", "a@> 'b'")]
    [InlineData("@a@>1", "@a@> 1")]
    [InlineData("a#>'{b}'=1", "a#> '{b}' = 1")]
    [InlineData("a#=1", "a# = 1")]
    public void TouchingOperatorsAreKept(string source, string expected)
    {
        Assert.Equal($"SELECT a FROM t WHERE {expected}", Format($"SELECT a FROM t WHERE {source}"));
    }

    [Theory]
    [InlineData("SELECT COUNT(*)AS c FROM t", "SELECT COUNT(*) AS c FROM t")]
    [InlineData("SELECT f(a)b, 'a'b, [a]b, \"a\"b, a[1]b", "SELECT f(a) b, 'a' b, [a] b, \"a\" b, a[1] b")]
    [InlineData("SELECT CASE WHEN a = 'b'THEN'c'ELSE[d]END FROM t", "SELECT CASE WHEN a = 'b' THEN 'c' ELSE [d] END FROM t")]
    [InlineData("SELECT a AS[b], c AS\"d\" FROM[t]", "SELECT a AS [b], c AS \"d\" FROM [t]")]
    [InlineData("SELECT a FROM t WHERE a LIKE:b AND c = :d AND e LIKE'f'AND:g = 1 LIMIT?", "SELECT a FROM t WHERE a LIKE :b AND c = :d AND e LIKE 'f' AND :g = 1 LIMIT ?")]
    [InlineData("SELECT /*@ p */'a'b, /*@ q */(1, 2)c", "SELECT /*@ p */'a' b, /*@ q */(1, 2) c")]
    [InlineData("DELETE FROM[t]WHERE(a = 1)OR(b = 2)", "DELETE FROM [t] WHERE (a = 1) OR (b = 2)")]
    public void TouchingWordsAreSeparated(string source, string expected)
    {
        Assert.Equal(expected, Format(source));
    }

    [Theory]
    [InlineData("SELECT ARRAY[1], ARRAY [1], b::int, (c).d, e||'f', 1g")]
    [InlineData("SELECT 'a'/* b */c, (a)/* b */d")]
    [InlineData("SELECT 'a'\u3000b, (a)\u3000b")]
    [InlineData("SELECT $(a)b FROM $(c)d")]
    [InlineData("SELECT 1AND 2, *, (a)*2, 'a'::int")]
    public void OtherTouchingTokensAreKept(string source)
    {
        Assert.Equal(source, Format(source));
    }

    [Theory]
    [InlineData("SELECT a FROM t WHERE a IN(1,2) AND(b = 1) AND NOT(c = 1) AND EXISTS(1)", "SELECT a FROM t WHERE a IN (1, 2) AND (b = 1) AND NOT (c = 1) AND EXISTS (1)")]
    [InlineData("SELECT SUM(a)OVER(PARTITION BY b) FROM t", "SELECT SUM(a) OVER (PARTITION BY b) FROM t")]
    [InlineData("SELECT TOP(10)a, b FROM t", "SELECT TOP (10) a, b FROM t")]
    [InlineData("SELECT LEFT(a, 1), LEFT (a, 1), COUNT( * ), a (1) FROM t", "SELECT LEFT(a, 1), LEFT (a, 1), COUNT(*), a (1) FROM t")]
    [InlineData("SELECT a FROM t WHERE a = ANY(b) AND a = ALL (b)", "SELECT a FROM t WHERE a = ANY (b) AND a = ALL (b)")]
    [InlineData("SELECT a FROM t GROUP BY ROLLUP(a), CUBE(b), GROUPING SETS(c)", "SELECT a FROM t GROUP BY ROLLUP (a), CUBE (b), GROUPING SETS (c)")]
    [InlineData("SELECT a FROM t PIVOT(SUM(b) FOR c IN([d])) p", "SELECT a FROM t PIVOT (SUM(b) FOR c IN ([d])) p")]
    [InlineData("SELECT a FROM t TABLESAMPLE(10 PERCENT) REPEATABLE(1)", "SELECT a FROM t TABLESAMPLE (10 PERCENT) REPEATABLE (1)")]
    [InlineData("SELECT a FROM t WHERE MATCH(b) AGAINST('c')", "SELECT a FROM t WHERE MATCH (b) AGAINST ('c')")]
    [InlineData("SELECT ANY(a), CUBE(b), MATCH(c), MOD(d, 2) FROM t", "SELECT ANY(a), CUBE(b), MATCH(c), MOD(d, 2) FROM t")]
    [InlineData("SELECT a FROM t WHERE a LIKE'b' ESCAPE'!'", "SELECT a FROM t WHERE a LIKE 'b' ESCAPE '!'")]
    [InlineData("SELECT a FROM t OPTION(RECOMPILE)", "SELECT a FROM t OPTION (RECOMPILE)")]
    [InlineData("SELECT a FROM t WITH(INDEX(b), FORCESEEK(b(c))) OPTION(USE HINT('d'))", "SELECT a FROM t WITH (INDEX (b), FORCESEEK (b(c))) OPTION (USE HINT ('d'))")]
    [InlineData("SELECT a FROM t(NOLOCK), OPENJSON(b)WITH(c nvarchar(10))", "SELECT a FROM t(NOLOCK), OPENJSON(b) WITH (c nvarchar(10))")]
    [InlineData("SELECT a FROM t START WITH(b = 1) CONNECT BY(b = c)", "SELECT a FROM t START WITH (b = 1) CONNECT BY (b = c)")]
    public void KeywordIsSeparatedFromParenthesis(string source, string expected)
    {
        Assert.Equal(expected, Format(source));
    }

    [Theory]
    [InlineData("SELECT/* a */b", "SELECT /* a */b")]
    [InlineData("SELECT a/* b */, c /* d */ , e", "SELECT a/* b */, c /* d */, e")]
    [InlineData("SELECT a,/* b */ c, /* d */e", "SELECT a, /* b */ c, /* d */e")]
    [InlineData("SELECT f( /* a */ b /* c */ )", "SELECT f(/* a */ b /* c */)")]
    [InlineData("SELECT a /* b */ =1", "SELECT a /* b */ = 1")]
    [InlineData("SELECT a/* b */=1", "SELECT a/* b */=1")]
    [InlineData("SELECT a-- b", "SELECT a -- b")]
    [InlineData("SELECT a/* b */   -- c  ", "SELECT a/* b */ -- c  ")]
    [InlineData("SELECT a-- @formatter:off b", "SELECT a -- @formatter:off b")]
    [InlineData("SELECT a/* @formatter:off */, b\n/* @formatter:on */\nFROM t", "SELECT a /* @formatter:off */, b\n/* @formatter:on */\nFROM t")]
    [InlineData("SELECT a/* @formatter:off */, b /* @formatter:on */\nFROM t", "SELECT a/* @formatter:off */, b /* @formatter:on */\nFROM t")]
    public void CommentsAreSeparated(string source, string expected)
    {
        Assert.Equal(expected, Format(source));
    }

    [Theory]
    [InlineData("SELECT a FROM t WHERE b =/*@ c */1", "SELECT a FROM t WHERE b = /*@ c */1")]
    [InlineData("SELECT a FROM t WHERE b = /*@ c */ 1", "SELECT a FROM t WHERE b = /*@ c */ 1")]
    [InlineData("SELECT a FROM t WHERE b IN/*@ c */(1,2)", "SELECT a FROM t WHERE b IN /*@ c */(1, 2)")]
    [InlineData("SELECT /*@ a */1  ,/*@ b */'c  d'", "SELECT /*@ a */1, /*@ b */'c  d'")]
    [InlineData("SELECT /*@ a */1  ::int, /*@ b */-1  + 2", "SELECT /*@ a */1 ::int, /*@ b */-1 + 2")]
    [InlineData("SELECT /*@ a */1and=2", "SELECT /*@ a */1and=2")]
    [InlineData("SELECT /*@ a */1  ;SELECT /*@ b */1;", "SELECT /*@ a */1 ;\nSELECT /*@ b */1;")]
    [InlineData("SELECT /*@ a */ 1  ;SELECT /*# b */ c\n;SELECT /* d */ 1 ;", "SELECT /*@ a */ 1 ;\nSELECT /*# b */ c ;\nSELECT /* d */ 1;")]
    [InlineData("UPDATE t SET a /*@ b */ =1  ;SELECT /*@ c */ d=e ;", "UPDATE t SET a /*@ b */ = 1;\nSELECT /*@ c */ d = e;")]
    public void SampleValuesAreKept(string source, string expected)
    {
        Assert.Equal(expected, Format(source));
    }

    [Theory]
    [InlineData("SELECT a -- b\n, c", "SELECT\n    a -- b\n    , c")]
    [InlineData("SELECT 'a'\n'b'", "SELECT\n    'a'\n        'b'")]
    [InlineData("SELECT 'a' 'b'\n, c", "SELECT 'a' 'b', c")]
    [InlineData("SELECT a FROM #t\nWHERE a = 1", "SELECT a\nFROM #t\nWHERE a = 1")]
    [InlineData("SELECT a#\n, b", "SELECT\n    a#\n    , b")]
    [InlineData("SELECT @a#\n+ b", "SELECT\n    @a#\n        + b")]
    [InlineData("SELECT a# /* b */\n+ c", "SELECT\n    a# /* b */\n        + c")]
    [InlineData("SELECT a# + b\n+ c", "SELECT a# + b + c")]
    [InlineData("SELECT \"a#\"\n+ b", "SELECT \"a#\" + b")]
    [InlineData("SELECT '#'\n+ b", "SELECT '#' + b")]
    public void LineBreakIsKeptBehindCommentAndNumberSign(string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default with { BreakStatements = LayoutMode.Never }));
    }

    [Theory]
    [InlineData("SELECT a/*% if (b) { */, c/*% } */ , d /* e */ , f", "SELECT a/*% if (b) { */, c/*% } */ , d /* e */, f")]
    [InlineData("SELECT a,/*% if (b) { */c /*% } */", "SELECT a, /*% if (b) { */c /*% } */")]
    [InlineData("SELECT f( /*% if (a) { */ b /*% } */ )", "SELECT f(/*% if (a) { */ b /*% } */)")]
    [InlineData("SELECT a FROM t WHERE/*% if (b) { */(c)=1/*% } */AND d=/*% if (e) { */1/*% } */", "SELECT a FROM t WHERE /*% if (b) { */(c) = 1/*% } */AND d = /*% if (e) { */1/*% } */")]
    [InlineData("SELECT /*@ a */1/*% } */ ; SELECT /*@ b */1 /*% } */  ;", "SELECT /*@ a */1/*% } */;\nSELECT /*@ b */1 /*% } */;")]
    [InlineData("SELECT a /*% if (b) { */-- c", "SELECT a /*% if (b) { */ -- c")]
    public void DirectivesAreSeparated(string source, string expected)
    {
        Assert.Equal(expected, Format(source));
    }

    [Fact]
    public void OperatorTouchingDirectiveIsNotSeparated()
    {
        const string source = "a /*% b */= 1";
        var tokens = SyntaxSource.Read(source).Tokens.Span;

        Assert.False(new TokenSpacing(source, tokens, new SqlTokenRoles[tokens.Length]).HasSpace(2));
    }

    private static string Format(string source) => FormattingSource.Format(source, FormatterOptions.Default with { MaxLineLength = null });
}
