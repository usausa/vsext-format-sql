namespace BeaverKnife.FormatSql.Core.Formatting;

using BeaverKnife.FormatSql.Core.Options;
using BeaverKnife.FormatSql.Core.Syntax;

public sealed class ScriptLayoutTests
{
    [Theory]
    [InlineData("SELECT a; SELECT b", "SELECT a;\nSELECT b")]
    [InlineData("SELECT a;SELECT b;SELECT c", "SELECT a;\nSELECT b;\nSELECT c")]
    [InlineData("SELECT a\nGO\n  SELECT  b\nGO 5\n", "SELECT a\nGO\nSELECT b\nGO 5\n")]
    [InlineData("SELECT a\n  /\n  SELECT  b", "SELECT a\n  /\nSELECT b")]
    [InlineData("  SELECT a", "SELECT a")]
    [InlineData("\n\n  SELECT a", "SELECT a")]
    [InlineData("DROP TABLE t; SELECT  a", "DROP TABLE t;\nSELECT a")]
    [InlineData("DROP TABLE t;\n  SELECT  a", "DROP TABLE t;\nSELECT a")]
    public void StatementsStartAtFirstColumn(string source, string expected)
    {
        Assert.Equal(expected, Format(source));
    }

    [Fact]
    public void WordsAreReadOnlyWhenNeeded()
    {
        Assert.False(HasWordRoles(FormatterOptions.Default with { KeywordCase = LetterCase.Lower }));
        Assert.True(HasWordRoles(FormatterOptions.Default with { FunctionCase = LetterCase.Upper }));
        Assert.True(HasWordRoles(FormatterOptions.Default with { DataTypeCase = LetterCase.Upper }));
        Assert.True(HasWordRoles(FormatterOptions.Default with { IdentifierCase = LetterCase.Upper }));
        Assert.True(HasWordRoles(FormatterOptions.Default with { ExtraKeywords = ["a"] }));
        Assert.True(HasWordRoles(FormatterOptions.Default with { FunctionArgumentsClosePosition = EndPosition.SameLine }));
        Assert.True(HasWordRoles(FormatterOptions.Default with { FunctionArgumentsClosePosition = EndPosition.IfWritten }));
        Assert.True(HasWordRoles(FormatterOptions.Default with { IgnoredKeywords = ["a"] }));

        static bool HasWordRoles(FormatterOptions options) =>
            ScriptLayout.Create(SyntaxSource.Read("SELECT f(a)"), options, TestContext.Current.CancellationToken).Roles.ToArray().Any(static x => x.HasFlag(SqlTokenRoles.Function));
    }

    [Theory]
    [InlineData("SELECT a  ;", "SELECT a;")]
    [InlineData("SELECT a\n;\nSELECT b", "SELECT a;\nSELECT b")]
    [InlineData("SELECT a\n;SELECT b", "SELECT a;\nSELECT b")]
    [InlineData("SELECT a /* b */\n;", "SELECT a /* b */;")]
    [InlineData("SELECT a,\nb,\n;", "SELECT\n    a,\n    b,;")]
    [InlineData("SELECT a,\nb, /* c */\n;", "SELECT\n    a,\n    b, /* c */;")]
    [InlineData("SELECT a\n;DROP  TABLE t", "SELECT a;\nDROP  TABLE t")]
    [InlineData("SELECT a\n; /* b */ DROP  TABLE t", "SELECT a;\n/* b */ DROP  TABLE t")]
    [InlineData("SELECT a\n;DROP  TABLE t; DROP  TABLE u", "SELECT a;\nDROP  TABLE t; DROP  TABLE u")]
    [InlineData("SELECT a\n;\n  DROP  TABLE t", "SELECT a;\n  DROP  TABLE t")]
    [InlineData("SELECT a\n;GO", "SELECT a;GO")]
    public void SemicolonFollowsLastToken(string source, string expected)
    {
        Assert.Equal(expected, Format(source));
    }

