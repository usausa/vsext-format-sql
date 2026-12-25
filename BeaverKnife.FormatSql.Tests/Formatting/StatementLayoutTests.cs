namespace BeaverKnife.FormatSql.Core.Formatting;

using BeaverKnife.FormatSql.Core.Options;
using BeaverKnife.FormatSql.Core.Syntax;

public sealed class StatementLayoutTests
{
    [Theory]
    [InlineData(LayoutMode.Preserve, "SELECT a, b FROM t", "SELECT a, b FROM t")]
    [InlineData(LayoutMode.Preserve, "SELECT a, b\nFROM t", "SELECT\n    a,\n    b\nFROM t")]
    [InlineData(LayoutMode.Preserve, "SELECT a, b FROM t\n;", "SELECT a, b FROM t;")]
    [InlineData(LayoutMode.Preserve, "SELECT a, b FROM t\n  -- c", "SELECT a, b FROM t\n    -- c")]
    [InlineData(LayoutMode.Preserve, "SELECT a, b FROM t\n-- c", "SELECT a, b FROM t\n-- c")]
    [InlineData(LayoutMode.Preserve, "SELECT a, b FROM t -- c", "SELECT a, b FROM t -- c")]
    [InlineData(LayoutMode.Preserve, "SELECT a, b -- c\nFROM t", "SELECT\n    a,\n    b -- c\nFROM t")]
    [InlineData(LayoutMode.Preserve, "SELECT a,\nb,", "SELECT\n    a,\n    b,")]
    [InlineData(LayoutMode.Preserve, "SELECT TOP 1(a),\nb", "SELECT TOP 1\n    (a),\n    b")]
    [InlineData(LayoutMode.Preserve, "SELECT TOP @a(b),\nc", "SELECT TOP @a\n    (b),\n    c")]
    [InlineData(LayoutMode.Preserve, "SELECT TOP (1)a,\nb", "SELECT TOP (1)\n    a,\n    b")]
    [InlineData(LayoutMode.Preserve, "SELECT  a\nFROM", "SELECT a\nFROM")]
    [InlineData(LayoutMode.Always, "SELECT a, b FROM t", "SELECT\n    a,\n    b\nFROM t")]
    [InlineData(LayoutMode.Never, "SELECT a,\n b\nFROM t", "SELECT a, b FROM t")]
    [InlineData(LayoutMode.Never, "SELECT a, -- b\n c\nFROM t", "SELECT\n    a, -- b\n    c\nFROM t")]
    [InlineData(LayoutMode.Never, "SELECT a,\n /* b */\n c\nFROM t", "SELECT\n    a,\n    /* b */\n    c\nFROM t")]
    [InlineData(LayoutMode.Never, "SELECT a, b\nFROM t\n  -- c", "SELECT a, b FROM t\n    -- c")]
    [InlineData(LayoutMode.Never, "SELECT a\nFROM t\nWHERE b IN (SELECT 1)", "SELECT a\nFROM t\nWHERE b IN (\n    SELECT 1\n)")]
    public void StatementsAreBroken(LayoutMode mode, string source, string expected)
    {
        Assert.Equal(expected, Format(source, FormatterOptions.Default with { BreakStatements = mode }));
    }

