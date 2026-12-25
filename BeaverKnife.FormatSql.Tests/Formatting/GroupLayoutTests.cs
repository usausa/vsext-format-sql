namespace BeaverKnife.FormatSql.Core.Formatting;

using BeaverKnife.FormatSql.Core.Options;

public sealed class GroupLayoutTests
{
    [Theory]
    [InlineData(LayoutMode.Always, "SELECT a\nFROM t\nWHERE b = (SELECT 1)", "SELECT a\nFROM t\nWHERE b = (\n    SELECT 1\n)")]
    [InlineData(LayoutMode.Always, "SELECT a\nFROM t\nWHERE b IN (SELECT c, d FROM u WHERE e = 1 AND f = 2)", "SELECT a\nFROM t\nWHERE b IN (\n    SELECT\n        c,\n        d\n    FROM u\n    WHERE\n        e = 1\n        AND f = 2\n)")]
    [InlineData(LayoutMode.Always, "SELECT (SELECT 1), a\nFROM (SELECT b FROM u) t", "SELECT\n    (\n        SELECT 1\n    ),\n    a\nFROM (\n    SELECT b\n    FROM u\n) t")]
    [InlineData(LayoutMode.Always, "SELECT a\nFROM ((SELECT 1)) t", "SELECT a\nFROM (\n    (\n        SELECT 1\n    )\n) t")]
    [InlineData(LayoutMode.Always, "SELECT f((SELECT 1), 2)\nFROM t", "SELECT f(\n    (\n        SELECT 1\n    ),\n    2\n)\nFROM t")]
    [InlineData(LayoutMode.Always, "SELECT a FROM (SELECT b FROM t) u", "SELECT a FROM (SELECT b FROM t) u")]
    [InlineData(LayoutMode.Never, "SELECT a\nFROM t\nWHERE b IN (\nSELECT c\nFROM u\n)", "SELECT a\nFROM t\nWHERE b IN (SELECT c FROM u)")]
    [InlineData(LayoutMode.Never, "SELECT a\nFROM t\nWHERE b IN (SELECT c FROM u WHERE d = CASE WHEN e = 1 THEN 2 END)", "SELECT a\nFROM t\nWHERE b IN (\n    SELECT c\n    FROM u\n    WHERE\n        d = CASE\n            WHEN e = 1 THEN 2\n        END\n)")]
    [InlineData(LayoutMode.Never, "SELECT a\nFROM t\nWHERE b IN (SELECT c -- d\nFROM u)", "SELECT a\nFROM t\nWHERE b IN (\n    SELECT c -- d\n    FROM u\n)")]
    [InlineData(LayoutMode.Never, "SELECT a\nFROM (\nSELECT 1) t", "SELECT a\nFROM (SELECT 1) t")]
    [InlineData(LayoutMode.Multiline, "SELECT a\nFROM t\nWHERE b IN (\nSELECT c FROM u WHERE d = 1 AND e = 2)", "SELECT a\nFROM t\nWHERE b IN (SELECT c FROM u WHERE d = 1 AND e = 2)")]
    [InlineData(LayoutMode.Multiline, "SELECT a\nFROM t\nWHERE b IN (SELECT c FROM u ORDER BY d)", "SELECT a\nFROM t\nWHERE b IN (\n    SELECT c\n    FROM u\n    ORDER BY d\n)")]
    [InlineData(LayoutMode.Multiline, "SELECT a\nFROM t\nWHERE b IN (SELECT c FROM u JOIN v ON d = 1)", "SELECT a\nFROM t\nWHERE b IN (\n    SELECT c\n    FROM u\n    JOIN v ON d = 1\n)")]
    [InlineData(LayoutMode.Multiline, "SELECT a\nFROM t\nWHERE b IN (SELECT c FROM u WHERE d = (SELECT 1 LIMIT 1))", "SELECT a\nFROM t\nWHERE b IN (\n    SELECT c\n    FROM u\n    WHERE d = (\n        SELECT 1\n        LIMIT 1\n    )\n)")]
    [InlineData(LayoutMode.Multiline, "SELECT a\nFROM (SELECT 1) t, (SELECT 2) u, LATERAL (SELECT 3) v", "SELECT a\nFROM\n    (\n        SELECT 1\n    ) t,\n    (\n        SELECT 2\n    ) u,\n    LATERAL (\n        SELECT 3\n    ) v")]
    [InlineData(LayoutMode.Multiline, "SELECT a\nFROM t\nJOIN (SELECT 1) u ON b = 1\nCROSS APPLY (SELECT 2) v", "SELECT a\nFROM t\nJOIN (SELECT 1) u ON b = 1\nCROSS APPLY (SELECT 2) v")]
    [InlineData(LayoutMode.Multiline, "DELETE FROM t\nUSING u, (SELECT 1) v\nWHERE b = 1", "DELETE FROM t\nUSING\n    u,\n    (\n        SELECT 1\n    ) v\nWHERE b = 1")]
    [InlineData(LayoutMode.Multiline, "SELECT a\nFROM t\nWHERE b = ALL (SELECT 1) AND c IS DISTINCT FROM (SELECT 2)", "SELECT a\nFROM t\nWHERE\n    b = ALL (SELECT 1)\n    AND c IS DISTINCT FROM (SELECT 2)")]
    [InlineData(LayoutMode.Multiline, "SELECT ( /* c */\n(SELECT a x, b) ORDER BY a)\nFROM t", "SELECT (/* c */\n    (\n        SELECT\n            a x,\n            b\n    )\n    ORDER BY a\n)\nFROM t")]
    [InlineData(LayoutMode.Preserve, "SELECT a\nFROM t\nWHERE b IN (SELECT 1) AND c IN (\nSELECT 2)", "SELECT a\nFROM t\nWHERE\n    b IN (SELECT 1)\n    AND c IN (\n        SELECT 2\n    )")]
    [InlineData(LayoutMode.Preserve, "SELECT a\nFROM t\nWHERE b IN (SELECT 1 FROM u WHERE c = f(\n2))", "SELECT a\nFROM t\nWHERE b IN (\n    SELECT 1\n    FROM u\n    WHERE c = f(2)\n)")]
    [InlineData(LayoutMode.Preserve, "SELECT a\nFROM (SELECT 1\n) t", "SELECT a\nFROM (\n    SELECT 1\n) t")]
    public void SubqueriesAreBroken(LayoutMode mode, string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default with { BreakSubqueries = mode }));
    }

    [Theory]
    [InlineData(LayoutMode.Never, "SELECT a\nFROM t\nWHERE b IN\n(SELECT 1)\nAND EXISTS\n(SELECT 2)", "SELECT a\nFROM t\nWHERE\n    b IN (\n        SELECT 1\n    )\n    AND EXISTS (\n        SELECT 2\n    )")]
    [InlineData(LayoutMode.Always, "SELECT a\nFROM t\nWHERE b IN (SELECT 1) AND c = (SELECT 2)", "SELECT a\nFROM t\nWHERE\n    b IN\n        (\n            SELECT 1\n        )\n    AND c =\n        (\n            SELECT 2\n        )")]
    [InlineData(LayoutMode.Always, "SELECT a\nFROM t\nWHERE EXISTS (SELECT 1)", "SELECT a\nFROM t\nWHERE\n    EXISTS\n        (\n            SELECT 1\n        )")]
    [InlineData(LayoutMode.Always, "SELECT a\nFROM t\nWHERE b = ANY (SELECT 1) AND c > ALL (SELECT 2) AND d < SOME (SELECT 3)", "SELECT a\nFROM t\nWHERE\n    b = ANY\n        (\n            SELECT 1\n        )\n    AND c > ALL\n        (\n            SELECT 2\n        )\n    AND d < SOME\n        (\n            SELECT 3\n        )")]
    [InlineData(LayoutMode.Always, "SELECT a\nFROM t\nWHERE b BETWEEN (SELECT 1) AND (SELECT 2)", "SELECT a\nFROM t\nWHERE\n    b BETWEEN\n        (\n            SELECT 1\n        ) AND\n            (\n                SELECT 2\n            )")]
    [InlineData(LayoutMode.Always, "SELECT a\nFROM t\nWHERE b LIKE (SELECT 1) OR (SELECT 2) IS NULL", "SELECT a\nFROM t\nWHERE\n    b LIKE\n        (\n            SELECT 1\n        )\n    OR (\n        SELECT 2\n    ) IS NULL")]
    [InlineData(LayoutMode.Always, "SELECT a\nFROM (SELECT 1) t, (SELECT 2) u, LATERAL (SELECT 3) v", "SELECT a\nFROM\n    (\n        SELECT 1\n    ) t,\n    (\n        SELECT 2\n    ) u,\n    LATERAL\n        (\n            SELECT 3\n        ) v")]
    [InlineData(LayoutMode.Always, "SELECT a\nFROM t\nJOIN (SELECT 1) u ON b = 1\nCROSS APPLY (SELECT 2) v", "SELECT a\nFROM t\nJOIN\n    (\n        SELECT 1\n    ) u ON b = 1\nCROSS APPLY\n    (\n        SELECT 2\n    ) v")]
    [InlineData(LayoutMode.Always, "SELECT (SELECT 1), f((SELECT 2)), b + (SELECT 3)\nFROM t", "SELECT\n    (\n        SELECT 1\n    ),\n    f(\n        (\n            SELECT 2\n        )\n    ),\n    b +\n        (\n            SELECT 3\n        )\nFROM t")]
    [InlineData(LayoutMode.Always, "SELECT a\nFROM (t)\nWHERE b IN (1)", "SELECT a\nFROM (t)\nWHERE b IN (1)")]
    [InlineData(LayoutMode.Always, "SELECT a\nFROM t\nWHERE b ILIKE (SELECT 1) AND c GLOB (SELECT 2) AND d REGEXP (SELECT 3) AND e RLIKE (SELECT 4) AND f SIMILAR TO (SELECT 5) AND g IS DISTINCT FROM (SELECT 6)", "SELECT a\nFROM t\nWHERE\n    b ILIKE\n        (\n            SELECT 1\n        )\n    AND c GLOB\n        (\n            SELECT 2\n        )\n    AND d REGEXP\n        (\n            SELECT 3\n        )\n    AND e RLIKE\n        (\n            SELECT 4\n        )\n    AND f SIMILAR TO\n        (\n            SELECT 5\n        )\n    AND g IS DISTINCT FROM\n        (\n            SELECT 6\n        )")]
    [InlineData(LayoutMode.Always, "SELECT a\nFROM TABLE(SELECT 1) t\nJOIN f (SELECT 2) u ON b = 1", "SELECT a\nFROM TABLE(\n    SELECT 1\n) t\nJOIN f (\n    SELECT 2\n) u ON b = 1")]
    [InlineData(LayoutMode.Always, "SELECT a BETWEEN b\nFROM t\nWHERE c AND (SELECT 1)", "SELECT a BETWEEN b\nFROM t\nWHERE\n    c\n    AND (\n        SELECT 1\n    )")]
    [InlineData(LayoutMode.Always, "SELECT SUM(a) OVER (PARTITION BY b ORDER BY c + (SELECT 1))\nFROM t", "SELECT SUM(a) OVER (\n    PARTITION BY b\n    ORDER BY c +\n        (\n            SELECT 1\n        )\n)\nFROM t")]
    [InlineData(LayoutMode.Preserve, "SELECT a\nFROM t\nWHERE b IN\n(SELECT 1) AND c IN (SELECT 2)", "SELECT a\nFROM t\nWHERE\n    b IN\n        (\n            SELECT 1\n        )\n    AND c IN (\n        SELECT 2\n    )")]
    [InlineData(LayoutMode.Preserve, "SELECT a\nFROM\n(SELECT 1) t", "SELECT a\nFROM\n    (\n        SELECT 1\n    ) t")]
    public void SubqueriesMoveBelowPreviousWord(LayoutMode mode, string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default with { BreakBeforeSubqueries = mode }));
    }

    [Theory]
    [InlineData("SELECT a\nFROM t, (SELECT 1) u", "SELECT a\nFROM t, (\n    SELECT 1\n) u")]
    public void TablesBehindCommaStayOnLine(string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default with { BreakBeforeSubqueries = LayoutMode.Always, BreakListItems = LayoutMode.Preserve }));
    }

    [Theory]
    [InlineData(LayoutMode.Always, "SELECT a\nFROM (SELECT 1) t\nWHERE (SELECT 2) = 1", "SELECT\n    a\nFROM\n    (\n        SELECT\n            1\n    ) t\nWHERE\n    (\n        SELECT\n            2\n    ) = 1")]
    [InlineData(LayoutMode.Never, "SELECT a\nFROM (SELECT 1) t\nWHERE (SELECT 2) = 1", "SELECT a\nFROM\n    (\n        SELECT 1\n    ) t\nWHERE (\n    SELECT 2\n) = 1")]
    [InlineData(LayoutMode.Multiline, "SELECT a\nFROM (SELECT 1) t\nWHERE (SELECT 2) = 1", "SELECT a\nFROM\n    (\n        SELECT 1\n    ) t\nWHERE (\n    SELECT 2\n) = 1")]
    [InlineData(LayoutMode.Preserve, "SELECT a\nFROM (SELECT 1) t\nWHERE (SELECT 2) = 1", "SELECT a\nFROM\n    (\n        SELECT 1\n    ) t\nWHERE (\n    SELECT 2\n) = 1")]
    public void FirstTableFollowsClause(LayoutMode mode, string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default with { BreakBeforeSubqueries = LayoutMode.Always, BreakClauseBodies = mode }));
    }

    [Theory]
    [InlineData(LayoutMode.Never, "SELECT f(\na,\nb\n), (\nc)\nFROM t", "SELECT\n    f(a, b),\n    (c)\nFROM t")]
    [InlineData(LayoutMode.Never, "SELECT a\nFROM t\nWHERE b IN (\n1,\n2\n) AND (\nc = 1\nOR d = 2)", "SELECT a\nFROM t\nWHERE\n    b IN (1, 2)\n    AND (c = 1 OR d = 2)")]
    [InlineData(LayoutMode.Never, "SELECT f(a, CASE WHEN b = 1 THEN 2 END)\nFROM t", "SELECT f(\n    a,\n    CASE\n        WHEN b = 1 THEN 2\n    END\n)\nFROM t")]
    [InlineData(LayoutMode.Never, "SELECT f(CASE WHEN a = 1 THEN 2 END, g(b))\nFROM t", "SELECT f(\n    CASE\n        WHEN a = 1 THEN 2\n    END,\n    g(b)\n)\nFROM t")]
    [InlineData(LayoutMode.Never, "SELECT f(a, -- b\nc)\nFROM t", "SELECT f(\n    a, -- b\n    c\n)\nFROM t")]
    [InlineData(LayoutMode.Never, "SELECT f(a\n/* b */\n, c)\nFROM t", "SELECT f(\n    a\n    /* b */\n    , c\n)\nFROM t")]
    [InlineData(LayoutMode.Never, "SELECT a\nFROM t\nWHERE (b = 1 AND (c = 2 OR d = (SELECT 3)))", "SELECT a\nFROM t\nWHERE (\n    b = 1\n    AND (\n        c = 2\n        OR d = (\n            SELECT 3\n        )\n    )\n)")]
    [InlineData(LayoutMode.Preserve, "SELECT f(\na, b), g(c, d)\nFROM t", "SELECT\n    f(\n        a,\n        b\n    ),\n    g(c, d)\nFROM t")]
    [InlineData(LayoutMode.Preserve, "SELECT f(\na, g(b))\nFROM t", "SELECT f(\n    a,\n    g(b)\n)\nFROM t")]
    [InlineData(LayoutMode.Preserve, "SELECT f(a,\nb), g(h(c,\nd))\nFROM t", "SELECT\n    f(\n        a,\n        b\n    ),\n    g(\n        h(\n            c,\n            d\n        )\n    )\nFROM t")]
    [InlineData(LayoutMode.Preserve, "SELECT a\nFROM t\nWHERE (b = 1\nOR c = 2) AND (d = 1 OR e = 2)", "SELECT a\nFROM t\nWHERE\n    (\n        b = 1\n        OR c = 2\n    )\n    AND (d = 1 OR e = 2)")]
    [InlineData(LayoutMode.Preserve, "SELECT a\nFROM t\nWHERE b IN (1,\n2, 3)", "SELECT a\nFROM t\nWHERE b IN (\n    1,\n    2,\n    3\n)")]
    [InlineData(LayoutMode.Preserve, "SELECT COUNT(\n*\n), f(\n)\nFROM t", "SELECT\n    COUNT(\n        *\n    ),\n    f(\n    )\nFROM t")]
    [InlineData(LayoutMode.Preserve, "SELECT a\nFROM t\nWHERE (\nb = 1\n)", "SELECT a\nFROM t\nWHERE (\n    b = 1\n)")]
    [InlineData(LayoutMode.Preserve, "SELECT a\nFROM (\nt\n)", "SELECT a\nFROM (\n    t\n)")]
    [InlineData(LayoutMode.Preserve, "SELECT a + (\nb * c)\nFROM t", "SELECT a + (\n    b * c\n)\nFROM t")]
    [InlineData(LayoutMode.Preserve, "SELECT CAST(\na AS int), EXTRACT(\nyear FROM b)\nFROM t", "SELECT\n    CAST(\n        a AS int\n    ),\n    EXTRACT(\n        year FROM b\n    )\nFROM t")]
    [InlineData(LayoutMode.Preserve, "SELECT f(\na, /* b */  /* c */   )\nFROM t", "SELECT f(\n    a, /* b */ /* c */\n)\nFROM t")]
    [InlineData(LayoutMode.Preserve, "SELECT f(a,;\nb)\nFROM t", "SELECT f(\n    a,\n    ;\n        b\n)\nFROM t")]
    public void ParenthesesAreBroken(LayoutMode mode, string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default with { BreakParentheses = mode }));
    }

    [Theory]
    [InlineData(LayoutMode.Always, "SELECT CASE WHEN a = 1 THEN 2 WHEN a = 2 AND b = 3 THEN 4 ELSE 5 END AS c\nFROM t", "SELECT\n    CASE\n        WHEN a = 1 THEN 2\n        WHEN a = 2 AND b = 3 THEN 4\n        ELSE 5\n    END AS c\nFROM t")]
    [InlineData(LayoutMode.Always, "SELECT CASE a WHEN 1 THEN 2 END, b\nFROM t", "SELECT\n    CASE a\n        WHEN 1 THEN 2\n    END,\n    b\nFROM t")]
    [InlineData(LayoutMode.Always, "SELECT CASE WHEN a = 1 THEN CASE WHEN b = 1 THEN 2 END ELSE 3 END\nFROM t", "SELECT\n    CASE\n        WHEN a = 1 THEN CASE\n            WHEN b = 1 THEN 2\n        END\n        ELSE 3\n    END\nFROM t")]
    [InlineData(LayoutMode.Always, "SELECT a FROM t ORDER BY CASE WHEN b = 1 THEN 0 END", "SELECT a FROM t ORDER BY CASE WHEN b = 1 THEN 0 END")]
    [InlineData(LayoutMode.Always, "SELECT CASE END\nFROM t", "SELECT CASE END\nFROM t")]
    [InlineData(LayoutMode.Never, "SELECT CASE\nWHEN a = 1 THEN 2\nELSE 3\nEND\nFROM t", "SELECT CASE WHEN a = 1 THEN 2 ELSE 3 END\nFROM t")]
    [InlineData(LayoutMode.Never, "SELECT CASE WHEN a = 1 THEN 2 -- b\nELSE 3 END\nFROM t", "SELECT\n    CASE\n        WHEN a = 1 THEN 2 -- b\n        ELSE 3\n    END\nFROM t")]
    [InlineData(LayoutMode.Never, "SELECT CASE WHEN a IN (SELECT 1) THEN 2 END\nFROM t", "SELECT\n    CASE\n        WHEN a IN (\n            SELECT 1\n        ) THEN 2\n    END\nFROM t")]
    [InlineData(LayoutMode.Multiline, "SELECT CASE\nWHEN a = 1 THEN 2 END, CASE WHEN b = 1 THEN 2 WHEN c = 1 THEN 3 END\nFROM t", "SELECT\n    CASE WHEN a = 1 THEN 2 END,\n    CASE\n        WHEN b = 1 THEN 2\n        WHEN c = 1 THEN 3\n    END\nFROM t")]
    [InlineData(LayoutMode.Multiline, "SELECT CASE WHEN a = 1 THEN CASE WHEN b = 1 THEN 2 WHEN c = 1 THEN 3 END END\nFROM t", "SELECT\n    CASE\n        WHEN a = 1 THEN CASE\n            WHEN b = 1 THEN 2\n            WHEN c = 1 THEN 3\n        END\n    END\nFROM t")]
    [InlineData(LayoutMode.Preserve, "SELECT CASE WHEN a = 1 THEN 2 END, CASE\nWHEN b = 1 THEN 2 END\nFROM t", "SELECT\n    CASE WHEN a = 1 THEN 2 END,\n    CASE\n        WHEN b = 1 THEN 2\n    END\nFROM t")]
    [InlineData(LayoutMode.Preserve, "SELECT CASE WHEN a = 1 THEN f(\n2) END\nFROM t", "SELECT\n    CASE\n        WHEN a = 1 THEN f(2)\n    END\nFROM t")]
    public void CaseIsBroken(LayoutMode mode, string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default with { BreakCase = mode }));
    }

    [Theory]
    [InlineData(LayoutMode.Never, "SELECT a\nFROM t\nWHERE b =\nCASE WHEN c = 1 THEN 2 END", "SELECT a\nFROM t\nWHERE\n    b = CASE\n        WHEN c = 1 THEN 2\n    END")]
    [InlineData(LayoutMode.Always, "SELECT a\nFROM t\nWHERE b = CASE WHEN c = 1 THEN 2 END AND d IN (CASE WHEN e = 1 THEN 2 END)", "SELECT a\nFROM t\nWHERE\n    b =\n        CASE\n            WHEN c = 1 THEN 2\n        END\n    AND d IN (\n        CASE\n            WHEN e = 1 THEN 2\n        END\n    )")]
    [InlineData(LayoutMode.Always, "SELECT CASE WHEN a = 1 THEN CASE WHEN b = 1 THEN 2 END ELSE CASE WHEN c = 1 THEN 2 END END\nFROM t", "SELECT\n    CASE\n        WHEN a = 1 THEN\n            CASE\n                WHEN b = 1 THEN 2\n            END\n        ELSE\n            CASE\n                WHEN c = 1 THEN 2\n            END\n    END\nFROM t")]
    [InlineData(LayoutMode.Always, "UPDATE t\nSET a = CASE WHEN b = 1 THEN 2 END", "UPDATE t\nSET\n    a =\n        CASE\n            WHEN b = 1 THEN 2\n        END")]
    [InlineData(LayoutMode.Always, "SELECT SUM(a) OVER (PARTITION BY b ORDER BY c + CASE WHEN d = 1 THEN 2 END)\nFROM t", "SELECT SUM(a) OVER (\n    PARTITION BY b\n    ORDER BY c +\n        CASE\n            WHEN d = 1 THEN 2\n        END\n)\nFROM t")]
    [InlineData(LayoutMode.Preserve, "SELECT a\nFROM t\nWHERE b =\nCASE WHEN c = 1 THEN 2 END AND d = CASE WHEN e = 1 THEN 2 END", "SELECT a\nFROM t\nWHERE\n    b =\n        CASE\n            WHEN c = 1 THEN 2\n        END\n    AND d = CASE\n        WHEN e = 1 THEN 2\n    END")]
    public void CaseMovesBelowPreviousWord(LayoutMode mode, string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default with { BreakBeforeCase = mode }));
    }

    [Theory]
    [InlineData(LayoutMode.Never, LayoutMode.Preserve, "SELECT a\nFROM t\nWHERE b =\nCASE WHEN c = 1 THEN 2 END AND d IN\n(SELECT 1) AND e IN (SELECT 2)", "SELECT a\nFROM t\nWHERE\n    b =\n        CASE WHEN c = 1 THEN 2 END\n    AND d IN\n        (SELECT 1)\n    AND e IN (SELECT 2)")]
    [InlineData(LayoutMode.Never, LayoutMode.Always, "SELECT a\nFROM t\nWHERE b =\nCASE WHEN c = 1 THEN 2 END AND d IN\n(SELECT 1)", "SELECT a\nFROM t\nWHERE\n    b = CASE WHEN c = 1 THEN 2 END\n    AND d IN (SELECT 1)")]
    public void OneLineGroupsFollowInput(LayoutMode mode, LayoutMode before, string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default with { BreakCase = mode, BreakSubqueries = mode, BreakBeforeCase = before, BreakBeforeSubqueries = before }));
    }

    [Theory]
    [InlineData("SELECT a\nFROM TABLE(SELECT 1) t, u, (SELECT 2) v", "SELECT a\nFROM\n    TABLE(\n        SELECT 1\n    ) t,\n    u,\n    (\n        SELECT 2\n        ) v")]
    [InlineData("SELECT a\nFROM (SELECT 1) t\nJOIN (SELECT 2) u ON b = 1\nOUTER APPLY (SELECT 3) v", "SELECT a\nFROM (\n    SELECT 1\n    ) t\nJOIN (\n    SELECT 2\n    ) u ON b = 1\nOUTER APPLY (\n    SELECT 3\n    ) v")]
    [InlineData("SELECT a\nFROM t, (SELECT 1) u, LATERAL (SELECT 2) v", "SELECT a\nFROM\n    t,\n    (\n        SELECT 1\n        ) u,\n    LATERAL (\n        SELECT 2\n        ) v")]
    [InlineData("SELECT a\nFROM t\nWHERE b IN (SELECT 1)", "SELECT a\nFROM t\nWHERE b IN (\n    SELECT 1\n)")]
    [InlineData("DELETE FROM t\nUSING (SELECT 1) u\nWHERE b = 1", "DELETE FROM t\nUSING (\n    SELECT 1\n    ) u\nWHERE b = 1")]
    [InlineData("SELECT f((SELECT 1))\nFROM (t JOIN (SELECT 2) u ON b = 1)", "SELECT f(\n    (\n        SELECT 1\n    )\n)\nFROM (\n    t\n    JOIN (\n        SELECT 2\n        ) u ON b = 1\n)")]
    public void DerivedTableIsClosedInside(string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default with { DerivedTableClosePosition = ClosePosition.Inner }));
    }

    [Theory]
    [InlineData("SELECT\na, f(b, (SELECT c, d FROM u WHERE e = 1 OR g = 2)) AS h\nFROM t", "SELECT\n    a,\n    f(\n        b,\n        (\n            SELECT\n                c,\n                d\n            FROM u\n            WHERE\n                e = 1\n                OR g = 2\n        )\n    ) AS h\nFROM t")]
    [InlineData("SELECT a\nFROM t\nWHERE b = 1 AND NOT EXISTS (SELECT 1 FROM u WHERE c IN (SELECT 2 FROM v WHERE d = 3 AND e = 4))", "SELECT a\nFROM t\nWHERE\n    b = 1\n    AND NOT EXISTS (\n        SELECT 1\n        FROM u\n        WHERE c IN (\n            SELECT 2\n            FROM v\n            WHERE\n                d = 3\n                AND e = 4\n        )\n    )")]
    [InlineData("SELECT a\n+ CASE WHEN b = 1 THEN 2 END\nFROM t", "SELECT\n    a\n        + CASE\n            WHEN b = 1 THEN 2\n        END\nFROM t")]
    [InlineData("UPDATE t\nSET a = (SELECT b FROM u), c = 1\nWHERE d IN (SELECT 1)", "UPDATE t\nSET\n    a = (\n        SELECT b\n        FROM u\n    ),\n    c = 1\nWHERE d IN (\n    SELECT 1\n)")]
    [InlineData("SELECT a\nFROM t\nLIMIT (SELECT 1) OFFSET (SELECT 2)", "SELECT a\nFROM t\nLIMIT (\n    SELECT 1\n) OFFSET (\n    SELECT 2\n)")]
    [InlineData("SELECT a\nFROM t\nWHERE b = (SELECT 1) + (SELECT 2) AND c = 1", "SELECT a\nFROM t\nWHERE\n    b = (\n        SELECT 1\n    ) + (\n        SELECT 2\n    )\n    AND c = 1")]
    public void NestedLinesTakeLevelOfTheirLine(string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default));
    }

    [Theory]
    [InlineData("SELECT a\nFROM t\nWHERE b IN ( -- c\nSELECT 1)", "SELECT a\nFROM t\nWHERE b IN ( -- c\n    SELECT 1\n)")]
    [InlineData("SELECT a\nFROM t\nWHERE b IN ( /* c */\nSELECT 1)", "SELECT a\nFROM t\nWHERE b IN (/* c */\n    SELECT 1\n)")]
    [InlineData("SELECT a\nFROM t\nWHERE b IN (\n-- c\nSELECT 1)", "SELECT a\nFROM t\nWHERE b IN (\n    -- c\n    SELECT 1\n)")]
    [InlineData("SELECT a\nFROM t\nWHERE b IN (SELECT 1 -- c\n)", "SELECT a\nFROM t\nWHERE b IN (\n    SELECT 1 -- c\n)")]
    [InlineData("SELECT a\nFROM t\nWHERE b IN (SELECT 1\n-- c\n)", "SELECT a\nFROM t\nWHERE b IN (\n    SELECT 1\n    -- c\n)")]
    [InlineData("SELECT a\nFROM t\nWHERE b IN (\n    SELECT 1\n        -- c\n)", "SELECT a\nFROM t\nWHERE b IN (\n    SELECT 1\n        -- c\n)")]
    [InlineData("SELECT a\nFROM t\nWHERE b IN (SELECT 1) -- c\nAND d = 1", "SELECT a\nFROM t\nWHERE\n    b IN (\n        SELECT 1\n    ) -- c\n    AND d = 1")]
    [InlineData("SELECT a\nFROM t\nWHERE b IN (1, -- c\n2)", "SELECT a\nFROM t\nWHERE b IN (\n    1, -- c\n    2\n)")]
    [InlineData("SELECT a\nFROM t\nWHERE b IN (1\n-- c\n)", "SELECT a\nFROM t\nWHERE b IN (\n    1\n    -- c\n)")]
    [InlineData("SELECT f( -- a\nb, c), d\nFROM t", "SELECT\n    f( -- a\n        b,\n        c\n    ),\n    d\nFROM t")]
    [InlineData("SELECT f(a) -- b\nFROM t", "SELECT f(a) -- b\nFROM t")]
    [InlineData("SELECT f(\n-- a\n)\nFROM t", "SELECT f(\n    -- a\n)\nFROM t")]
    [InlineData("SELECT f( -- a\n)\nFROM t", "SELECT f( -- a\n)\nFROM t")]
    [InlineData("SELECT a\nFROM t\nWHERE (b = 1 -- c\nAND d = 2\n-- e\nAND f = 3)", "SELECT a\nFROM t\nWHERE (\n    b = 1 -- c\n    AND d = 2\n    -- e\n    AND f = 3\n)")]
    public void CommentsAreKeptInGroups(string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default));
    }

    [Theory]
    [InlineData("SELECT CASE -- a\nWHEN b = 1 THEN 2 END\nFROM t", "SELECT\n    CASE -- a\n        WHEN b = 1 THEN 2\n    END\nFROM t")]
    [InlineData("SELECT CASE\n-- a\nWHEN b = 1 THEN 2 END\nFROM t", "SELECT\n    CASE\n        -- a\n        WHEN b = 1 THEN 2\n    END\nFROM t")]
    [InlineData("SELECT CASE WHEN b = 1 -- a\nTHEN 2 END\nFROM t", "SELECT\n    CASE\n        WHEN b = 1 -- a\n            THEN 2\n    END\nFROM t")]
    [InlineData("SELECT CASE WHEN b = 1 THEN -- a\n2 END\nFROM t", "SELECT\n    CASE\n        WHEN b = 1 THEN -- a\n            2\n    END\nFROM t")]
    [InlineData("SELECT CASE WHEN b = 1 THEN 2 -- a\nELSE 3 END\nFROM t", "SELECT\n    CASE\n        WHEN b = 1 THEN 2 -- a\n        ELSE 3\n    END\nFROM t")]
    [InlineData("SELECT CASE WHEN b = 1 THEN 2\n-- a\nELSE 3\n-- c\nEND\nFROM t", "SELECT\n    CASE\n        WHEN b = 1 THEN 2\n        -- a\n        ELSE 3\n        -- c\n    END\nFROM t")]
    [InlineData("SELECT CASE WHEN b = 1 THEN\n-- a\n2 END\nFROM t", "SELECT\n    CASE\n        WHEN b = 1 THEN\n            -- a\n            2\n    END\nFROM t")]
    [InlineData("SELECT CASE WHEN b = 1\nAND c = 2 THEN\n3 END\nFROM t", "SELECT\n    CASE\n        WHEN b = 1\n            AND c = 2 THEN\n            3\n    END\nFROM t")]
    [InlineData("SELECT CASE\nb -- a\nWHEN 1 THEN 2 END\nFROM t", "SELECT\n    CASE b -- a\n        WHEN 1 THEN 2\n    END\nFROM t")]
    [InlineData("SELECT CASE WHEN b = 1 THEN 2 END -- a\nFROM t", "SELECT\n    CASE\n        WHEN b = 1 THEN 2\n    END -- a\nFROM t")]
    [InlineData("SELECT CASE WHEN b = 1 THEN -- a\n(SELECT 2) END\nFROM t", "SELECT\n    CASE\n        WHEN b = 1 THEN -- a\n            (\n                SELECT 2\n            )\n    END\nFROM t")]
    [InlineData("SELECT CASE WHEN b = 1 THEN 2\n/* a */  /* c */   END\nFROM t", "SELECT\n    CASE\n        WHEN b = 1 THEN 2\n    /* a */ /* c */ END\nFROM t")]
    public void CommentsAreKeptInCase(string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default));
    }

    [Theory]
    [InlineData("SELECT f(a -- b\n)\nFROM t", "SELECT f(\n    a -- b\n)\nFROM t")]
    [InlineData("SELECT a\nFROM (\n-- b\nt)", "SELECT a\nFROM (\n    -- b\n    t\n)")]
    [InlineData("SELECT a\nFROM t\nWHERE f(b, -- c\nd) = 1", "SELECT a\nFROM t\nWHERE f(\n    b, -- c\n    d\n) = 1")]
    [InlineData("SELECT a\nFROM t\nWHERE b IN (\n-- c\n1)", "SELECT a\nFROM t\nWHERE b IN (\n    -- c\n    1\n)")]
    public void CommentsInsideDoNotMoveOutside(string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default));
    }

    [Theory]
    [InlineData("SELECT a, f(b, -- c\nd)\nFROM t", "SELECT a, f(\n    b, -- c\n    d\n)\nFROM t")]
    [InlineData("SELECT a\nFROM t\nWHERE b = 1 AND f(b, -- c\nd) = 2", "SELECT a\nFROM t\nWHERE b = 1 AND f(\n    b, -- c\n    d\n) = 2")]
    [InlineData("SELECT\n-- a\nb, c\nFROM t", "SELECT\n    -- a\n    b, c\nFROM t")]
    [InlineData("SELECT a\nFROM t\nWHERE \n-- a\nb = 1 AND c = 2", "SELECT a\nFROM t\nWHERE\n    -- a\n    b = 1 AND c = 2")]
    public void CommentsInsideDoNotSplitOutside(string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default with { BreakListItems = LayoutMode.Preserve, BreakConditions = LayoutMode.Preserve }));
    }

    [Theory]
    [InlineData("SELECT SUM(a) OVER (PARTITION BY b\nORDER BY c, d ROWS UNBOUNDED PRECEDING) AS e\nFROM t", "SELECT SUM(a) OVER (\n    PARTITION BY b\n    ORDER BY c, d\n    ROWS UNBOUNDED PRECEDING\n) AS e\nFROM t")]
    [InlineData("SELECT SUM(a) OVER (PARTITION BY b ORDER BY c)\nFROM t", "SELECT SUM(a) OVER (PARTITION BY b ORDER BY c)\nFROM t")]
    [InlineData("SELECT SUM(a) OVER (w\nORDER BY b)\nFROM t\nWINDOW w AS (\nPARTITION BY c)", "SELECT SUM(a) OVER (\n    w\n    ORDER BY b\n)\nFROM t\nWINDOW w AS (\n    PARTITION BY c\n)")]
    [InlineData("SELECT ARRAY_AGG(a\nORDER BY b, c)\nFROM t", "SELECT ARRAY_AGG(\n    a\n    ORDER BY b, c\n)\nFROM t")]
    [InlineData("SELECT SUM(a) OVER (PARTITION BY b, -- c\nd\n-- e\nORDER BY f)\nFROM t", "SELECT SUM(a) OVER (\n    PARTITION BY b, -- c\n        d\n    -- e\n    ORDER BY f\n)\nFROM t")]
    [InlineData("SELECT SUM(a) OVER ( -- b\nPARTITION BY c)\nFROM t", "SELECT SUM(a) OVER ( -- b\n    PARTITION BY c\n)\nFROM t")]
    [InlineData("SELECT f(Range,\nOrder)\nFROM t", "SELECT f(\n    Range,\n    Order\n)\nFROM t")]
    [InlineData("SELECT SUM(a) OVER (PARTITION BY (SELECT 1) ORDER BY CASE WHEN b = 1 THEN 2 END)\nFROM t", "SELECT SUM(a) OVER (PARTITION BY (SELECT 1) ORDER BY CASE WHEN b = 1 THEN 2 END)\nFROM t")]
    [InlineData("SELECT SUM(a) OVER (ORDER BY b\nRANGE BETWEEN 1 PRECEDING AND CURRENT ROW)\nFROM t", "SELECT SUM(a) OVER (\n    ORDER BY b\n    RANGE BETWEEN 1 PRECEDING AND CURRENT ROW\n)\nFROM t")]
    [InlineData("SELECT SUM(a) OVER (ORDER BY b\nGROUPS 1 PRECEDING)\nFROM t", "SELECT SUM(a) OVER (\n    ORDER BY b\n    GROUPS 1 PRECEDING\n)\nFROM t")]
    [InlineData("SELECT SUM(a) OVER (ORDER BY b\nROWS UNBOUNDED PRECEDING EXCLUDE TIES)\nFROM t", "SELECT SUM(a) OVER (\n    ORDER BY b\n    ROWS UNBOUNDED PRECEDING EXCLUDE TIES\n)\nFROM t")]
    [InlineData("SELECT a\nFROM t TABLESAMPLE (\n10 ROWS)", "SELECT a\nFROM t TABLESAMPLE (\n    10 ROWS\n)")]
    [InlineData("SELECT a\nFROM t\nOPTION (HASH GROUP,\nORDER GROUP)", "SELECT a\nFROM t\nOPTION (\n    HASH GROUP,\n    ORDER GROUP\n)")]
    [InlineData("SELECT SUM(a) OVER (w\nPARTITION BY b)\nFROM t", "SELECT SUM(a) OVER (\n    w\n    PARTITION BY b\n)\nFROM t")]
    [InlineData("SELECT SUM(a) OVER (PARTITION BY b\n-- c\n, d ORDER BY e)\nFROM t", "SELECT SUM(a) OVER (\n    PARTITION BY b\n        -- c\n        , d\n    ORDER BY e\n)\nFROM t")]
    [InlineData("SELECT SUM(a) OVER (PARTITION BY b ORDER BY c\n-- d\nROWS UNBOUNDED PRECEDING)\nFROM t", "SELECT SUM(a) OVER (\n    PARTITION BY b\n    ORDER BY c\n    -- d\n    ROWS UNBOUNDED PRECEDING\n)\nFROM t")]
    [InlineData("SELECT SUM(a) OVER (\n-- b\nw ORDER BY c)\nFROM t", "SELECT SUM(a) OVER (\n    -- b\n    w\n    ORDER BY c\n)\nFROM t")]
    public void WindowsAreBroken(string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default with { BreakParentheses = LayoutMode.Preserve }));
    }
}