    [Theory]
    [InlineData("SELECT a -- b\n;\nSELECT c", "SELECT a -- b\n;\nSELECT c")]
    [InlineData("SELECT a -- b\n;SELECT c", "SELECT a -- b\n;\nSELECT c")]
    [InlineData("SELECT a\n  -- b\n  ;", "SELECT a\n    -- b\n;")]
    [InlineData("SELECT a\n/* b */\n;", "SELECT a\n/* b */\n;")]
    [InlineData("SELECT a\n/* b */ ;", "SELECT a\n/* b */;")]
    public void SemicolonStaysBehindCommentLine(string source, string expected)
    {
        Assert.Equal(expected, Format(source));
    }

    [Theory]
    [InlineData(";SELECT  a", ";SELECT a")]
    [InlineData("\n\n  ;SELECT  a", ";SELECT a")]
    [InlineData(";SELECT  a,\nb FROM t", ";SELECT\n    a,\n    b\nFROM t")]
    [InlineData(";  /* a */SELECT  b,\nc FROM t", ";  /* a */SELECT\n    b,\n    c\nFROM t")]
    [InlineData("  ;\n  SELECT  a", "  ;\nSELECT a")]
    [InlineData(";SELECT  a; SELECT  b", ";SELECT a;\nSELECT b")]
    [InlineData("DROP TABLE t\n  ; SELECT  a", "DROP TABLE t\n; SELECT a")]
    [InlineData("SELECT a;\n;SELECT  b", "SELECT a;\n;SELECT b")]
    [InlineData("SELECT a;\n;\n;\nSELECT  b;\n  ;", "SELECT a;\n;\n;\nSELECT b;\n  ;")]
    [InlineData("SELECT a;; SELECT  b", "SELECT a;;\nSELECT b")]
    [InlineData("SELECT a\n;;DROP  TABLE t", "SELECT a;;\nDROP  TABLE t")]
    [InlineData("SELECT a\n;\n  ;DROP  TABLE t", "SELECT a;\n  ;DROP  TABLE t")]
    public void SeparateSemicolonsAreKept(string source, string expected)
    {
        Assert.Equal(expected, Format(source));
    }

    [Theory]
    [InlineData("  -- a\n    -- b\n  SELECT  c", "-- a\n-- b\nSELECT c")]
    [InlineData("  /* a */ SELECT  b", "/* a */ SELECT b")]
    [InlineData("/* a */   /* b */SELECT  c", "/* a */ /* b */SELECT c")]
    [InlineData("/* a */SELECT  b\nFROM  t", "/* a */SELECT b\nFROM t")]
    [InlineData("SELECT a;\n  /* b */  SELECT  c", "SELECT a;\n/* b */ SELECT c")]
    [InlineData("SELECT a; /* b */SELECT  c", "SELECT a;\n/* b */SELECT c")]
    [InlineData("SELECT a; /* @formatter:off */ b /* @formatter:on */SELECT  c", "SELECT a;\n/* @formatter:off */ b /* @formatter:on */SELECT c")]
    [InlineData("SELECT a;/* b */ SELECT  c", "SELECT a;/* b */\nSELECT c")]
    [InlineData("SELECT a;  /* b */ SELECT  c", "SELECT a; /* b */\nSELECT c")]
    [InlineData("DROP TABLE t;  /* a */  SELECT  b", "DROP TABLE t;  /* a */\nSELECT b")]
    public void CommentsBeforeFormattedStatementAreMoved(string source, string expected)
    {
        Assert.Equal(expected, Format(source));
    }

    [Theory]
    [InlineData("  -- a\n    /* b */  DROP  TABLE t", "  -- a\n    /* b */  DROP  TABLE t")]
    [InlineData("SELECT a;\n  -- b\n  DROP  TABLE t", "SELECT a;\n  -- b\n  DROP  TABLE t")]
    [InlineData("SELECT a;   -- b\n  DROP  TABLE t", "SELECT a; -- b\n  DROP  TABLE t")]
    [InlineData("SELECT a;  DROP  TABLE t", "SELECT a;  DROP  TABLE t")]
    public void CommentsBeforeKeptStatementAreKept(string source, string expected)
    {
        Assert.Equal(expected, Format(source));
    }