    [Theory]
    [InlineData(LayoutMode.Preserve, "SELECT a\nFROM\nt\nWHERE b = 1\nORDER BY\nc, d", "SELECT a\nFROM\n    t\nWHERE b = 1\nORDER BY\n    c,\n    d")]
    [InlineData(LayoutMode.Preserve, "SELECT a,\nb\nFROM t\nWHERE c = 1\nAND d = 2", "SELECT a,\n    b\nFROM t\nWHERE c = 1\n    AND d = 2")]
    [InlineData(LayoutMode.Always, "SELECT a\nFROM t, u\nWHERE b = 1\nGROUP BY c\nHAVING d = 1", "SELECT\n    a\nFROM\n    t,\n    u\nWHERE\n    b = 1\nGROUP BY\n    c\nHAVING\n    d = 1")]
    [InlineData(LayoutMode.Always, "UPDATE t\nSET a = 1\nWHERE b = 1\nRETURNING c", "UPDATE\n    t\nSET\n    a = 1\nWHERE\n    b = 1\nRETURNING\n    c")]
    [InlineData(LayoutMode.Always, "SELECT DISTINCT a\nINTO u\nFROM t\nFOR UPDATE", "SELECT DISTINCT\n    a\nINTO u\nFROM\n    t\nFOR UPDATE")]
    [InlineData(LayoutMode.Always, "SELECT a\nFROM t START WITH b = 1 CONNECT BY PRIOR b = c ORDER SIBLINGS BY d", "SELECT\n    a\nFROM\n    t\nSTART WITH\n    b = 1\nCONNECT BY\n    PRIOR b = c\nORDER SIBLINGS BY\n    d")]
    [InlineData(LayoutMode.Always, "SELECT a\nFROM t LOCK IN SHARE MODE", "SELECT\n    a\nFROM\n    t\nLOCK IN SHARE MODE")]
    [InlineData(LayoutMode.Always, "SELECT a\nFROM (t)", "SELECT\n    a\nFROM (t)")]
    [InlineData(LayoutMode.Always, "SELECT a\nFROM /* b */(t)", "SELECT\n    a\nFROM /* b */(t)")]
    [InlineData(LayoutMode.Always, "SELECT a\nFROM (t), u\nWHERE (b = 1)", "SELECT\n    a\nFROM\n    (t),\n    u\nWHERE\n    (b = 1)")]
    [InlineData(LayoutMode.Never, "SELECT\na, b\nFROM\nt\nWHERE\nc = 1 AND d = 2", "SELECT a,\n    b\nFROM t\nWHERE c = 1\n    AND d = 2")]
    [InlineData(LayoutMode.Never, "SELECT a\nFROM t START WITH\nb = 1 AND c = 2 CONNECT BY NOCYCLE\nPRIOR b = c AND d = 3 ORDER SIBLINGS BY\nd, e", "SELECT a\nFROM t\nSTART WITH b = 1\n    AND c = 2\nCONNECT BY NOCYCLE PRIOR b = c\n    AND d = 3\nORDER SIBLINGS BY d,\n    e")]
    [InlineData(LayoutMode.Never, "SELECT a\nFROM t\nWHERE b\n-- c\n= 1", "SELECT a\nFROM t\nWHERE b\n        -- c\n        = 1")]
    [InlineData(LayoutMode.Multiline, "SELECT\na\nFROM\nt, u\nWHERE\nc = 1", "SELECT a\nFROM\n    t,\n    u\nWHERE c = 1")]
    [InlineData(LayoutMode.Multiline, "SELECT a FROM t START WITH b = 1\nCONNECT BY NOCYCLE PRIOR b = c AND d = 3 ORDER SIBLINGS BY d, e", "SELECT a\nFROM t\nSTART WITH b = 1\nCONNECT BY NOCYCLE\n    PRIOR b = c\n    AND d = 3\nORDER SIBLINGS BY\n    d,\n    e")]
    [InlineData(LayoutMode.Multiline, "SELECT a\n+ b\nFROM t\nWHERE c\n= 1", "SELECT\n    a\n        + b\nFROM t\nWHERE\n    c\n        = 1")]
    public void ClauseBodiesAreBroken(LayoutMode mode, string source, string expected)
    {
        Assert.Equal(expected, Format(source, FormatterOptions.Default with { BreakClauseBodies = mode }));
    }

