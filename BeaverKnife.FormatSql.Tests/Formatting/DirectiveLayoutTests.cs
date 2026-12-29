namespace BeaverKnife.FormatSql.Core.Formatting;

using BeaverKnife.FormatSql.Core.Options;

public sealed class DirectiveLayoutTests
{
    [Theory]
    [InlineData("SELECT a\nFROM t\nWHERE b = 1 /*% if (x) { */AND c = 2/*% } */", "SELECT a\nFROM t\nWHERE\n    b = 1\n/*% if (x) { */\n    AND c = 2\n/*% } */")]
    [InlineData("SELECT a\nFROM t /*% if (x) { */WHERE b = 1/*% } else { */WHERE b = 2/*% } */ ORDER BY c", "SELECT a\nFROM t\n/*% if (x) { */\nWHERE b = 1\n/*% } else { */\nWHERE b = 2\n/*% } */\nORDER BY c")]
    [InlineData("SELECT a/*% if (x) { */, b/*% } */\nFROM t", "SELECT\n    a\n/*% if (x) { */\n    , b\n/*% } */\nFROM t")]
    [InlineData("SELECT a, /*% if (x) { */b, /*% } */c\nFROM t", "SELECT\n    a,\n/*% if (x) { */\n    b,\n/*% } */\n    c\nFROM t")]
    [InlineData("SELECT a\nFROM t\nWHERE b IN (1/*% if (x) { */, 2/*% } */)", "SELECT a\nFROM t\nWHERE b IN (\n    1\n/*% if (x) { */\n    , 2\n/*% } */\n)")]
    [InlineData("SELECT f(a, /*% if (x) { */b, /*% } */c)\nFROM t", "SELECT f(\n    a,\n/*% if (x) { */\n    b,\n/*% } */\n    c\n)\nFROM t")]
    [InlineData("SELECT CASE /*% if (x) { */WHEN a = 1 THEN 1 /*% } */ELSE 2 END\nFROM t", "SELECT\n    CASE\n/*% if (x) { */\n        WHEN a = 1 THEN 1\n/*% } */\n        ELSE 2\n    END\nFROM t")]
    [InlineData("SELECT a\nFROM t /*% if (x) { */JOIN u ON b = c/*% } */\nWHERE d = 1", "SELECT a\nFROM t\n/*% if (x) { */\nJOIN u ON b = c\n/*% } */\nWHERE d = 1")]
    [InlineData("SELECT a\nFROM t JOIN u ON b = c /*% if (x) { */AND d = 1/*% } */", "SELECT a\nFROM t\nJOIN u\n    ON b = c\n/*% if (x) { */\n    AND d = 1\n/*% } */")]
    [InlineData("SELECT a FROM t\nWHERE b IN (SELECT c FROM u /*% if (x) { */WHERE d = 1/*% } */)", "SELECT a\nFROM t\nWHERE b IN (\n    SELECT c\n    FROM u\n/*% if (x) { */\n    WHERE d = 1\n/*% } */\n)")]
    [InlineData("SELECT a\nFROM t\nWHERE /*% if (x) { */b = 1/*% } */", "SELECT a\nFROM t\nWHERE\n/*% if (x) { */\n    b = 1\n/*% } */")]
    [InlineData("SELECT a\nFROM t /*% if (x) { */WHERE b = 1 /*% if (x) { */AND c = 2/*% } *//*% } */", "SELECT a\nFROM t\n/*% if (x) { */\nWHERE\n    b = 1\n/*% if (x) { */\n    AND c = 2\n/*% } */\n/*% } */")]
    [InlineData("SELECT a\nFROM t\nWHERE b = /*% if (x) { */1/*% } else { */2/*% } */ AND c = 3", "SELECT a\nFROM t\nWHERE\n    b =\n/*% if (x) { */\n    1\n/*% } else { */\n    2\n/*% } */\n    AND c = 3")]
    [InlineData("SELECT a\nFROM t\nLIMIT 10 /*% if (x) { */OFFSET 20/*% } */", "SELECT a\nFROM t\nLIMIT 10\n/*% if (x) { */\nOFFSET 20\n/*% } */")]
    [InlineData("SELECT a\nFROM t\nORDER BY /*% if (x) { */b/*% } else { */c/*% } */", "SELECT a\nFROM t\nORDER BY\n/*% if (x) { */\n    b\n/*% } else { */\n    c\n/*% } */")]
    [InlineData("UPDATE t\nSET /*% if (x) { */a = 1, /*% } */b = 2", "UPDATE t\nSET\n/*% if (x) { */\n    a = 1,\n/*% } */\n    b = 2")]
    [InlineData("DELETE FROM t\n/*% if (x) { */WHERE a = 1/*% } */", "DELETE FROM t\n/*% if (x) { */\nWHERE a = 1\n/*% } */")]
    [InlineData("SELECT SUM(a) OVER (/*% if (x) { */PARTITION BY b /*% } */ORDER BY c)\nFROM t", "SELECT SUM(a) OVER (\n/*% if (x) { */\n    PARTITION BY b\n/*% } */\n    ORDER BY c\n)\nFROM t")]
    [InlineData("SELECT a\nFROM (/*% if (x) { */t/*% } else { */u/*% } */) v", "SELECT a\nFROM (\n/*% if (x) { */\n    t\n/*% } else { */\n    u\n/*% } */\n) v")]
    [InlineData("SELECT /*% if (x) { */DISTINCT/*% } */ a\nFROM t", "SELECT\n/*% if (x) { */\n    DISTINCT\n/*% } */\n    a\nFROM t")]
    public void DirectivesAreBroken(string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default));
    }

    [Theory]
    [InlineData("select  a FROM t /*% if (x) { */WHERE b = 1/*% } */", "SELECT a FROM t /*% if (x) { */WHERE b = 1/*% } */")]
    [InlineData("select  a /*% if (x) { */, b/*% } */ FROM t", "SELECT a /*% if (x) { */, b/*% } */ FROM t")]
    [InlineData("/*% if (x) { */select  a FROM t/*% } */", "/*% if (x) { */SELECT a FROM t/*% } */")]
    [InlineData("/*% if (x) { */\nselect  a FROM t\n/*% } */", "/*% if (x) { */\nSELECT a FROM t\n/*% } */")]
    [InlineData("/*% if (x) { */ /*% if (x) { */\n/*% if (x) { */\nselect  a FROM t /*% if (x) { */WHERE b = 1/*% } */\n/*% } */\n/*% } */ /*% } */;", "/*% if (x) { */\n/*% if (x) { */\n/*% if (x) { */\nSELECT a FROM t /*% if (x) { */WHERE b = 1/*% } */\n/*% } */\n/*% } */\n/*% } */\n;")]
    [InlineData("select  a FROM t\n/*% } */ -- b\n;", "SELECT a FROM t\n/*% } */ -- b\n;")]
    [InlineData("select  a /*% if (x) { */\nFROM t/*% } */", "SELECT a\n/*% if (x) { */\nFROM t\n/*% } */")]
    [InlineData("select  a FROM t\n/*% if (x) { */\nWHERE b = 1/*% } */", "SELECT a\nFROM t\n/*% if (x) { */\nWHERE b = 1\n/*% } */")]
    public void SingleLineStatementKeepsDirectives(string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default));
    }

    [Theory]
    [InlineData("SELECT a\nFROM t /*% if (x) { */ -- b\nWHERE c = 1 /*% } */ /* d */\nORDER BY e", "SELECT a\nFROM t\n/*% if (x) { */ -- b\nWHERE c = 1\n/*% } */ /* d */\nORDER BY e")]
    [InlineData("SELECT a,\n/* b */ /*% if (x) { */ c, /*% } */ d\nFROM t", "SELECT\n    a,\n    /* b */\n/*% if (x) { */\n    c,\n/*% } */\n    d\nFROM t")]
    [InlineData("SELECT a, /* b */ /*% if (x) { */ c, /*% } */ /* d */ e\nFROM t", "SELECT\n    a, /* b */\n/*% if (x) { */\n    c,\n/*% } */\n    /* d */ e\nFROM t")]
    [InlineData("SELECT a /* b */ /*% if (x) { */, c/*% } */\nFROM t", "SELECT\n    a /* b */\n/*% if (x) { */\n    , c\n/*% } */\nFROM t")]
    [InlineData("SELECT a\nFROM t\n/*% if (x) { */\n-- b\nWHERE c = 1\n-- d\n/*% } */\n-- e\nORDER BY f", "SELECT a\nFROM t\n/*% if (x) { */\n-- b\nWHERE c = 1\n-- d\n/*% } */\n-- e\nORDER BY f")]
    [InlineData("SELECT a\nFROM t\n  /*% if (x) { */\n  /* b */\n  /* c */ WHERE d = 1\n  /* e */ /*% } */\nORDER BY f", "SELECT a\nFROM t\n/*% if (x) { */\n/* b */\n/* c */ WHERE d = 1\n    /* e */\n/*% } */\nORDER BY f")]
    [InlineData("SELECT a\nFROM t\n/*% if (x) { */ /* b */ /*% if (x) { */ -- c\nWHERE d = 1\n/*% } */ /* e */ /* f */ /*% } */ -- g", "SELECT a\nFROM t\n/*% if (x) { */ /* b */\n/*% if (x) { */ -- c\nWHERE d = 1\n/*% } */ /* e */ /* f */\n/*% } */ -- g")]
    [InlineData("SELECT a\nFROM t\nWHERE b = 1 /*% if (x) { */ /* c */ AND d = 1 /*% } */ /* e */ AND f = 2", "SELECT a\nFROM t\nWHERE\n    b = 1\n/*% if (x) { */\n    /* c */ AND d = 1\n/*% } */\n    /* e */ AND f = 2")]
    [InlineData("SELECT f(a, /*% if (x) { */ -- b\nc /*% } */ -- d\n)\nFROM t", "SELECT f(\n    a,\n/*% if (x) { */ -- b\n    c\n/*% } */ -- d\n)\nFROM t")]
    public void CommentsAreKeptWithDirectives(string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default));
    }

    [Theory]
    [InlineData("  -- a\n  /*% if (x) { */\n    -- b\n    SELECT c\n    FROM t\n  /*% } */", "-- a\n/*% if (x) { */\n-- b\nSELECT c\nFROM t\n/*% } */")]
    [InlineData("  /*% if (x) { */ /* a */ SELECT b\n    FROM t /*% } */", "/*% if (x) { */\n/* a */ SELECT b\nFROM t\n/*% } */")]
    [InlineData("  /*% if (x) { */\n    /* a */ SELECT b\n    FROM t\n  /*% } */", "/*% if (x) { */\n/* a */ SELECT b\nFROM t\n/*% } */")]
    [InlineData("  /*% if (x) { */ -- a\n    -- b\n    SELECT c FROM t\n  /*% } */", "/*% if (x) { */ -- a\n-- b\nSELECT c FROM t\n/*% } */")]
    [InlineData("SELECT a;\n  /*% if (x) { */\n    /* b */\n    DELETE FROM t\n  /*% } */;", "SELECT a;\n/*% if (x) { */\n/* b */\nDELETE FROM t\n/*% } */\n;")]
    [InlineData("DROP TABLE t;  /*% if (x) { */\n  SELECT a\n  FROM t /*% } */", "DROP TABLE t;\n/*% if (x) { */\nSELECT a\nFROM t\n/*% } */")]
    [InlineData("SELECT a; /*% if (x) { */ SELECT  b\nFROM t /*% } */", "SELECT a;\n/*% if (x) { */\nSELECT b\nFROM t\n/*% } */")]
    [InlineData("SELECT a;\n  /* b */ /*% if (x) { */ SELECT  c\nFROM t /*% } */", "SELECT a;\n/* b */\n/*% if (x) { */\nSELECT c\nFROM t\n/*% } */")]
    public void CommentsBeforeStatementStartAtFirstColumn(string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default));
    }

    [Theory]
    [InlineData("SELECT a\nFROM t /*% if (x) { */WHERE b = 1/*% } */;", "SELECT a\nFROM t\n/*% if (x) { */\nWHERE b = 1\n/*% } */\n;")]
    [InlineData("SELECT a\nFROM t\n/*% if (x) { */\nWHERE b = 1\n/*% } */\n;", "SELECT a\nFROM t\n/*% if (x) { */\nWHERE b = 1\n/*% } */\n;")]
    [InlineData("SELECT a\nFROM t\n/*% if (x) { */\nWHERE b = 1\n/*% } */ -- c\n;", "SELECT a\nFROM t\n/*% if (x) { */\nWHERE b = 1\n/*% } */ -- c\n;")]
    [InlineData("SELECT a\nFROM t\n/*% if (x) { */\nWHERE b = 1\n/*% } */ /* c */;", "SELECT a\nFROM t\n/*% if (x) { */\nWHERE b = 1\n/*% } */ /* c */;")]
    [InlineData("SELECT a\nFROM t\n/*% if (x) { */\nWHERE b = 1\n/*% } */ /* c */\n;", "SELECT a\nFROM t\n/*% if (x) { */\nWHERE b = 1\n/*% } */ /* c */\n;")]
    [InlineData("SELECT a FROM t /*% if (x) { */WHERE b = 1/*% } */ ;", "SELECT a FROM t /*% if (x) { */WHERE b = 1/*% } */;")]
    [InlineData("SELECT a FROM t\n/*% } */;SELECT  b", "SELECT a FROM t\n/*% } */\n;\nSELECT b")]
    [InlineData("SELECT a FROM t\n-- b\n;", "SELECT a FROM t\n-- b\n;")]
    public void SemicolonFollowsDirective(string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default));
    }

    [Theory]
    [InlineData("/*% if (x) { */ DELETE  FROM t; /*% } */\n/*% if (x) { */ DELETE  FROM u; /*% } */", "/*% if (x) { */ DELETE FROM t; /*% } */\n/*% if (x) { */ DELETE FROM u; /*% } */")]
    [InlineData("/*% if (x) { */ DELETE  FROM t; /*% } else { */ DELETE  FROM u; /*% } */ SELECT  a", "/*% if (x) { */ DELETE FROM t;\n/*% } else { */ DELETE FROM u; /*% } */\nSELECT a")]
    [InlineData("SELECT  a;/*% } */SELECT  b; /*% } */ /*% } */ -- c\n/*% } */ SELECT  d", "SELECT a;/*% } */\nSELECT b; /*% } */ /*% } */ -- c\n/*% } */ SELECT d")]
    [InlineData("SELECT  a; /* b */ /*% } */ /*% if (x) { */\nSELECT  c", "SELECT a; /* b */ /*% } */\n/*% if (x) { */\nSELECT c")]
    [InlineData("SELECT  a;   /*% } */\nDROP  TABLE t;   /*% } */ DROP  TABLE u", "SELECT a; /*% } */\nDROP  TABLE t;   /*% } */ DROP  TABLE u")]
    [InlineData("SELECT  a\n; /*% } */\nSELECT  b", "SELECT a; /*% } */\nSELECT b")]
    [InlineData("SELECT  a,\nb;   /*% } */ SELECT  c,\nd", "SELECT\n    a,\n    b; /*% } */\nSELECT\n    c,\n    d")]
    [InlineData("SELECT  a;\n/*% } */ SELECT  b", "SELECT a;\n/*% } */ SELECT b")]
    [InlineData("SELECT  a\nGO\n/*% } */ SELECT  b", "SELECT a\nGO\n/*% } */ SELECT b")]
    public void CloseDirectivesStayBehindSemicolon(string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default));
    }

    [Theory]
    [InlineData("/*% if (x) { */\nDELETE  FROM t;\n/*% } else { */\nDELETE  FROM u;\n/*% } */", "/*% if (x) { */\nDELETE FROM t;\n/*% } else { */\nDELETE FROM u;\n/*% } */")]
    [InlineData("  /*% if (x) { */\n  DELETE  FROM t;\n  /*% } */\n", "/*% if (x) { */\nDELETE FROM t;\n/*% } */\n")]
    [InlineData("SELECT  a; /*% } */", "SELECT a; /*% } */")]
    [InlineData("SELECT  a;  /*% } */ /* b */ /*% } */\n  /*% } */", "SELECT a; /*% } */ /* b */ /*% } */\n/*% } */")]
    [InlineData("DROP TABLE t;\n  /*% } */", "DROP TABLE t;\n  /*% } */")]
    [InlineData("  /*% if (x) { */", "  /*% if (x) { */")]
    [InlineData("SELECT  a\nGO\n  /*% } */", "SELECT a\nGO\n  /*% } */")]
    [InlineData("SELECT  a;\n  /*% if (x) { */\n  /*% } */\n  SELECT  b", "SELECT a;\n/*% if (x) { */\n/*% } */\nSELECT b")]
    public void DirectivesWithoutStatementAreComments(string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default));
    }

    [Theory]
    [InlineData("SELECT a\nFROM t\nWHERE EXISTS (/*% if (x) { */SELECT b FROM u/*% } else { */SELECT c FROM v/*% } */)", "SELECT a\nFROM t\nWHERE EXISTS (\n/*% if (x) { */\n    SELECT b\n    FROM u\n/*% } else { */\n    SELECT c\n    FROM v\n/*% } */\n)")]
    [InlineData("SELECT a\nFROM t\nWHERE b IN /*% if (x) { */(SELECT c FROM u)/*% } else { */(SELECT d FROM v)/*% } */", "SELECT a\nFROM t\nWHERE\n    b IN\n/*% if (x) { */\n    (\n        SELECT c\n        FROM u\n    )\n/*% } else { */\n    (\n        SELECT d\n        FROM v\n    )\n/*% } */")]
    [InlineData("SELECT a\nFROM (/*% if (x) { */ SELECT b FROM u /*% } */) t", "SELECT a\nFROM (\n/*% if (x) { */\n    SELECT b\n    FROM u\n/*% } */\n) t")]
    [InlineData("SELECT a, /*% if (x) { */(SELECT 1), /*% } */b\nFROM t", "SELECT\n    a,\n/*% if (x) { */\n    (\n        SELECT 1\n    ),\n/*% } */\n    b\nFROM t")]
    [InlineData("SELECT a\nFROM t\nWHERE a = (SELECT MAX(b) FROM u /*% if (x) { */GROUP BY c/*% } */)\nAND /*% if (x) { */ d = 1 /*% } */", "SELECT a\nFROM t\nWHERE\n    a = (\n        SELECT MAX(b)\n        FROM u\n/*% if (x) { */\n        GROUP BY c\n/*% } */\n    ) AND\n/*% if (x) { */\n    d = 1\n/*% } */")]
    public void SubqueriesKeepDirectives(string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default));
    }

    [Theory]
    [InlineData("SELECT SUM(a) OVER (PARTITION BY b /*% if (x) { */, c /*% } */ ORDER BY d), e\nFROM t", "SELECT\n    SUM(a) OVER (\n        PARTITION BY b\n/*% if (x) { */\n        , c\n/*% } */\n        ORDER BY d\n    ),\n    e\nFROM t")]
    [InlineData("SELECT SUM(a) OVER (\n/*% if (x) { */\nPARTITION BY b\n/*% } */\nORDER BY\n/*% if (x) { */\nc DESC\n/*% } */\n)\nFROM t", "SELECT SUM(a) OVER (\n/*% if (x) { */\n    PARTITION BY b\n/*% } */\n    ORDER BY\n/*% if (x) { */\n    c DESC\n/*% } */\n)\nFROM t")]
    [InlineData("SELECT SUM(a) OVER (PARTITION BY b /*% } */ + c)\nFROM t", "SELECT SUM(a) OVER (\n    PARTITION BY b\n/*% } */\n    + c\n)\nFROM t")]
    public void WindowsKeepDirectives(string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default));
    }

    [Theory]
    [InlineData("SELECT a\nFROM t\n\n\n/*% if (x) { */\n\n\nWHERE b = 1\n\n/*% } */\n\n\n\nORDER BY c", "SELECT a\nFROM t\n\n/*% if (x) { */\n\nWHERE b = 1\n\n/*% } */\n\nORDER BY c")]
    [InlineData("\n\n/*% if (x) { */\n\n\nSELECT a FROM t\n\n\n/*% } */\n\n\n;\n\n\n", "/*% if (x) { */\n\nSELECT a FROM t\n\n/*% } */\n\n;\n\n\n")]
    public void BlankLinesAreKeptAtDirectives(string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default));
    }

    [Theory]
    [InlineData("SELECT a\nFROM t\nWHERE b = 1 /*% if (x) { */AND c = 2/*% } */", "SELECT a\nFROM t\nWHERE\n    b = 1\n    /*% if (x) { */AND c = 2/*% } */")]
    [InlineData("SELECT a\nFROM t\nWHERE b = 1\n/*% if (x) { */ AND c = 2 /*% } */\n/*% if (x) { */ AND d = 3 /*% } else { */ AND d = 4 /*% } */", "SELECT a\nFROM t\nWHERE\n    b = 1\n    /*% if (x) { */ AND c = 2 /*% } */\n    /*% if (x) { */ AND d = 3\n    /*% } else { */ AND d = 4 /*% } */")]
    [InlineData("SELECT a\nFROM t\nWHERE b = 1\n/*% if (x) { */\nAND c = 2 /*% } */ AND d = 3\n/*% } */", "SELECT a\nFROM t\nWHERE\n    b = 1\n/*% if (x) { */\n    AND c = 2 /*% } */\n    AND d = 3\n/*% } */")]
    [InlineData("SELECT a, /*% if (x) { */ b, /*% } else { */ c, /*% } */ d\nFROM t", "SELECT\n    a,\n    /*% if (x) { */ b,\n    /*% } else { */ c, /*% } */\n    d\nFROM t")]
    [InlineData("SELECT a /*% if (x) { */\n, b/*% } */\nFROM t", "SELECT\n    a\n    /*% if (x) { */ , b/*% } */\nFROM t")]
    [InlineData("SELECT a /*% if (x) { */ /* b */\n, c/*% } */\nFROM t", "SELECT\n    a\n    /*% if (x) { */ /* b */, c/*% } */\nFROM t")]
    [InlineData("SELECT a /*% if (x) { */ -- b\n, c/*% } */\nFROM t", "SELECT\n    a /*% if (x) { */ -- b\n    , c/*% } */\nFROM t")]
    [InlineData("SELECT a\nFROM t\nWHERE b IN (/*% if (x) { */1, /*% } */2,\n/*% if (x) { */3/*% } else { */4/*% } */)\nAND c = 1", "SELECT a\nFROM t\nWHERE\n    b IN (/*% if (x) { */1, /*% } */2, /*% if (x) { */3/*% } else { */4/*% } */)\n    AND c = 1")]
    [InlineData("SELECT a\nFROM t\nWHERE (/*% } */ b = 1\nOR c = 2 /*% if (x) { */)", "SELECT a\nFROM t\nWHERE (/*% } */ b = 1 OR c = 2 /*% if (x) { */)")]
    [InlineData("SELECT a\nFROM t\nWHERE (/*% } */ b = 1 -- c\nOR d = 2 /*% if (x) { */)", "SELECT a\nFROM t\nWHERE (/*% } */\n    b = 1 -- c\n    OR d = 2 /*% if (x) { */\n)")]
    [InlineData("SELECT a\nFROM t\nWHERE b IN (/*% } */SELECT 1)", "SELECT a\nFROM t\nWHERE b IN (/*% } */\n    SELECT 1\n)")]
    [InlineData("SELECT CASE /*% } */ WHEN a = 1 THEN 1 WHEN b = 1 THEN 2 /*% if (x) { */END\nFROM t", "SELECT\n    CASE /*% } */\n        WHEN a = 1 THEN 1\n        WHEN b = 1 THEN 2\n    /*% if (x) { */END\nFROM t")]
    [InlineData("SELECT a\nFROM t /*% if (x) { */WHERE b = 1/*% } */ ORDER BY c", "SELECT a\nFROM t\n/*% if (x) { */WHERE b = 1/*% } */\nORDER BY c")]
    [InlineData("SELECT a\nFROM t\n/*% if (x) { */ WHERE b = 1\n/*% } */ /*% } */\nORDER BY c", "SELECT a\nFROM t\n/*% if (x) { */ WHERE b = 1\n/*% } */\n/*% } */\nORDER BY c")]
    [InlineData("SELECT a\nFROM t\nWHERE b = 1 /*% if (x) { */\nAND c = 2\n/*% } */ AND d = 3", "SELECT a\nFROM t\nWHERE\n    b = 1\n    /*% if (x) { */ AND c = 2\n/*% } */\n    AND d = 3")]
    [InlineData("SELECT a\nFROM t\nWHERE b = /*% if (x) { */ 1 /*% } else { */ 2 /*% } */\nAND c = 3", "SELECT a\nFROM t\nWHERE\n    b = /*% if (x) { */ 1 /*% } else { */ 2 /*% } */\n    AND c = 3")]
    [InlineData("SELECT a\nFROM t\nWHERE b = 1 /*% } */ /*% } */ -- c\nAND d = 1", "SELECT a\nFROM t\nWHERE\n    b = 1 /*% } */ /*% } */ -- c\n    AND d = 1")]
    [InlineData("SELECT a\nFROM t\nWHERE b = 1 /*% } */ /* c */ AND d = 1 /*% if (x) { *//*% } */ AND e = 1", "SELECT a\nFROM t\nWHERE\n    b = 1 /*% } */ /* c */\n    AND d = 1\n    /*% if (x) { *//*% } */ AND e = 1")]
    [InlineData("/*% if (x) { */ SELECT a\nFROM t /*% } */;", "/*% if (x) { */ SELECT a\nFROM t /*% } */;")]
    [InlineData("/*% if (x) { *//*% } */\nSELECT a\nFROM t /*% if (x) { *//*% } */\n;", "/*% if (x) { */\n/*% } */\nSELECT a\nFROM t /*% if (x) { *//*% } */;")]
    [InlineData("UPDATE t /*% if (x) { */\n/*% } */\nSET b = 1", "UPDATE t /*% if (x) { */\n/*% } */\nSET b = 1")]
    [InlineData("UPDATE t /*% if (x) { */ /* b */\n/*% } */ /* c */\nSET b = 1 /*% if (x) { */\n/*% } */;", "UPDATE t /*% if (x) { */ /* b */\n/*% } */ /* c */\nSET b = 1 /*% if (x) { */\n/*% } */\n;")]
    [InlineData("/*% if (x) { */\nSELECT a /*% } */", "/*% if (x) { */\nSELECT a /*% } */")]
    [InlineData("SELECT a\nFROM t\nWHERE b#/*% if (x) { *//*% } */\nAND c = 1", "SELECT a\nFROM t\nWHERE\n    b#/*% if (x) { *//*% } */\n    AND c = 1")]
    [InlineData("SELECT a\nFROM #t /*% if (x) { */ /* b */\n(c) /*% } */", "SELECT a\nFROM\n    #t /*% if (x) { */ /* b */\n        (c) /*% } */")]
    [InlineData("/*% if (x) { */\nINSERT INTO t (aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa, bbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbb) VALUES (1, 2) /*% } */", "/*% if (x) { */\nINSERT INTO t (\n    aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa,\n    bbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbb\n) VALUES (\n    1,\n    2\n) /*% } */")]
    [InlineData("/* b */\nSELECT a /* c */", "/* b */\nSELECT a /* c */")]
    public void InlineDirectivesAreKept(string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default with { BreakInsertStatements = BreakMode.IfLong, BreakDirectives = BreakMode.IfWritten }));
    }

    [Theory]
    [InlineData("SELECT a\nFROM t\nWHERE b = 1 /*% if (x) { */AND c = 2/*% } else { */AND c = 3/*% } */", "SELECT a\nFROM t\nWHERE\n    b = 1\n    /*% if (x) { */\n    AND c = 2\n    /*% } else { */\n    AND c = 3\n    /*% } */")]
    [InlineData("SELECT a/*% if (x) { */, b/*% } */\nFROM t /*% if (x) { */WHERE b = 1 /*% if (x) { */AND c = 2/*% } *//*% } */ ORDER BY d", "SELECT\n    a\n    /*% if (x) { */\n    , b\n    /*% } */\nFROM t\n/*% if (x) { */\nWHERE\n    b = 1\n    /*% if (x) { */\n    AND c = 2\n    /*% } */\n/*% } */\nORDER BY d")]
    [InlineData("SELECT a\nFROM t\nWHERE b IN (/*% if (x) { */1, /*% } */2)", "SELECT a\nFROM t\nWHERE b IN (\n    /*% if (x) { */\n    1,\n    /*% } */\n    2\n)")]
    [InlineData("SELECT a\nFROM t\nWHERE b IN (SELECT c FROM u /*% if (x) { */WHERE d = 1/*% } */)", "SELECT a\nFROM t\nWHERE b IN (\n    SELECT c\n    FROM u\n    /*% if (x) { */\n    WHERE d = 1\n    /*% } */\n)")]
    [InlineData("SELECT CASE /*% if (x) { */WHEN a = 1 THEN 1 /*% } */ELSE 2 END\nFROM t", "SELECT\n    CASE\n        /*% if (x) { */\n        WHEN a = 1 THEN 1\n        /*% } */\n        ELSE 2\n    END\nFROM t")]
    [InlineData("SELECT a\nFROM t JOIN u ON b = c /*% if (x) { */AND d = 1/*% } */", "SELECT a\nFROM t\nJOIN u\n    ON b = c\n    /*% if (x) { */\n    AND d = 1\n    /*% } */")]
    [InlineData("SELECT a\nFROM t\nWHERE (/*% if (x) { */b = 1 /*% } */OR c = 2)\n/*% if (x) { */AND d = 3/*% } */", "SELECT a\nFROM t\nWHERE\n    (\n        /*% if (x) { */\n        b = 1\n        /*% } */\n        OR c = 2\n    )\n    /*% if (x) { */\n    AND d = 3\n    /*% } */")]
    [InlineData("SELECT a\nFROM t\nWHERE b = /*% if (x) { */1/*% } else { */2/*% } */ AND c = 3", "SELECT a\nFROM t\nWHERE\n    b =\n    /*% if (x) { */\n    1\n    /*% } else { */\n    2\n    /*% } */\n    AND c = 3")]
    [InlineData("SELECT a\nFROM t\n/*% } */\nWHERE b = 1 /*% } else { */ AND c = 2", "SELECT a\nFROM t\n/*% } */\nWHERE\n    b = 1\n    /*% } else { */\n    AND c = 2")]
    [InlineData("SELECT a\nFROM t\n/*% var b = 1; */\nWHERE c = 1 /*% if (x) { */ -- d\n-- e\nAND f = 1\n/* g */ /*% } */", "SELECT a\nFROM t\n/*% var b = 1; */\nWHERE\n    c = 1\n    /*% if (x) { */ -- d\n    -- e\n    AND f = 1\n/* g */\n    /*% } */")]
    [InlineData("  /*% if (x) { */\n  SELECT a FROM t\n  /*% } */", "/*% if (x) { */\nSELECT a FROM t\n/*% } */")]
    public void DirectivesAreIndented(string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default with { IndentDirectives = true }));
    }

    [Theory]
    [InlineData("SELECT a\nFROM t\nWHERE b = 1\n/*% if (x) { */\nAND c = 2\n  -- d\n  /*% } */\nSELECT e", "SELECT a\nFROM t\nWHERE\n    b = 1\n    /*% if (x) { */\n    AND c = 2\n    -- d\n    /*% } */\nSELECT e")]
    [InlineData("SELECT a\nFROM t\nWHERE b = 1\n  /*% if (x) { */\n  AND c = 2\n  /*% } */\n  EXEC  d", "SELECT a\nFROM t\nWHERE\n    b = 1\n    /*% if (x) { */\n    AND c = 2\n    /*% } */\n  EXEC  d")]
    [InlineData("SELECT a\nFROM t\nWHERE b = 1\n/*% if (x) { */\nAND c = 2\n/*% } */ /* d */ SELECT e", "SELECT a\nFROM t\nWHERE\n    b = 1\n    /*% if (x) { */\n    AND c = 2\n    /*% } */\n/* d */ SELECT e")]
    [InlineData("SELECT a\nFROM t\nWHERE b = 1\n/*% if (x) { */\nAND c = 2\n  /*% } */  EXEC  d", "SELECT a\nFROM t\nWHERE\n    b = 1\n    /*% if (x) { */\n    AND c = 2\n    /*% } */  EXEC  d")]
    [InlineData("SELECT a\nFROM t\nWHERE b = 1\n/*% if (x) { */\nAND c = 2\n/*% } else { */\nSELECT d\n/*% } */", "SELECT a\nFROM t\nWHERE\n    b = 1\n    /*% if (x) { */\n    AND c = 2\n    /*% } else { */\nSELECT d\n/*% } */")]
    [InlineData("SELECT a FROM t /*% if (x) { */ WHERE b = 1\n/*% } */ SELECT c", "SELECT a FROM t /*% if (x) { */ WHERE b = 1\n/*% } */\nSELECT c")]
    [InlineData("SELECT a\nFROM t\nWHERE b = 1 /*% if (x) { */\nSELECT c\nFROM u\nWHERE d = 1\n/*% } */\nAND e = 2", "SELECT a\nFROM t\nWHERE b = 1\n/*% if (x) { */\nSELECT c\nFROM u\nWHERE\n    d = 1\n/*% } */\n    AND e = 2")]
    [InlineData("DELETE FROM t /*% if (x) { */\nDELETE FROM u\n/*% } */", "DELETE FROM t\n/*% if (x) { */\nDELETE FROM u\n/*% } */")]
    [InlineData("SELECT a\nFROM t /*% if (x) { */\n  EXEC  b", "SELECT a\nFROM t /*% if (x) { */\n  EXEC  b")]
    public void DirectivesOfStatementsWithoutSemicolonAreIndented(string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default with { IndentDirectives = true }));
        Assert.Equal(expected.Replace("    /*%", "/*%", StringComparison.Ordinal), FormattingSource.Format(source, FormatterOptions.Default));
    }

    [Theory]
    [InlineData("SELECT a\nFROM t\nWHERE b = 1 /*% if (x) { */AND c = 2\n/*% } */", "SELECT a\nFROM t\nWHERE\n    b = 1\n    /*% if (x) { */AND c = 2\n    /*% } */")]
    [InlineData("SELECT a\nFROM t\nWHERE b = 1\n/*% if (x) { */\nAND c = 2 /*% } */\nORDER BY d", "SELECT a\nFROM t\nWHERE\n    b = 1\n    /*% if (x) { */\n    AND c = 2 /*% } */\nORDER BY d")]
    [InlineData("SELECT a\nFROM t /*% if (x) { */WHERE b = 1\nAND c = 2\n/*% } */", "SELECT a\nFROM t\n/*% if (x) { */WHERE\n    b = 1\n    AND c = 2\n/*% } */")]
    [InlineData("SELECT f(/*% if (x) { */a,\nb\n/*% } */)\nFROM t", "SELECT f(\n    /*% if (x) { */a,\n    b\n    /*% } */\n)\nFROM t")]
    [InlineData("SELECT a\nFROM t\nWHERE b = 1 /*% if (x) { */ AND (c = 2\nOR d = 3\n/*% } else { */\nOR d = 4)\n/*% } */", "SELECT a\nFROM t\nWHERE\n    b = 1\n    /*% if (x) { */ AND (\n        c = 2\n        OR d = 3\n    /*% } else { */\n        OR d = 4\n    )\n    /*% } */")]
    [InlineData("SELECT a /*% if (x) { */ -- b\n, c\n/*% } */\nFROM t", "SELECT\n    a /*% if (x) { */ -- b\n    , c\n    /*% } */\nFROM t")]
    public void InlineDirectivesAreIndented(string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default with { BreakDirectives = BreakMode.IfWritten, IndentDirectives = true }));
    }

    [Theory]
    [InlineData("SELECT a FROM t /*% if (a) { */WHERE b = /*@ id */1/*% } */", "SELECT a FROM t /*% if (a) { */WHERE b = /*@ id */1/*% } */")]
    [InlineData("SELECT a\nFROM t /*% if (a) { */WHERE b = /*@ id */1/*% } else if (b) { */WHERE b=2/*% } else { */WHERE b=3/*% } */ ORDER BY /*# name */c", "SELECT a\nFROM t\n/*% if (a) { */\nWHERE b = /*@ id */1\n/*% } else if (b) { */\nWHERE b = 2\n/*% } else { */\nWHERE b = 3\n/*% } */\nORDER BY /*# name */c")]
    [InlineData("SELECT a\nFROM t WHERE 1=1 /*% foreach (var a in b) { */ AND b<>/*@ id */1 /*% } */", "SELECT a\nFROM t\nWHERE\n    1 = 1\n/*% foreach (var a in b) { */\n    AND b <> /*@ id */1\n/*% } */")]
    [InlineData("UPDATE t\nSET /*% if (a) { */a = /*@ id */'b' ,/*% } */ c = 1 /*% if (a) { */ , d = /*@ id */2/*% } */", "UPDATE t\nSET\n/*% if (a) { */\n    a = /*@ id */'b',\n/*% } */\n    c = 1\n/*% if (a) { */\n    , d = /*@ id */2\n/*% } */")]
    [InlineData("SELECT a\nFROM t\nWHERE b IN (/*% foreach (var a in b) { *//*@ id */1,/*% } */0)", "SELECT a\nFROM t\nWHERE b IN (\n/*% foreach (var a in b) { */\n    /*@ id */1,\n/*% } */\n    0\n)")]
    [InlineData("SELECT a\nFROM t\nWHERE b IN /*@ id */(1,2) /*% if (a) { */ -- c\nAND d = 1/*% } */ /* e */", "SELECT a\nFROM t\nWHERE\n    b IN /*@ id */(1, 2)\n/*% if (a) { */ -- c\n    AND d = 1\n/*% } */ /* e */")]
    [InlineData("  /*% if (a) { */\n  DELETE  FROM t;\n  /*% } else { */\n  DELETE  FROM u;\n  /*% } */", "/*% if (a) { */\nDELETE FROM t;\n/*% } else { */\nDELETE FROM u;\n/*% } */")]
    public void DirectivesAreSeparatedInEachPlace(string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default));
    }

    [Theory]
    [InlineData("SELECT a\nFROM t WHERE b = 1 /*% if (a) { */ AND c = /*@ id */1 /*% } else { */ AND c = 2 /*% } */", "SELECT a\nFROM t\nWHERE\n    b = 1\n    /*% if (a) { */ AND c = /*@ id */1\n    /*% } else { */ AND c = 2 /*% } */")]
    [InlineData("SELECT a\nFROM t /*% if (a) { */WHERE b = 1\n/*% if (a) { */\nAND c = /*@ id */1/*% } */\n/*% } */", "SELECT a\nFROM t\n/*% if (a) { */WHERE\n    b = 1\n    /*% if (a) { */\n    AND c = /*@ id */1/*% } */\n/*% } */")]
    public void InlineDirectivesAreKeptInNestedBranches(string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default with { BreakDirectives = BreakMode.IfWritten, IndentDirectives = true }));
    }

    [Theory]
    [InlineData("SELECT a/*% if (x) { */, b/*% } else { */, c/*% } */\nFROM t", "SELECT\n    a\n/*% if (x) { */\n    , b\n/*% } else { */\n    , c\n/*% } */\nFROM t")]
    [InlineData("SELECT a/*%if b */, c/*%end*/\nFROM t", "SELECT\n    a\n/*%if b */\n    , c\n/*%end*/\nFROM t")]
    [InlineData("SELECT a/*IF b*/, c/*END*/\nFROM t", "SELECT\n    a/*IF b*/,\n    c/*END*/\nFROM t")]
    public void CommasMoveBehindDirectives(string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default));
    }

    [Theory]
    [InlineData(BreakMode.IfWritten, "SELECT a, b /*% if (x) { */, c/*% } */, d\nFROM t", "SELECT\n    a,\n    b\n/*% if (x) { */\n    , c\n/*% } */\n    , d\nFROM t")]
    [InlineData(BreakMode.IfWritten, "SELECT a, /*% if (x) { */b, /*% } */c, d\nFROM t", "SELECT\n    a,\n/*% if (x) { */\n    b,\n/*% } */\n    c,\n    d\nFROM t")]
    [InlineData(BreakMode.IfWritten, "SELECT a, b\nFROM t /*% if (x) { */WHERE c = 1/*% } */", "SELECT a, b\nFROM t\n/*% if (x) { */\nWHERE c = 1\n/*% } */")]
    [InlineData(BreakMode.IfLong, "SELECT a, b /*% if (x) { */, c/*% } */, d\nFROM t", "SELECT\n    a, b\n/*% if (x) { */\n    , c\n/*% } */\n    , d\nFROM t")]
    [InlineData(BreakMode.IfLong, "SELECT a, /*% if (x) { */b, /*% } */c, d\nFROM t", "SELECT\n    a,\n/*% if (x) { */\n    b,\n/*% } */\n    c, d\nFROM t")]
    [InlineData(BreakMode.IfLong, "SELECT a, b\nFROM t /*% if (x) { */WHERE c = 1/*% } */", "SELECT a, b\nFROM t\n/*% if (x) { */\nWHERE c = 1\n/*% } */")]
    public void SeparateDirectivesAreLineBreaksInList(BreakMode mode, string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default with { BreakListItems = mode }));
    }

    [Theory]
    [InlineData(BreakMode.IfWritten, "SELECT a\nFROM t\nWHERE b = 1 AND c = 2 /*% if (x) { */AND d = 3/*% } */", "SELECT a\nFROM t\nWHERE\n    b = 1\n    AND c = 2\n/*% if (x) { */\n    AND d = 3\n/*% } */")]
    [InlineData(BreakMode.IfWritten, "SELECT a\nFROM t\nWHERE b = 1 AND c = 2 /*% if (x) { */ORDER BY d/*% } */", "SELECT a\nFROM t\nWHERE b = 1 AND c = 2\n/*% if (x) { */\nORDER BY d\n/*% } */")]
    [InlineData(BreakMode.IfWritten, "SELECT a\nFROM t\nWHERE (b = 1 /*% if (x) { */OR c = 2/*% } */) AND d = 3", "SELECT a\nFROM t\nWHERE (\n    b = 1\n/*% if (x) { */\n    OR c = 2\n/*% } */\n) AND d = 3")]
    [InlineData(BreakMode.IfLong, "SELECT a\nFROM t\nWHERE b = 1 AND c = 2 /*% if (x) { */AND d = 3/*% } */", "SELECT a\nFROM t\nWHERE\n    b = 1 AND c = 2\n/*% if (x) { */\n    AND d = 3\n/*% } */")]
    [InlineData(BreakMode.IfLong, "SELECT a\nFROM t\nWHERE b = 1 AND c = 2 /*% if (x) { */ORDER BY d/*% } */", "SELECT a\nFROM t\nWHERE b = 1 AND c = 2\n/*% if (x) { */\nORDER BY d\n/*% } */")]
    [InlineData(BreakMode.IfLong, "SELECT a\nFROM t\nWHERE (b = 1 /*% if (x) { */OR c = 2/*% } */) AND d = 3", "SELECT a\nFROM t\nWHERE\n    (\n        b = 1\n/*% if (x) { */\n        OR c = 2\n/*% } */\n    )\n    AND d = 3")]
    public void SeparateDirectivesAreLineBreaksInConditions(BreakMode mode, string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default with { BreakConditions = mode }));
    }

    [Theory]
    [InlineData(BodyPosition.NextLine, "SELECT a\nFROM t\nWHERE /*% if (x) { */b = 1/*% } */", "SELECT\n    a\nFROM\n    t\nWHERE\n/*% if (x) { */\n    b = 1\n/*% } */")]
    [InlineData(BodyPosition.NextLine, "SELECT /*% if (x) { */a/*% } else { */b/*% } */\nFROM t\nWHERE c = 1", "SELECT\n/*% if (x) { */\n    a\n/*% } else { */\n    b\n/*% } */\nFROM\n    t\nWHERE\n    c = 1")]
    [InlineData(BodyPosition.IfMultiline, "SELECT a\nFROM t\nWHERE /*% if (x) { */b = 1/*% } */", "SELECT a\nFROM t\nWHERE\n/*% if (x) { */\n    b = 1\n/*% } */")]
    [InlineData(BodyPosition.IfMultiline, "SELECT /*% if (x) { */a/*% } else { */b/*% } */\nFROM t\nWHERE c = 1", "SELECT\n/*% if (x) { */\n    a\n/*% } else { */\n    b\n/*% } */\nFROM t\nWHERE c = 1")]
    [InlineData(BodyPosition.SameLine, "SELECT a\nFROM t\nWHERE /*% if (x) { */b = 1/*% } */", "SELECT a\nFROM t\nWHERE\n/*% if (x) { */\n    b = 1\n/*% } */")]
    [InlineData(BodyPosition.SameLine, "SELECT /*% if (x) { */a/*% } else { */b/*% } */\nFROM t\nWHERE c = 1", "SELECT\n/*% if (x) { */\n    a\n/*% } else { */\n    b\n/*% } */\nFROM t\nWHERE c = 1")]
    public void SeparateDirectivesAreLineBreaksInClause(BodyPosition mode, string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default with { ClauseBodyPosition = mode }));
    }

    [Theory]
    [InlineData(BreakMode.IfWritten, "SELECT a\nFROM t\nWHERE b IN (1/*% if (x) { */, 2/*% } */)", "SELECT a\nFROM t\nWHERE b IN (\n    1\n/*% if (x) { */\n    , 2\n/*% } */\n)")]
    [InlineData(BreakMode.IfWritten, "SELECT a\nFROM t\nWHERE /*% if (x) { */(b = 1)/*% } */", "SELECT a\nFROM t\nWHERE\n/*% if (x) { */\n    (b = 1)\n/*% } */")]
    [InlineData(BreakMode.IfWritten, "SELECT a\nFROM t\nWHERE b IN (1, 2) /*% if (x) { */AND c = 1/*% } */", "SELECT a\nFROM t\nWHERE\n    b IN (1, 2)\n/*% if (x) { */\n    AND c = 1\n/*% } */")]
    [InlineData(BreakMode.IfLong, "SELECT a\nFROM t\nWHERE b IN (1/*% if (x) { */, 2/*% } */)", "SELECT a\nFROM t\nWHERE b IN (\n    1\n/*% if (x) { */\n    , 2\n/*% } */\n)")]
    [InlineData(BreakMode.IfLong, "SELECT a\nFROM t\nWHERE /*% if (x) { */(b = 1)/*% } */", "SELECT a\nFROM t\nWHERE\n/*% if (x) { */\n    (b = 1)\n/*% } */")]
    [InlineData(BreakMode.IfLong, "SELECT a\nFROM t\nWHERE b IN (1, 2) /*% if (x) { */AND c = 1/*% } */", "SELECT a\nFROM t\nWHERE\n    b IN (1, 2)\n/*% if (x) { */\n    AND c = 1\n/*% } */")]
    public void SeparateDirectivesAreLineBreaksInParentheses(BreakMode mode, string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default with { BreakParentheses = mode }));
    }

    [Theory]
    [InlineData(BreakMode.Always, "/*% if (x) { */\nSELECT a FROM t\n/*% } */", "/*% if (x) { */\nSELECT a\nFROM t\n/*% } */")]
    [InlineData(BreakMode.Always, "SELECT a\nFROM t /*% if (x) { */WHERE b = 1/*% } */", "SELECT a\nFROM t\n/*% if (x) { */\nWHERE b = 1\n/*% } */")]
    [InlineData(BreakMode.Always, "SELECT a FROM t\n/*% if (x) { */\nWHERE b = 1 /*% } */", "SELECT a\nFROM t\n/*% if (x) { */\nWHERE b = 1\n/*% } */")]
    [InlineData(BreakMode.IfWritten, "/*% if (x) { */\nSELECT a FROM t\n/*% } */", "/*% if (x) { */\nSELECT a FROM t\n/*% } */")]
    [InlineData(BreakMode.IfWritten, "SELECT a\nFROM t /*% if (x) { */WHERE b = 1/*% } */", "SELECT a\nFROM t\n/*% if (x) { */\nWHERE b = 1\n/*% } */")]
    [InlineData(BreakMode.IfWritten, "SELECT a FROM t\n/*% if (x) { */\nWHERE b = 1 /*% } */", "SELECT a\nFROM t\n/*% if (x) { */\nWHERE b = 1\n/*% } */")]
    [InlineData(BreakMode.IfLong, "/*% if (x) { */\nSELECT a FROM t\n/*% } */", "/*% if (x) { */\nSELECT a FROM t\n/*% } */")]
    [InlineData(BreakMode.IfLong, "SELECT a\nFROM t /*% if (x) { */WHERE b = 1/*% } */", "SELECT a FROM t /*% if (x) { */WHERE b = 1/*% } */")]
    [InlineData(BreakMode.IfLong, "SELECT a FROM t\n/*% if (x) { */\nWHERE b = 1 /*% } */", "SELECT a\nFROM t\n/*% if (x) { */\nWHERE b = 1\n/*% } */")]
    [InlineData(BreakMode.Always, "SELECT a/*% } */\n/* b *//*% if (x) { */SELECT c", "SELECT a\n/*% } */\n/* b */\n/*% if (x) { */\nSELECT c")]
    public void StatementsWithDirectivesAreBroken(BreakMode mode, string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default with { BreakStatements = mode }));
    }

    [Theory]
    [InlineData(TokenPosition.Leading, "SELECT a,\n/*% if (x) { */\nb,\n/*% } */\nc\nFROM t", "SELECT\n    a,\n/*% if (x) { */\n    b,\n/*% } */\n    c\nFROM t")]
    [InlineData(TokenPosition.Leading, "SELECT a\n/*% if (x) { */\n, b\n/*% } */\n, c\nFROM t", "SELECT\n    a\n/*% if (x) { */\n    , b\n/*% } */\n    , c\nFROM t")]
    [InlineData(TokenPosition.Leading, "SELECT a, /*% if (x) { */ -- b\nc,/*% } */ d\nFROM t", "SELECT\n    a,\n/*% if (x) { */ -- b\n    c,\n/*% } */\n    d\nFROM t")]
    [InlineData(TokenPosition.Leading, "SELECT a, -- b\n/*% if (x) { */\nc,\n-- d\n/*% } */ e, f\nFROM t", "SELECT\n    a, -- b\n/*% if (x) { */\n    c,\n    -- d\n/*% } */\n    e\n    , f\nFROM t")]
    [InlineData(TokenPosition.Trailing, "SELECT a,\n/*% if (x) { */\nb,\n/*% } */\nc\nFROM t", "SELECT\n    a,\n/*% if (x) { */\n    b,\n/*% } */\n    c\nFROM t")]
    [InlineData(TokenPosition.Trailing, "SELECT a\n/*% if (x) { */\n, b\n/*% } */\n, c\nFROM t", "SELECT\n    a\n/*% if (x) { */\n    , b\n/*% } */\n    , c\nFROM t")]
    [InlineData(TokenPosition.Trailing, "SELECT a, /*% if (x) { */ -- b\nc,/*% } */ d\nFROM t", "SELECT\n    a,\n/*% if (x) { */ -- b\n    c,\n/*% } */\n    d\nFROM t")]
    [InlineData(TokenPosition.Trailing, "SELECT a, -- b\n/*% if (x) { */\nc,\n-- d\n/*% } */ e, f\nFROM t", "SELECT\n    a, -- b\n/*% if (x) { */\n    c,\n    -- d\n/*% } */\n    e,\n    f\nFROM t")]
    public void CommasDoNotMoveOverDirectives(TokenPosition position, string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default with { CommaPosition = position }));
    }

    [Theory]
    [InlineData(TokenPosition.Leading, "SELECT a\nFROM t\nWHERE b = 1\n/*% if (x) { */\nAND c = 2\n/*% } */\nAND d = 3", "SELECT a\nFROM t\nWHERE\n    b = 1\n/*% if (x) { */\n    AND c = 2\n/*% } */\n    AND d = 3")]
    [InlineData(TokenPosition.Leading, "SELECT a\nFROM t\nWHERE b = 1 AND\n/*% if (x) { */\nc = 2 AND\n/*% } */\nd = 3", "SELECT a\nFROM t\nWHERE\n    b = 1 AND\n/*% if (x) { */\n    c = 2 AND\n/*% } */\n    d = 3")]
    [InlineData(TokenPosition.Leading, "SELECT a\nFROM t\nWHERE b = 1 AND /*% if (x) { */ -- c\nd = 2 AND /*% } */ d = 3 OR e = 4", "SELECT a\nFROM t\nWHERE\n    b = 1 AND\n/*% if (x) { */ -- c\n    d = 2 AND\n/*% } */\n    d = 3\n    OR e = 4")]
    [InlineData(TokenPosition.Leading, "SELECT a\nFROM t\nWHERE b = 1 AND -- c\n/*% if (x) { */\nd = 2 AND\n-- e\n/*% } */ d = 3 AND\n-- f\ne = 4", "SELECT a\nFROM t\nWHERE\n    b = 1 AND -- c\n/*% if (x) { */\n    d = 2 AND\n    -- e\n/*% } */\n    d = 3\n    AND\n        -- f\n        e = 4")]
    [InlineData(TokenPosition.Trailing, "SELECT a\nFROM t\nWHERE b = 1\n/*% if (x) { */\nAND c = 2\n/*% } */\nAND d = 3", "SELECT a\nFROM t\nWHERE\n    b = 1\n/*% if (x) { */\n    AND c = 2\n/*% } */\n    AND d = 3")]
    [InlineData(TokenPosition.Trailing, "SELECT a\nFROM t\nWHERE b = 1 AND\n/*% if (x) { */\nc = 2 AND\n/*% } */\nd = 3", "SELECT a\nFROM t\nWHERE\n    b = 1 AND\n/*% if (x) { */\n    c = 2 AND\n/*% } */\n    d = 3")]
    [InlineData(TokenPosition.Trailing, "SELECT a\nFROM t\nWHERE b = 1 AND /*% if (x) { */ -- c\nd = 2 AND /*% } */ d = 3 OR e = 4", "SELECT a\nFROM t\nWHERE\n    b = 1 AND\n/*% if (x) { */ -- c\n    d = 2 AND\n/*% } */\n    d = 3 OR\n    e = 4")]
    [InlineData(TokenPosition.Trailing, "SELECT a\nFROM t\nWHERE b = 1 AND -- c\n/*% if (x) { */\nd = 2 AND\n-- e\n/*% } */ d = 3 AND\n-- f\ne = 4", "SELECT a\nFROM t\nWHERE\n    b = 1 AND -- c\n/*% if (x) { */\n    d = 2 AND\n    -- e\n/*% } */\n    d = 3 AND\n    -- f\n    e = 4")]
    public void LogicalOperatorsDoNotMoveOverDirectives(TokenPosition position, string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default with { LogicalOperatorPosition = position }));
    }

    [Theory]
    [InlineData(TokenPosition.Leading, "SELECT a\nFROM t\nJOIN u /*% if (x) { */ON b = c/*% } else { */ON b = d/*% } */\nWHERE e = 1", "SELECT a\nFROM t\nJOIN u\n/*% if (x) { */\n    ON b = c\n/*% } else { */\n    ON b = d\n/*% } */\nWHERE e = 1")]
    [InlineData(TokenPosition.Leading, "SELECT a\nFROM t\nJOIN u ON /*% if (x) { */b = c/*% } else { */b = d/*% } */\nWHERE e = 1", "SELECT a\nFROM t\nJOIN u\n    ON\n/*% if (x) { */\n    b = c\n/*% } else { */\n    b = d\n/*% } */\nWHERE e = 1")]
    [InlineData(TokenPosition.Leading, "SELECT a\nFROM t\nJOIN u ON b = c /*% if (x) { */AND b = d/*% } */\nWHERE e = 1", "SELECT a\nFROM t\nJOIN u\n    ON b = c\n/*% if (x) { */\n    AND b = d\n/*% } */\nWHERE e = 1")]
    [InlineData(TokenPosition.Leading, "SELECT a\nFROM t\nJOIN u ON (b = c /*% if (x) { */AND b = d/*% } */)\nWHERE e = 1", "SELECT a\nFROM t\nJOIN u\n    ON (\n        b = c\n/*% if (x) { */\n        AND b = d\n/*% } */\n    )\nWHERE e = 1")]
    [InlineData(TokenPosition.Leading, "SELECT a\nFROM t\nJOIN /*% if (x) { */u/*% } else { */v/*% } */ w ON b = c", "SELECT a\nFROM t\nJOIN\n/*% if (x) { */\n    u\n/*% } else { */\n    v\n/*% } */\n    w ON b = c")]
    [InlineData(TokenPosition.Trailing, "SELECT a\nFROM t\nJOIN u /*% if (x) { */ON b = c/*% } else { */ON b = d/*% } */\nWHERE e = 1", "SELECT a\nFROM t\nJOIN u\n/*% if (x) { */\n    ON b = c\n/*% } else { */\n    ON b = d\n/*% } */\nWHERE e = 1")]
    [InlineData(TokenPosition.Trailing, "SELECT a\nFROM t\nJOIN u ON /*% if (x) { */b = c/*% } else { */b = d/*% } */\nWHERE e = 1", "SELECT a\nFROM t\nJOIN u ON\n/*% if (x) { */\n    b = c\n/*% } else { */\n    b = d\n/*% } */\nWHERE e = 1")]
    [InlineData(TokenPosition.Trailing, "SELECT a\nFROM t\nJOIN u ON b = c /*% if (x) { */AND b = d/*% } */\nWHERE e = 1", "SELECT a\nFROM t\nJOIN u ON\n    b = c\n/*% if (x) { */\n    AND b = d\n/*% } */\nWHERE e = 1")]
    [InlineData(TokenPosition.Trailing, "SELECT a\nFROM t\nJOIN u ON (b = c /*% if (x) { */AND b = d/*% } */)\nWHERE e = 1", "SELECT a\nFROM t\nJOIN u ON\n    (\n        b = c\n/*% if (x) { */\n        AND b = d\n/*% } */\n    )\nWHERE e = 1")]
    [InlineData(TokenPosition.Trailing, "SELECT a\nFROM t\nJOIN /*% if (x) { */u/*% } else { */v/*% } */ w ON b = c", "SELECT a\nFROM t\nJOIN\n/*% if (x) { */\n    u\n/*% } else { */\n    v\n/*% } */\n    w ON b = c")]
    public void JoinConditionsKeepDirectives(TokenPosition position, string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default with { JoinOnPosition = position }));
    }

    [Fact]
    public void DirectivesOfUnfinishedActionsAreNotIndented()
    {
        const string source = "MERGE INTO t USING u ON a = 1 WHEN MATCHED THEN/*% if (x) { */\n-- b";
        const string expected = "MERGE INTO t\nUSING u ON a = 1\nWHEN MATCHED THEN\n/*% if (x) { */\n-- b";

        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default with { BreakStatements = BreakMode.Always, IndentDirectives = true }));
    }
}