    [Theory]
    [InlineData("SELECT a;  -- b\n  -- c", "SELECT a; -- b\n-- c")]
    [InlineData("DROP TABLE t;  -- b\n  -- c", "DROP TABLE t;  -- b\n  -- c")]
    [InlineData("SELECT a\nGO\n  -- b", "SELECT a\nGO\n  -- b")]
    [InlineData("SELECT  a;;  -- b", "SELECT a;;  -- b")]
    [InlineData("SELECT  a;\n;\n  -- b", "SELECT a;\n;\n  -- b")]
    [InlineData("  -- a", "  -- a")]
    public void CommentsBehindLastStatementFollowIt(string source, string expected)
    {
        Assert.Equal(expected, Format(source));
    }

    [Theory]
    [InlineData(1, "SELECT a;\n\n\n\nSELECT b\n\n\nFROM t", "SELECT a;\n\nSELECT b\n\nFROM t")]
    [InlineData(0, "SELECT a;\n\n\n\nSELECT b\n\n\nFROM t", "SELECT a;\nSELECT b\nFROM t")]
    [InlineData(2, "SELECT a;\n\n\n\nSELECT b\n\n\nFROM t", "SELECT a;\n\n\nSELECT b\n\n\nFROM t")]
    [InlineData(null, "SELECT a;\n\n\n\nSELECT b\n\n\nFROM t", "SELECT a;\n\n\n\nSELECT b\n\n\nFROM t")]
    [InlineData(Int32.MaxValue, "SELECT a;\n\n\n\nSELECT b\n\n\nFROM t", "SELECT a;\n\n\n\nSELECT b\n\n\nFROM t")]
    [InlineData(1, "SELECT a\n \n\t\n  \nFROM t", "SELECT a\n\nFROM t")]
    [InlineData(1, "\n\n\n-- a\n\n\n\nSELECT b", "-- a\n\nSELECT b")]
    [InlineData(1, "SELECT a\n\n\n\n;\n\n\n\n-- b\n\n\n\n", "SELECT a;\n\n-- b\n\n\n\n")]
    [InlineData(1, "SELECT a\n\n\n\nGO\n\n\n\nSELECT b", "SELECT a\n\nGO\n\nSELECT b")]
    [InlineData(1, "SELECT a;\n\n\n\n;", "SELECT a;\n\n;")]
    [InlineData(1, "\n\n  DROP TABLE t;\n\n\n\n  DROP\n\n\n\nTABLE u", "  DROP TABLE t;\n\n  DROP\n\n\n\nTABLE u")]
    [InlineData(0, "\n\nGO\n\n\n;\n\n\nDROP TABLE t", "GO\n;\nDROP TABLE t")]
    [InlineData(1, "SELECT a,\n\n\n\nb\nFROM\n\n\n\nt", "SELECT\n    a,\n\n    b\nFROM t")]
    public void BlankLinesAreLimited(int? maxBlankLines, string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default with { MaxBlankLines = maxBlankLines }));
    }

    [Theory]
    [InlineData("COPY t FROM stdin;\n1  2\n\\.\n  SELECT  a", "COPY t FROM stdin;\n1  2\n\\.\nSELECT a")]
    [InlineData("COPY t FROM stdin; SELECT  a", "COPY t FROM stdin; SELECT  a")]
    [InlineData("COPY t FROM stdin; /* a */ SELECT  b", "COPY t FROM stdin; /* a */ SELECT  b")]
    [InlineData("COPY t FROM stdin;; SELECT  a", "COPY t FROM stdin;;\nSELECT a")]
    [InlineData("COPY t FROM 'a.txt'; SELECT  a", "COPY t FROM 'a.txt';\nSELECT a")]
    [InlineData("COPY t FROM stdin; DROP TABLE t\n1\n\\.\nSELECT  a; SELECT  b", "COPY t FROM stdin; DROP TABLE t\n1\n\\.\nSELECT a;\nSELECT b")]
    [InlineData("COPY t FROM stdin\n/* @formatter:off */ a; /* @formatter:on */ ;SELECT  b", "COPY t FROM stdin\n/* @formatter:off */ a; /* @formatter:on */ ;\nSELECT b")]
    public void StatementBehindCopyDoesNotBecomeData(string source, string expected)
    {
        Assert.Equal(expected, Format(source));
    }

    [Theory]
    [InlineData("SELECT a, go\nFROM  t")]
    [InlineData("SELECT a,\ngo -- b\nFROM  t")]
    [InlineData("SELECT a, go\n+ 1\nFROM  t")]
    [InlineData("SELECT a, go 5\nFROM  t")]
    [InlineData("SELECT a\n:r-- b\nFROM  t")]
    [InlineData("SELECT a\nFROM  t\nWHERE b\n/ AND c = 1")]
    [InlineData("SELECT a\nFROM  (SELECT b, go FROM u) t")]
    [InlineData("SELECT f(a, -- b\nc, go)\nFROM  t")]
    [InlineData("UPDATE t SET a = 1,\nb = 2 WHERE c = 3 SELECT  1")]
    [InlineData("UPDATE t\nSET a = 1 /* b */ SELECT  1")]
    [InlineData("UPDATE t\nSET a = 1/* b */SELECT  1")]
    [InlineData("UPDATE t/* a */SET/* b */c = 1, d  = 2\nWHERE e = 3")]
    public void StatementThatWouldBeReadDifferentlyIsKept(string source)
    {
        Assert.Equal(source, Format(source));
    }

    [Theory]
    [InlineData("SELECT a, go, b\nFROM t", "SELECT\n    a,\n    go,\n    b\nFROM t")]
    [InlineData("SELECT a, go FROM t", "SELECT a, go FROM t")]
    [InlineData("SELECT f(a -- b\n/\nc)\nFROM  t", "SELECT f(\n    a -- b\n        /\n        c\n)\nFROM t")]
    [InlineData("SELECT f(a -- b\n, c /\nd)\nFROM  t", "SELECT f(\n    a -- b\n    , c /\n        d\n)\nFROM t")]
    [InlineData("UPDATE t/* a */SET/* b */c = 1\nWHERE e = 3", "UPDATE t\n/* a */SET/* b */c = 1\nWHERE e = 3")]
    [InlineData("SELECT a, :r c\nFROM t", "SELECT\n    a,\n    :r c\nFROM t")]
    [InlineData("SELECT a\n/ b", "SELECT\n    a\n        / b")]
    [InlineData("UPDATE t SET a = 1 SELECT  1", "UPDATE t SET a = 1 SELECT 1")]
    public void SimilarStatementIsFormatted(string source, string expected)
    {
        Assert.Equal(expected, Format(source));
    }

    [Fact]
    public void KeptStatementsAreCollected()
    {
        var nesting = SyntaxSource.Read("DROP TABLE t; SELECT a; GRANT b TO c -- d\nGO\n-- e");

        var layout = ScriptLayout.Create(nesting, FormatterOptions.Default, TestContext.Current.CancellationToken);

        Assert.Equal(["DROP TABLE t", "GRANT b TO c -- d", "GO"], layout.KeptStatements.Select(x => SyntaxSource.GetText(nesting, x.BodyStart, x.End)));
    }

    [Fact]
    public void CanceledRequestThrows()
    {
        using var cts = new CancellationTokenSource();
        cts.Cancel();

        Assert.Throws<OperationCanceledException>(() => ScriptLayout.Create(SyntaxSource.Read("SELECT 1"), FormatterOptions.Default, cts.Token));
    }

    private static string Format(string source) => FormattingSource.Format(source, FormatterOptions.Default);
}