    [Theory]
    [InlineData(LayoutMode.Preserve, "SELECT a, b\nFROM t", "SELECT a, b\nFROM t")]
    [InlineData(LayoutMode.Preserve, "SELECT\na, b\nFROM t", "SELECT a, b\nFROM t")]
    [InlineData(LayoutMode.Preserve, "SELECT a,\nb, c\nFROM t", "SELECT\n    a,\n    b,\n    c\nFROM t")]
    [InlineData(LayoutMode.Preserve, "SELECT a, b\n, c\nFROM t", "SELECT\n    a,\n    b,\n    c\nFROM t")]
    [InlineData(LayoutMode.Preserve, "SELECT a, -- b\nc, d\nFROM t", "SELECT\n    a, -- b\n    c,\n    d\nFROM t")]
    [InlineData(LayoutMode.Preserve, "SELECT a, b\n+ c\nFROM t", "SELECT\n    a, b\n        + c\nFROM t")]
    [InlineData(LayoutMode.Preserve, "SELECT a\n/* b */\n+ c, d\nFROM t", "SELECT\n    a\n        /* b */\n        + c, d\nFROM t")]
    [InlineData(LayoutMode.Preserve, "SELECT\n/*+ b */\na, c\nFROM t", "SELECT\n    /*+ b */\n    a, c\nFROM t")]
    [InlineData(LayoutMode.Preserve, "SELECT a, /* b */\nc, d\nFROM t", "SELECT\n    a, /* b */\n    c,\n    d\nFROM t")]
    [InlineData(LayoutMode.Preserve, "SELECT a\n, b\n+ c\nFROM t", "SELECT\n    a,\n    b\n        + c\nFROM t")]
    [InlineData(LayoutMode.Preserve, "SELECT ,\nFROM t", "SELECT,\nFROM t")]
    [InlineData(LayoutMode.Never, "SELECT a,\nb\nFROM t", "SELECT a, b\nFROM t")]
    [InlineData(LayoutMode.Never, "SELECT a\n, b\nFROM t", "SELECT a, b\nFROM t")]
    [InlineData(LayoutMode.Never, "SELECT a, -- b\nc, d\nFROM t", "SELECT\n    a, -- b\n    c, d\nFROM t")]
    [InlineData(LayoutMode.Never, "SELECT a,\nb\n+ c\nFROM t", "SELECT\n    a, b\n        + c\nFROM t")]
    [InlineData(LayoutMode.Never, "SELECT (SELECT 1) AS a, b\nFROM t", "SELECT\n    (\n        SELECT 1\n    ) AS a,\n    b\nFROM t")]
    [InlineData(LayoutMode.Never, "SELECT a,\n/* b */\nc\nFROM t", "SELECT\n    a,\n    /* b */\n    c\nFROM t")]
    [InlineData(LayoutMode.Always, "SELECT a,\nFROM t", "SELECT a,\nFROM t")]
    [InlineData(LayoutMode.Always, "SELECT\n,\nFROM t", "SELECT,\nFROM t")]
    [InlineData(LayoutMode.Always, "SELECT ,a\nFROM t", "SELECT, a\nFROM t")]
    [InlineData(LayoutMode.Always, "SELECT ,a, b\nFROM t", "SELECT\n    , a,\n    b\nFROM t")]
    public void ListItemsAreBroken(LayoutMode mode, string source, string expected)
    {
        Assert.Equal(expected, Format(source, FormatterOptions.Default with { BreakListItems = mode }));
    }

