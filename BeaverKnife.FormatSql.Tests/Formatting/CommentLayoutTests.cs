namespace BeaverKnife.FormatSql.Core.Formatting;

using BeaverKnife.FormatSql.Core.Options;

public sealed class CommentLayoutTests
{
    [Theory]
    [InlineData("SELECT a,\n/* b\n   c */\nd", "SELECT\n    a,\n    /* b\n       c */\n    d")]
    [InlineData("SELECT a,\n        /* b\n             c\n           d\n         */\ne", "SELECT\n    a,\n    /* b\n         c\n       d\n     */\n    e")]
    [InlineData("SELECT a,\n/* b\n\n  \n   c */\nd", "SELECT\n    a,\n    /* b\n\n  \n       c */\n    d")]
    [InlineData("SELECT a,\n        /* b\n  c */\nd", "SELECT\n    a,\n    /* b\n  c */\n    d")]
    [InlineData("SELECT a,\n        /* b\n             c\n   d */\ne", "SELECT\n    a,\n    /* b\n             c\n   d */\n    e")]
    [InlineData("SELECT a,\n        /* b\n    c */\nd", "SELECT\n    a,\n    /* b\nc */\n    d")]
    [InlineData("SELECT a,\n    /* b\n  c */\n    d", "SELECT\n    a,\n    /* b\n  c */\n    d")]
    [InlineData("SELECT a,\n\t\t\t\t/* b\n\t\t\t\tc */\nd", "SELECT\n    a,\n    /* b\n    c */\n    d")]
    public void CommentLinesMoveWithComment(string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default));
    }

    [Theory]
    [InlineData("SELECT a,\n    /*%\n       var b = @\"c\n  d\"; */\ne", "SELECT\n    a,\n/*%\n       var b = @\"c\n  d\"; */\n    e")]
    [InlineData("SELECT a,\n    /*%\n       var b = \"\"\"\n    c\n    \"\"\"; */\nd", "SELECT\n    a,\n/*%\n       var b = \"\"\"\n    c\n    \"\"\"; */\n    d")]
    [InlineData("SELECT a,\n    /*%\n       var b = \"\"\"\"\n    c\n    \"\"\"\"; */\nd", "SELECT\n    a,\n/*%\n       var b = \"\"\"\"\n    c\n    \"\"\"\"; */\n    d")]
    [InlineData("SELECT a,\n/*# @\"b\n  c\" */d", "SELECT\n    a,\n    /*# @\"b\n  c\" */d")]
    [InlineData("SELECT a,\n/* @ F(@\"b\n  c\") */1", "SELECT\n    a,\n    /* @ F(@\"b\n  c\") */1")]
    [InlineData("SELECT a,\n    /*%\n       var b = \"c\";\n       var d = @\"e\"; */\nf", "SELECT\n    a,\n/*%\n   var b = \"c\";\n   var d = @\"e\"; */\n    f")]
    [InlineData("SELECT a,\n/* \"b\n   c */\nd", "SELECT\n    a,\n    /* \"b\n       c */\n    d")]
    public void LinesOfMultilineTextAreKept(string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default));
    }

    [Theory]
    [InlineData("SELECT a, b /* c\n               d */\nFROM t", "SELECT\n    a,\n    b /* c\n         d */\nFROM t")]
    [InlineData("select   a   /* b\n                c */ FROM t", "SELECT a /* b\n            c */ FROM t")]
    [InlineData("SELECT   a/* b\n            c */ FROM t", "SELECT a/* b\n          c */ FROM t")]
    [InlineData("SELECT a; /* b\n             c */SELECT d", "SELECT a;\n/* b\n   c */SELECT d")]
    [InlineData("SELECT a;   /* b\n               c */", "SELECT a; /* b\n             c */")]
    [InlineData("SELECT a,\n/* b\n   c */   /* d\n             e */\nf", "SELECT\n    a,\n    /* b\n       c */ /* d\n               e */\n    f")]
    [InlineData("SELECT 'a\n  b'   /* c\n         d */", "SELECT 'a\n  b' /* c\n       d */")]
    public void InlineCommentLinesMoveWithComment(string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default with { BreakStatements = LayoutMode.Preserve }));
    }

    [Theory]
    [InlineData("  /* a\n     b */\n  DROP TABLE t")]
    [InlineData("DROP TABLE t;   /* a\n   b */")]
    [InlineData("DROP   /* a\n   b */ TABLE t")]
    public void CommentsOfKeptStatementsAreKept(string source)
    {
        Assert.Equal(source, FormattingSource.Format(source, FormatterOptions.Default));
    }

    [Theory]
    [InlineData("SELECT  a; DROP /* b\n      c */ TABLE t", "SELECT a; DROP /* b\n      c */ TABLE t")]
    [InlineData("SELECT a\n;/*%\n   if (b) { */ DROP  TABLE t /*% } */", "SELECT a;\n/*%\n   if (b) { */ DROP  TABLE t /*% } */")]
    [InlineData("SELECT a\n; /* b\n     c */ /* d\n     e */ DROP  TABLE t", "SELECT a;\n/* b\n   c */ /* d\n   e */ DROP  TABLE t")]
    [InlineData("SELECT  a;; /* b\n     c */", "SELECT a;; /* b\n    c */")]
    [InlineData("DROP TABLE t;\nSELECT   /* a\n            b */ c", "DROP TABLE t;\nSELECT /* a\n          b */ c")]
    public void CommentsOutsideKeptStatementsMove(string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default));
    }

    [Fact]
    public void CommentLinesAreKeptWithoutIndentComments()
    {
        const string source = "SELECT a,\n/* b\n   c */\nd";

        Assert.Equal("SELECT\n    a,\n    /* b\n   c */\n    d", FormattingSource.Format(source, FormatterOptions.Default with { IndentComments = false }));
    }

    [Theory]
    [InlineData(IndentStyle.Space, "SELECT a,\n\t/* b\n\t\tc\n\t   d */\ne", "SELECT\n    a,\n    /* b\n        c\n       d */\n    e")]
    [InlineData(IndentStyle.Space, "SELECT a,\n/* b\n\tc */\nd", "SELECT\n    a,\n    /* b\n        c */\n    d")]
    [InlineData(IndentStyle.Space, "SELECT a,\n    /* b\n\t\tc */\nd", "SELECT\n    a,\n    /* b\n\t\tc */\n    d")]
    [InlineData(IndentStyle.Tab, "SELECT a,\n/* b\n\tc\n   d */\ne", "SELECT\n\ta,\n\t/* b\n\t\tc\n\t   d */\n\te")]
    [InlineData(IndentStyle.Tab, "SELECT a,\n    /* b\n       c */\nd", "SELECT\n\ta,\n\t/* b\n\t   c */\n\td")]
    [InlineData(IndentStyle.Tab, "SELECT a,\n\t\t\t/* b\n\t\t\t   c\n\t\td */\ne", "SELECT\n\ta,\n\t/* b\n\t   c\nd */\n\te")]
    [InlineData(IndentStyle.Tab, "SELECT a,\n  /* b\n  \tc\n  d */\ne", "SELECT\n\ta,\n\t/* b\n\t  c\n\td */\n\te")]
    [InlineData(IndentStyle.Tab, "SELECT a,\n  /* b\n\tc\n  d */\ne", "SELECT\n\ta,\n\t/* b\n\t  c\n\td */\n\te")]
    public void CommentLinesUseIndentStyle(IndentStyle style, string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default with { IndentStyle = style }));
    }

    [Theory]
    [InlineData(4, "SELECT a,\n\t/* b\n        c */\nd", "SELECT\n    a,\n    /* b\n        c */\n    d")]
    [InlineData(8, "SELECT a,\n\t/* b\n        c */\nd", "SELECT\n    a,\n    /* b\n    c */\n    d")]
    [InlineData(4, "SELECT a\n\t-- b\n      FROM t", "SELECT a\n-- b\nFROM t")]
    [InlineData(8, "SELECT a\n\t-- b\n      FROM t", "SELECT a\n    -- b\nFROM t")]
    public void ColumnsUseTabWidth(int tabWidth, string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default with { TabWidth = tabWidth }));
    }
}