    [Theory]
    [InlineData(LayoutMode.Preserve, "SELECT a\nFROM t\nWHERE b = 1 AND c = 2 OR d = 3", "SELECT a\nFROM t\nWHERE b = 1 AND c = 2 OR d = 3")]
    [InlineData(LayoutMode.Preserve, "SELECT a\nFROM t\nWHERE\nb = 1 AND c = 2", "SELECT a\nFROM t\nWHERE b = 1 AND c = 2")]
    [InlineData(LayoutMode.Preserve, "SELECT a\nFROM t\nWHERE b = 1 AND\nc = 2 OR d = 3", "SELECT a\nFROM t\nWHERE\n    b = 1\n    AND c = 2\n    OR d = 3")]
    [InlineData(LayoutMode.Preserve, "SELECT a\nFROM t\nWHERE b\n= 1 AND c = 2", "SELECT a\nFROM t\nWHERE\n    b\n        = 1 AND c = 2")]
    [InlineData(LayoutMode.Preserve, "SELECT a\nFROM t\nWHERE AND\nb = 1 OR c = 2", "SELECT a\nFROM t\nWHERE AND b = 1 OR c = 2")]
    [InlineData(LayoutMode.Preserve, "SELECT a\nFROM t\nWHERE b = 1\nAND c\n= 2", "SELECT a\nFROM t\nWHERE\n    b = 1\n    AND c\n        = 2")]
    [InlineData(LayoutMode.Never, "SELECT a\nFROM t\nWHERE b = 1\nAND c = 2", "SELECT a\nFROM t\nWHERE b = 1 AND c = 2")]
    [InlineData(LayoutMode.Never, "SELECT a\nFROM t\nWHERE b = 1 -- d\nAND c = 2 AND d = 3", "SELECT a\nFROM t\nWHERE\n    b = 1 -- d\n    AND c = 2 AND d = 3")]
    [InlineData(LayoutMode.Never, "SELECT a\nFROM t\nWHERE b IN (SELECT 1) AND c = 2", "SELECT a\nFROM t\nWHERE\n    b IN (\n        SELECT 1\n    )\n    AND c = 2")]
    [InlineData(LayoutMode.Never, "SELECT a\nFROM t\nWHERE b = 1\n/* c */\nAND d = 2", "SELECT a\nFROM t\nWHERE\n    b = 1\n    /* c */\n    AND d = 2")]
    [InlineData(LayoutMode.Always, "SELECT a\nFROM t\nWHERE NOT\nb = 1 AND NOT\nc = 1", "SELECT a\nFROM t\nWHERE\n    NOT b = 1\n    AND NOT c = 1")]
    [InlineData(LayoutMode.Always, "SELECT a\nFROM t\nWHERE b BETWEEN 1 AND 2 AND (c = 1 OR d = 2)", "SELECT a\nFROM t\nWHERE\n    b BETWEEN 1 AND 2\n    AND (c = 1 OR d = 2)")]
    [InlineData(LayoutMode.Always, "SELECT a\nFROM t\nWHERE b BETWEEN 1\nAND 2", "SELECT a\nFROM t\nWHERE b BETWEEN 1 AND 2")]
    [InlineData(LayoutMode.Always, "SELECT a\nFROM t\nWHERE b BETWEEN 1 OR c = 2 AND d = 3", "SELECT a\nFROM t\nWHERE\n    b BETWEEN 1\n    OR c = 2 AND d = 3")]
    [InlineData(LayoutMode.Always, "SELECT a\nFROM t\nWHERE b = 1 AND c = 2 OR -- d\nORDER BY a", "SELECT a\nFROM t\nWHERE\n    b = 1\n    AND c = 2 OR -- d\nORDER BY a")]
    [InlineData(LayoutMode.Always, "SELECT a\nFROM t\nWHERE AND b = 1", "SELECT a\nFROM t\nWHERE AND b = 1")]
    [InlineData(LayoutMode.Always, "SELECT a\nFROM t\nWHERE b = 1 OR\nORDER BY c", "SELECT a\nFROM t\nWHERE b = 1 OR\nORDER BY c")]
    [InlineData(LayoutMode.Always, "SELECT a\nFROM t\nWHERE AND b = 1 OR c = 2", "SELECT a\nFROM t\nWHERE\n    AND b = 1\n    OR c = 2")]
    public void ConditionsAreBroken(LayoutMode mode, string source, string expected)
    {
        Assert.Equal(expected, Format(source, FormatterOptions.Default with { BreakConditions = mode }));
    }

    [Theory]
    [InlineData(LayoutMode.Never, "SELECT a\nLIMIT\n1\nOFFSET\n2", "SELECT a\nLIMIT 1 OFFSET 2")]
    [InlineData(LayoutMode.Never, "SELECT a\nOFFSET 1 ROWS\nFETCH NEXT\n2 ROWS ONLY", "SELECT a\nOFFSET 1 ROWS FETCH NEXT 2 ROWS ONLY")]
    [InlineData(LayoutMode.Never, "SELECT a\nLIMIT 1 -- b\nOFFSET 2", "SELECT a\nLIMIT 1 -- b\nOFFSET 2")]
    [InlineData(LayoutMode.Never, "SELECT a\nLIMIT -- b\n1", "SELECT a\nLIMIT -- b\n    1")]
    [InlineData(LayoutMode.Never, "SELECT a\nLIMIT 1,\n2", "SELECT a\nLIMIT 1,\n    2")]
    [InlineData(LayoutMode.Never, "SELECT a\nLIMIT 1,\n(2)", "SELECT a\nLIMIT 1,\n    (2)")]
    [InlineData(LayoutMode.Never, "SELECT a\nLIMIT 1, /* b */\n(2)", "SELECT a\nLIMIT 1, /* b */\n    (2)")]
    [InlineData(LayoutMode.Always, "SELECT a\nLIMIT 1 OFFSET 2", "SELECT a\nLIMIT\n    1\nOFFSET\n    2")]
    [InlineData(LayoutMode.Always, "SELECT a\nLIMIT 1, 2", "SELECT a\nLIMIT\n    1, 2")]
    [InlineData(LayoutMode.Preserve, "SELECT a\nLIMIT\n1 OFFSET 2", "SELECT a\nLIMIT\n    1 OFFSET 2")]
    [InlineData(LayoutMode.Preserve, "SELECT a\nLIMIT 1\nOFFSET\n2", "SELECT a\nLIMIT 1\nOFFSET\n    2")]
    public void LimitsAreBroken(LayoutMode mode, string source, string expected)
    {
        Assert.Equal(expected, Format(source, FormatterOptions.Default with { BreakLimits = mode }));
    }

    [Theory]
    [InlineData("SELECT a, b\nFROM t", "SELECT\n    a\n    , b\nFROM t")]
    [InlineData("SELECT a, -- b\nc, /* d */ e\nFROM t", "SELECT\n    a, -- b\n    c\n    , /* d */ e\nFROM t")]
    [InlineData("SELECT a, /* b */\nc\nFROM t", "SELECT\n    a, /* b */\n    c\nFROM t")]
    [InlineData("SELECT a,\n-- b\nc\nFROM t", "SELECT\n    a,\n    -- b\n    c\nFROM t")]
    [InlineData("SELECT a, -- b\n-- c\nd\nFROM t", "SELECT\n    a, -- b\n    -- c\n    d\nFROM t")]
    [InlineData("SELECT a\n-- b\n,\n-- c\nd, e\nFROM t", "SELECT\n    a\n    -- b\n    ,\n    -- c\n    d\n    , e\nFROM t")]
    [InlineData("SELECT a -- b\n, c\nFROM t", "SELECT\n    a -- b\n    , c\nFROM t")]
    [InlineData("SELECT a, b,\nFROM t", "SELECT\n    a\n    , b,\nFROM t")]
    [InlineData("SELECT ,a, b\nFROM t", "SELECT\n    , a\n    , b\nFROM t")]
    [InlineData("SELECT ,,a, b\nFROM t", "SELECT\n    ,\n    , a\n    , b\nFROM t")]
    public void CommasLeadLines(string source, string expected)
    {
        Assert.Equal(expected, Format(source, FormatterOptions.Default with { CommaPosition = TokenPosition.Leading }));
    }

    [Theory]
    [InlineData("SELECT a -- b\n, c, d\nFROM t", "SELECT\n    a -- b\n    , c,\n    d\nFROM t")]
    [InlineData("SELECT a\n-- b\n, c\nFROM t", "SELECT\n    a\n    -- b\n    , c\nFROM t")]
    [InlineData("SELECT a /* b */\n, /* c */ d\nFROM t", "SELECT\n    a /* b */,\n    /* c */ d\nFROM t")]
    [InlineData("SELECT a\n/* b */ , c\nFROM t", "SELECT\n    a\n    /* b */, c\nFROM t")]
    public void CommasFollowItems(string source, string expected)
    {
        Assert.Equal(expected, Format(source, FormatterOptions.Default));
    }

    [Theory]
    [InlineData("SELECT a\nFROM t\nWHERE b = 1\nAND c = 2\nOR d = 3", "SELECT a\nFROM t\nWHERE\n    b = 1 AND\n    c = 2 OR\n    d = 3")]
    [InlineData("SELECT a\nFROM t\nWHERE b = 1 -- e\nAND c = 2 AND -- f\nd = 3", "SELECT a\nFROM t\nWHERE\n    b = 1 -- e\n    AND c = 2 AND -- f\n    d = 3")]
    [InlineData("SELECT a\nFROM t\nWHERE b = 1\n-- e\nAND c = 2", "SELECT a\nFROM t\nWHERE\n    b = 1\n    -- e\n    AND c = 2")]
    [InlineData("SELECT a\nFROM t\nWHERE b BETWEEN 1 AND 2 AND c = 3", "SELECT a\nFROM t\nWHERE\n    b BETWEEN 1 AND 2 AND\n    c = 3")]
    [InlineData("SELECT a\nFROM t\nWHERE b = 1 AND c = 2 AND\n;", "SELECT a\nFROM t\nWHERE\n    b = 1 AND\n    c = 2 AND;")]
    [InlineData("SELECT a\nFROM t\nWHERE b = c#\nAND d = 1", "SELECT a\nFROM t\nWHERE\n    b = c#\n    AND d = 1")]
    public void LogicalOperatorsFollowConditions(string source, string expected)
    {
        Assert.Equal(expected, Format(source, FormatterOptions.Default with { LogicalOperatorPosition = TokenPosition.Trailing }));
    }

    [Theory]
    [InlineData("SELECT a\nFROM t\nWHERE b = 1\nAND, c = 2", "SELECT a\nFROM t\nWHERE\n    b = 1 AND\n    , c = 2")]
    [InlineData("SELECT a\nFROM t\nWHERE b = 1 AND\n, c = 2", "SELECT a\nFROM t\nWHERE\n    b = 1 AND\n    , c = 2")]
    [InlineData("SELECT a\nFROM t\nWHERE b = 1 AND, c = 2", "SELECT a\nFROM t\nWHERE b = 1 AND, c = 2")]
    public void CommasFollowLogicalOperators(string source, string expected)
    {
        Assert.Equal(expected, Format(source, FormatterOptions.Default with { BreakConditions = LayoutMode.Preserve, LogicalOperatorPosition = TokenPosition.Trailing }));
    }

    [Theory]
    [InlineData("SELECT a\nAS b, c\nd\nFROM t", "SELECT\n    a AS b,\n    c\n        d\nFROM t")]
    [InlineData("SELECT a AS\nb\nFROM t", "SELECT\n    a AS\n        b\nFROM t")]
    [InlineData("SELECT COUNT\n(*), b\nFROM t", "SELECT\n    COUNT (*),\n    b\nFROM t")]
    [InlineData("SELECT a +\n(b)\nFROM t", "SELECT\n    a +\n        (b)\nFROM t")]
    [InlineData("SELECT a\n/* b */ + c\nFROM t", "SELECT\n    a\n        /* b */ + c\nFROM t")]
    [InlineData("SELECT a\nINTO @b,\n@c\nFROM t", "SELECT a\nINTO @b,\n    @c\nFROM t")]
    [InlineData("SELECT a\nFROM t\nWHERE b IN\n(1, 2)", "SELECT a\nFROM t\nWHERE b IN (1, 2)")]
    [InlineData("SELECT a\nFROM t\nWHERE b =\n(1)", "SELECT a\nFROM t\nWHERE\n    b =\n        (1)")]
    [InlineData("SELECT a\nFROM t\nWHERE b IS DISTINCT FROM\n(1)", "SELECT a\nFROM t\nWHERE\n    b IS DISTINCT FROM\n        (1)")]
    [InlineData("SELECT a\nFROM t\nu", "SELECT a\nFROM\n    t\n        u")]
    [InlineData("SELECT a\nAND b\nFROM t", "SELECT\n    a\n        AND b\nFROM t")]
    public void OtherBreaksAreKeptOneLevelDeeper(string source, string expected)
    {
        Assert.Equal(expected, Format(source, FormatterOptions.Default));
    }

    [Theory]
    [InlineData("SELECT -- a\nb, c\nFROM t", "SELECT -- a\n    b,\n    c\nFROM t")]
    [InlineData("SELECT /* a */\nb, c\nFROM t", "SELECT /* a */\n    b,\n    c\nFROM t")]
    [InlineData("SELECT /* a */ b\nFROM t", "SELECT /* a */ b\nFROM t")]
    [InlineData("SELECT\n-- a\nb\nFROM t", "SELECT\n    -- a\n    b\nFROM t")]
    [InlineData("SELECT a\nFROM t\nWHERE\n-- b\nc = 1", "SELECT a\nFROM t\nWHERE\n    -- b\n    c = 1")]
    [InlineData("SELECT a\nFROM t\nGROUP -- b\nBY c", "SELECT a\nFROM t\nGROUP -- b\n    BY c")]
    [InlineData("SELECT a\nFROM t\nGROUP\n-- b\nBY c", "SELECT a\nFROM t\nGROUP\n    -- b\n    BY c")]
    public void CommentsBehindClauseKeyword(string source, string expected)
    {
        Assert.Equal(expected, Format(source, FormatterOptions.Default));
    }

    [Theory]
    [InlineData("SELECT a\n-- b\nFROM t", "SELECT a\n-- b\nFROM t")]
    [InlineData("SELECT a\n  -- b\nFROM t", "SELECT a\n    -- b\nFROM t")]
    [InlineData("SELECT a\n  -- b\n  FROM t", "SELECT a\n-- b\nFROM t")]
    [InlineData("SELECT a\n\t-- b\n   FROM t", "SELECT a\n    -- b\nFROM t")]
    [InlineData("SELECT a\n   -- b\n\tFROM t", "SELECT a\n-- b\nFROM t")]
    [InlineData("SELECT a\n  -- b\n-- c\nFROM t", "SELECT a\n    -- b\n-- c\nFROM t")]
    [InlineData("SELECT a\n  /* b */ -- c\nFROM t", "SELECT a\n    /* b */ -- c\nFROM t")]
    [InlineData("SELECT a\nFROM t\n  -- b\n-- c", "SELECT a\nFROM t\n    -- b\n-- c")]
    [InlineData("  SELECT a\n  FROM t\n  -- b", "SELECT a\nFROM t\n-- b")]
    [InlineData("SELECT a\n  /* b */ FROM t", "SELECT a\n/* b */ FROM t")]
    [InlineData("SELECT a\n  /* b */ /* c */\nFROM t", "SELECT a\n    /* b */ /* c */\nFROM t")]
    [InlineData("SELECT a\n    -- b\n/* c */ FROM t", "SELECT a\n    -- b\n/* c */ FROM t")]
    [InlineData("SELECT a\n  -- b\n    /* c */ FROM t", "SELECT a\n-- b\n/* c */ FROM t")]
    [InlineData("/* a */ SELECT b\n    -- c", "/* a */ SELECT b\n    -- c")]
    [InlineData("    ;SELECT a\n      -- b", ";SELECT a\n    -- b")]
    [InlineData("SELECT a; SELECT b\n  -- c", "SELECT a;\nSELECT b\n    -- c")]
    [InlineData("SELECT\n/*+ a */\nFROM t", "SELECT\n/*+ a */\nFROM t")]
    [InlineData("SELECT\n  /*+ a */\nFROM t", "SELECT\n    /*+ a */\nFROM t")]
    [InlineData("SELECT\n  /*+ a */", "SELECT\n    /*+ a */")]
    public void CommentsBeforeClauseKeepRelation(string source, string expected)
    {
        Assert.Equal(expected, Format(source, FormatterOptions.Default));
    }

    [Theory]
    [InlineData("SELECT a,\n-- b\nc\nFROM t", "SELECT\n    a,\n    -- b\n    c\nFROM t")]
    [InlineData("SELECT a\n-- b\n+ c\nFROM t", "SELECT\n    a\n        -- b\n        + c\nFROM t")]
    [InlineData("SELECT a -- b\n+ c\nFROM t", "SELECT\n    a -- b\n        + c\nFROM t")]
    [InlineData("SELECT a\nFROM t\nWHERE b = 1\n-- c\nAND d = 2", "SELECT a\nFROM t\nWHERE\n    b = 1\n    -- c\n    AND d = 2")]
    [InlineData("SELECT a\nFROM t\nWHERE b = 1 AND\n-- c\nd = 2", "SELECT a\nFROM t\nWHERE\n    b = 1\n    AND\n        -- c\n        d = 2")]
    [InlineData("SELECT a\nFROM t\nWHERE b\n-- c\n= 1", "SELECT a\nFROM t\nWHERE\n    b\n        -- c\n        = 1")]
    [InlineData("SELECT a\n-- b\n, c\n-- d\n+ e\nFROM t", "SELECT\n    a\n    -- b\n    , c\n        -- d\n        + e\nFROM t")]
    [InlineData("SELECT a\nFROM t\nWHERE b = 1\n-- c\nAND d\n-- e\n= 2", "SELECT a\nFROM t\nWHERE\n    b = 1\n    -- c\n    AND d\n        -- e\n        = 2")]
    [InlineData("SELECT a\nLIMIT 1,\n-- b\n2", "SELECT a\nLIMIT 1,\n    -- b\n    2")]
    public void CommentsTakeLevelOfNextToken(string source, string expected)
    {
        Assert.Equal(expected, Format(source, FormatterOptions.Default));
    }

    [Theory]
    [InlineData("SELECT a\nFROM t\nWHERE ", "(b = 1 AND ", "c = 2 -- d\n", ")")]
    [InlineData("SELECT a\nFROM t\nWHERE b = ", "(SELECT c, d FROM u WHERE e = 1 AND f = ", "2", ")")]
    [InlineData("SELECT a\nFROM t JOIN u ON ", "(b = 1 AND ", "c = 2 -- d\n", ")")]
    [InlineData("SELECT a\nFROM t JOIN u ON b = ", "(SELECT c, d FROM t JOIN u ON e = 1 AND f = ", "2", ")")]
    [InlineData("SELECT a\nFROM t JOIN ", "(SELECT b, c FROM t JOIN ", "u ON d = 1", ") v ON b = 1 AND c = 2")]
    [InlineData("SELECT a\nFROM ", "(t JOIN ", "u -- b\n", " ON b = 1 AND c = 2)")]
    [InlineData("SELECT a,\n", "(SELECT b, ", "1", ")")]
    [InlineData("SELECT a,\n", "f(b, ", "1 -- c\n", ")")]
    [InlineData("SELECT a,\n", "CASE WHEN b = 1 THEN ", "2", " ELSE 3 END")]
    [InlineData("SELECT a,\n", "SUM(b) OVER (PARTITION BY ", "c -- d\n", " ORDER BY e)")]
    public void DeepestStatementsAreFormatted(string start, string open, string middle, string close)
    {
        var source = start + String.Concat(Enumerable.Repeat(open, NestingReader.MaxDepth)) + middle + String.Concat(Enumerable.Repeat(close, NestingReader.MaxDepth));
        var options = FormatterOptions.Default with { MaxLineLength = null };

        Assert.NotEqual(source, Format(source, options));
        Assert.NotEqual(source, Format(source, options with { BreakBeforeSubqueries = LayoutMode.Always, BreakBeforeCase = LayoutMode.Always, JoinOnPosition = TokenPosition.Trailing }));
    }

    private static string Format(string source, FormatterOptions options) => FormattingSource.Format(source, options);
}
