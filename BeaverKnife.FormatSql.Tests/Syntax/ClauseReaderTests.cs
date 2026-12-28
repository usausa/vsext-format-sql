namespace BeaverKnife.FormatSql.Core.Syntax;

public sealed class ClauseReaderTests
{
    [Theory]
    [InlineData("SELECT a, b FROM t, u WHERE a = 1 AND b = 2 GROUP BY a, b HAVING COUNT(*) > 1 WINDOW w AS (ORDER BY a) ORDER BY a, b", "List SELECT [a, b] | From FROM [t, u] | Condition WHERE [a = 1 AND b = 2] | List GROUP BY [a, b] | Condition HAVING [COUNT(*) > 1] | List WINDOW [w AS (ORDER BY a)] | List ORDER BY [a, b]")]
    [InlineData("select a from t where b = 1", "List select [a] | From from [t] | Condition where [b = 1]")]
    [InlineData("SELECT DISTINCT a FROM t", "List SELECT DISTINCT [a] | From FROM [t]")]
    [InlineData("SELECT ALL a FROM t", "List SELECT ALL [a] | From FROM [t]")]
    [InlineData("SELECT DISTINCT ON (a, b) c FROM t", "List SELECT DISTINCT ON (a, b) [c] | From FROM [t]")]
    [InlineData("SELECT DISTINCT ON a FROM t", "List SELECT DISTINCT [ON a] | From FROM [t]")]
    [InlineData("SELECT DISTINCT ON", "List SELECT DISTINCT [ON]")]
    [InlineData("SELECT TOP 10 a FROM t", "List SELECT TOP 10 [a] | From FROM [t]")]
    [InlineData("SELECT TOP (10) a FROM t", "List SELECT TOP (10) [a] | From FROM [t]")]
    [InlineData("SELECT TOP @n a FROM t", "List SELECT TOP @n [a] | From FROM [t]")]
    [InlineData("SELECT TOP (10) PERCENT WITH TIES a FROM t", "List SELECT TOP (10) PERCENT WITH TIES [a] | From FROM [t]")]
    [InlineData("SELECT DISTINCT TOP 10 a FROM t", "List SELECT DISTINCT TOP 10 [a] | From FROM [t]")]
    [InlineData("SELECT Top, Percent FROM t", "List SELECT [Top, Percent] | From FROM [t]")]
    [InlineData("SELECT Top FROM t", "List SELECT [Top] | From FROM [t]")]
    [InlineData("SELECT Top", "List SELECT [Top]")]
    [InlineData("SELECT TOP 5 WITH", "List SELECT TOP 5 [WITH]")]
    [InlineData("SELECT /*+ INDEX(t) */ a FROM t", "List SELECT /*+ INDEX(t) */ [a] | From FROM [t]")]
    [InlineData("SELECT /*+ INDEX(t) */ DISTINCT a FROM t", "List SELECT /*+ INDEX(t) */ DISTINCT [a] | From FROM [t]")]
    [InlineData("SELECT /* a */ a FROM t", "List SELECT [/* a */ a] | From FROM [t]")]
    [InlineData("SELECT a INTO b FROM t", "List SELECT [a] | Inline INTO [b] | From FROM [t]")]
    [InlineData("SELECT * FROM t WHERE a IS DISTINCT FROM b", "List SELECT [*] | From FROM [t] | Condition WHERE [a IS DISTINCT FROM b]")]
    [InlineData("SELECT * FROM t FOR SYSTEM_TIME AS OF a WHERE b = 1", "List SELECT [*] | From FROM [t FOR SYSTEM_TIME AS OF a] | Condition WHERE [b = 1]")]
    [InlineData("SELECT * FROM t FOR SYSTEM_TIME FROM a TO b WHERE c = 1", "List SELECT [*] | From FROM [t FOR SYSTEM_TIME FROM a TO b] | Condition WHERE [c = 1]")]
    [InlineData("SELECT * FROM t JOIN u FOR SYSTEM_TIME /* a */ FROM b TO c ON d = 1", "List SELECT [*] | From FROM [t] | Join JOIN [u FOR SYSTEM_TIME /* a */ FROM b TO c ON d = 1]")]
    [InlineData("SELECT a, System_Time FROM t", "List SELECT [a, System_Time] | From FROM [t]")]
    [InlineData("SELECT EXTRACT(YEAR FROM a), (SELECT 1 FROM u) FROM t", "List SELECT [EXTRACT(YEAR FROM a), (SELECT 1 FROM u)] | From FROM [t]")]
    [InlineData("SELECT STRING_AGG(a, ',') WITHIN GROUP (ORDER BY a) FROM t", "List SELECT [STRING_AGG(a, ',') WITHIN GROUP (ORDER BY a)] | From FROM [t]")]
    [InlineData("SELECT a FROM t INTO @b, @c", "List SELECT [a] | From FROM [t] | Inline INTO [@b, @c]")]
    [InlineData("SELECT a FROM t WHERE b = 1 LIMIT 1 INTO @c FOR UPDATE", "List SELECT [a] | From FROM [t] | Condition WHERE [b = 1] | Limit LIMIT [1] | Inline INTO [@c] | Inline FOR [UPDATE]")]
    [InlineData("SELECT HIGH_PRIORITY SQL_NO_CACHE a, b FROM t", "List SELECT HIGH_PRIORITY SQL_NO_CACHE [a, b] | From FROM [t]")]
    [InlineData("SELECT SQL_CALC_FOUND_ROWS DISTINCT a FROM t", "List SELECT SQL_CALC_FOUND_ROWS DISTINCT [a] | From FROM [t]")]
    [InlineData("SELECT DISTINCT STRAIGHT_JOIN SQL_SMALL_RESULT SQL_BIG_RESULT SQL_BUFFER_RESULT SQL_CACHE a FROM t", "List SELECT DISTINCT STRAIGHT_JOIN SQL_SMALL_RESULT SQL_BIG_RESULT SQL_BUFFER_RESULT SQL_CACHE [a] | From FROM [t]")]
    [InlineData("SELECT DISTINCTROW * FROM t", "List SELECT DISTINCTROW [*] | From FROM [t]")]
    [InlineData("SELECT UNIQUE (a) FROM t", "List SELECT UNIQUE [(a)] | From FROM [t]")]
    [InlineData("SELECT Sql_No_Cache, High_Priority FROM t", "List SELECT [Sql_No_Cache, High_Priority] | From FROM [t]")]
    [InlineData("SELECT Sql_No_Cache AS a FROM t", "List SELECT [Sql_No_Cache AS a] | From FROM [t]")]
    [InlineData("SELECT SQL_NO_CACHE *, a FROM t", "List SELECT SQL_NO_CACHE [*, a] | From FROM [t]")]
    [InlineData("SELECT SQL_NO_CACHE *", "List SELECT SQL_NO_CACHE [*]")]
    [InlineData("SELECT High_Priority * 2, a FROM t", "List SELECT [High_Priority * 2, a] | From FROM [t]")]
    [InlineData("SELECT High_Priority + 1 FROM t", "List SELECT [High_Priority + 1] | From FROM [t]")]
    [InlineData("SELECT DISTINCT Unique - 1 FROM t", "List SELECT DISTINCT [Unique - 1] | From FROM [t]")]
    [InlineData("SELECT STRAIGHT_JOIN - a FROM t", "List SELECT STRAIGHT_JOIN [- a] | From FROM [t]")]
    [InlineData("SELECT a FROM t USE INDEX FOR ORDER BY (i) IGNORE INDEX FOR GROUP BY (j) GROUP BY a ORDER BY a", "List SELECT [a] | From FROM [t USE INDEX FOR ORDER BY (i) IGNORE INDEX FOR GROUP BY (j)] | List GROUP BY [a] | List ORDER BY [a]")]
    public void QueryClausesAreRead(string source, string expected)
    {
        Assert.Equal(expected, Read(source));
    }

    [Theory]
    [InlineData("JOIN")]
    [InlineData("INNER JOIN")]
    [InlineData("LEFT JOIN")]
    [InlineData("LEFT OUTER JOIN")]
    [InlineData("RIGHT JOIN")]
    [InlineData("RIGHT OUTER JOIN")]
    [InlineData("FULL JOIN")]
    [InlineData("FULL OUTER JOIN")]
    [InlineData("CROSS JOIN")]
    [InlineData("NATURAL JOIN")]
    [InlineData("NATURAL LEFT JOIN")]
    [InlineData("NATURAL INNER JOIN")]
    [InlineData("INNER HASH JOIN")]
    [InlineData("INNER LOOP JOIN")]
    [InlineData("LEFT OUTER MERGE JOIN")]
    [InlineData("INNER REMOTE JOIN")]
    [InlineData("CROSS APPLY")]
    [InlineData("OUTER APPLY")]
    [InlineData("left join")]
    [InlineData("LEFT /* a */ JOIN")]
    [InlineData("STRAIGHT_JOIN")]
    public void JoinsAreRead(string join)
    {
        Assert.Equal($"List SELECT [*] | From FROM [t] | Join {join} [u] | Condition WHERE [a = 1]", Read($"SELECT * FROM t {join} u WHERE a = 1"));
    }

    [Theory]
    [InlineData("SELECT LEFT(a, 1), RIGHT(a, 1) FROM t", "List SELECT [LEFT(a, 1), RIGHT(a, 1)] | From FROM [t]")]
    [InlineData("SELECT * FROM t LEFT", "List SELECT [*] | From FROM [t LEFT]")]
    [InlineData("SELECT * FROM t JOIN u ON t.a = u.a JOIN v USING (b)", "List SELECT [*] | From FROM [t] | Join JOIN [u ON t.a = u.a] | Join JOIN [v USING (b)]")]
    [InlineData("SELECT * FROM t CROSS JOIN LATERAL (SELECT 1) u", "List SELECT [*] | From FROM [t] | Join CROSS JOIN [LATERAL (SELECT 1) u]")]
    [InlineData("SELECT * FROM (t JOIN u ON t.a = u.a)", "List SELECT [*] | From FROM [(t JOIN u ON t.a = u.a)]")]
    [InlineData("SELECT * FROM t JOIN u ON Conflict = u.a WHERE b = 1", "List SELECT [*] | From FROM [t] | Join JOIN [u ON Conflict = u.a] | Condition WHERE [b = 1]")]
    [InlineData("SELECT * FROM t JOIN u ON Limit = u.a", "List SELECT [*] | From FROM [t] | Join JOIN [u ON Limit = u.a]")]
    [InlineData("SELECT * FROM t JOIN u ON Set = u.a", "List SELECT [*] | From FROM [t] | Join JOIN [u ON Set = u.a]")]
    [InlineData("SELECT * FROM t USE INDEX FOR JOIN (i) JOIN u FORCE INDEX FOR /* a */ JOIN (j) ON t.a = u.a", "List SELECT [*] | From FROM [t USE INDEX FOR JOIN (i)] | Join JOIN [u FORCE INDEX FOR /* a */ JOIN (j) ON t.a = u.a]")]
    [InlineData("SELECT * FROM t IGNORE KEY FOR JOIN (i) JOIN u ON t.a = u.a", "List SELECT [*] | From FROM [t IGNORE KEY FOR JOIN (i)] | Join JOIN [u ON t.a = u.a]")]
    [InlineData("SELECT STRAIGHT_JOIN a FROM t", "List SELECT STRAIGHT_JOIN [a] | From FROM [t]")]
    [InlineData("SELECT a FROM For JOIN u ON b = c ORDER BY a", "List SELECT [a] | From FROM [For] | Join JOIN [u ON b = c] | List ORDER BY [a]")]
    [InlineData("SELECT a FROM t For ORDER BY a", "List SELECT [a] | From FROM [t For] | List ORDER BY [a]")]
    public void JoinWordsAreNotAlwaysJoins(string source, string expected)
    {
        Assert.Equal(expected, Read(source));
    }

    [Theory]
    [InlineData("SELECT a FROM t LIMIT 1", "List SELECT [a] | From FROM [t] | Limit LIMIT [1]")]
    [InlineData("SELECT a FROM t LIMIT 1, 2", "List SELECT [a] | From FROM [t] | Limit LIMIT [1, 2]")]
    [InlineData("SELECT a FROM t LIMIT 1 OFFSET 2", "List SELECT [a] | From FROM [t] | Limit LIMIT [1] | Offset OFFSET [2]")]
    [InlineData("SELECT a FROM t OFFSET 2 LIMIT 1", "List SELECT [a] | From FROM [t] | Limit OFFSET [2] | Limit LIMIT [1]")]
    [InlineData("SELECT a FROM t LIMIT ALL", "List SELECT [a] | From FROM [t] | Limit LIMIT [ALL]")]
    [InlineData("SELECT a FROM t LIMIT /*@ n */1", "List SELECT [a] | From FROM [t] | Limit LIMIT [/*@ n */1]")]
    [InlineData("SELECT a FROM t LIMIT /*# n */", "List SELECT [a] | From FROM [t] | Limit LIMIT [/*# n */]")]
    [InlineData("SELECT a FROM t LIMIT @n", "List SELECT [a] | From FROM [t] | Limit LIMIT [@n]")]
    [InlineData("SELECT a FROM t LIMIT (1)", "List SELECT [a] | From FROM [t] | Limit LIMIT [(1)]")]
    [InlineData("SELECT a FROM t OFFSET 1 ROWS", "List SELECT [a] | From FROM [t] | Limit OFFSET [1 ROWS]")]
    [InlineData("SELECT a FROM t OFFSET 1 ROWS FETCH NEXT 2 ROWS ONLY", "List SELECT [a] | From FROM [t] | Limit OFFSET [1 ROWS] | Offset FETCH NEXT [2 ROWS ONLY]")]
    [InlineData("SELECT a FROM t LIMIT 1 OFFSET 2 FETCH NEXT 3 ROWS ONLY", "List SELECT [a] | From FROM [t] | Limit LIMIT [1] | Offset OFFSET [2] | Offset FETCH NEXT [3 ROWS ONLY]")]
    [InlineData("SELECT a FROM t LIMIT Next OFFSET First", "List SELECT [a] | From FROM [t] | Limit LIMIT [Next] | Offset OFFSET [First]")]
    [InlineData("SELECT a FROM t FETCH FIRST 2 ROWS ONLY", "List SELECT [a] | From FROM [t] | Limit FETCH FIRST [2 ROWS ONLY]")]
    [InlineData("SELECT a FROM t FETCH FIRST ROW ONLY", "List SELECT [a] | From FROM [t] | Limit FETCH FIRST [ROW ONLY]")]
    [InlineData("SELECT a FROM t LIMIT 1 FOR UPDATE", "List SELECT [a] | From FROM [t] | Limit LIMIT [1] | Inline FOR [UPDATE]")]
    public void LimitsAreRead(string source, string expected)
    {
        Assert.Equal(expected, Read(source));
    }

    [Theory]
    [InlineData("SELECT a FROM t FOR UPDATE", "List SELECT [a] | From FROM [t] | Inline FOR [UPDATE]")]
    [InlineData("SELECT a FROM t FOR UPDATE OF t NOWAIT", "List SELECT [a] | From FROM [t] | Inline FOR [UPDATE OF t NOWAIT]")]
    [InlineData("SELECT a FROM t FOR NO KEY UPDATE", "List SELECT [a] | From FROM [t] | Inline FOR [NO KEY UPDATE]")]
    [InlineData("SELECT a FROM t FOR KEY SHARE", "List SELECT [a] | From FROM [t] | Inline FOR [KEY SHARE]")]
    [InlineData("SELECT a FROM t FOR SHARE", "List SELECT [a] | From FROM [t] | Inline FOR [SHARE]")]
    [InlineData("SELECT a FROM t FOR XML PATH('')", "List SELECT [a] | From FROM [t] | Inline FOR [XML PATH('')]")]
    [InlineData("SELECT a FROM t FOR JSON AUTO", "List SELECT [a] | From FROM [t] | Inline FOR [JSON AUTO]")]
    [InlineData("SELECT a FROM t FOR BROWSE", "List SELECT [a] | From FROM [t] | Inline FOR [BROWSE]")]
    [InlineData("SELECT a FROM t OPTION (RECOMPILE)", "List SELECT [a] | From FROM [t] | Inline OPTION [(RECOMPILE)]")]
    [InlineData("SELECT a FROM t FOR XML PATH('') OPTION (RECOMPILE)", "List SELECT [a] | From FROM [t] | Inline FOR [XML PATH('')] | Inline OPTION [(RECOMPILE)]")]
    [InlineData("SELECT a FROM t LOCK IN SHARE MODE", "List SELECT [a] | From FROM [t] | Inline LOCK IN SHARE MODE []")]
    [InlineData("SELECT a FROM t WHERE b = 1 LOCK IN SHARE", "List SELECT [a] | From FROM [t] | Condition WHERE [b = 1 LOCK IN SHARE]")]
    [InlineData("SELECT a FROM t WHERE Lock IN (Mode) OR Lock IN Mode", "List SELECT [a] | From FROM [t] | Condition WHERE [Lock IN (Mode) OR Lock IN Mode]")]
    public void InlineClausesAreRead(string source, string expected)
    {
        Assert.Equal(expected, Read(source));
    }

    [Theory]
    [InlineData("SELECT a FROM t START WITH b = 1 CONNECT BY PRIOR c = b ORDER SIBLINGS BY d", "List SELECT [a] | From FROM [t] | Condition START WITH [b = 1] | Condition CONNECT BY [PRIOR c = b] | List ORDER SIBLINGS BY [d]")]
    [InlineData("SELECT a FROM t WHERE b = 1 CONNECT BY NOCYCLE PRIOR c = b START WITH c = 1 ORDER BY d", "List SELECT [a] | From FROM [t] | Condition WHERE [b = 1] | Condition CONNECT BY NOCYCLE [PRIOR c = b] | Condition START WITH [c = 1] | List ORDER BY [d]")]
    [InlineData("SELECT a FROM t START WITH b = start by OR b = connect with CONNECT BY c = d", "List SELECT [a] | From FROM [t] | Condition START WITH [b = start by OR b = connect with] | Condition CONNECT BY [c = d]")]
    [InlineData("SELECT a FROM t START WITH f(b, c) = 1 AND start = 2 CONNECT BY c = d GROUP BY a", "List SELECT [a] | From FROM [t] | Condition START WITH [f(b, c) = 1 AND start = 2] | Condition CONNECT BY [c = d] | List GROUP BY [a]")]
    [InlineData("SELECT a FROM t CONNECT BY b = c START WITH d = 1 START WITH e = 1", "List SELECT [a] | From FROM [t] | Condition CONNECT BY [b = c] | Condition START WITH [d = 1 START WITH e = 1]")]
    [InlineData("SELECT a FROM t Start WITH (NOLOCK) START WITH b = 1 CONNECT BY c = d", "List SELECT [a] | From FROM [t Start WITH (NOLOCK)] | Condition START WITH [b = 1] | Condition CONNECT BY [c = d]")]
    [InlineData("SELECT a FROM t Start WITH (NOLOCK), u CONNECT BY b = c", "List SELECT [a] | From FROM [t Start WITH (NOLOCK), u] | Condition CONNECT BY [b = c]")]
    [InlineData("SELECT a FROM t AS Start WITH (NOLOCK) CONNECT BY b = c", "List SELECT [a] | From FROM [t AS Start WITH (NOLOCK)] | Condition CONNECT BY [b = c]")]
    [InlineData("SELECT a FROM Start WITH (NOLOCK) CONNECT BY b = c", "List SELECT [a] | From FROM [Start WITH (NOLOCK)] | Condition CONNECT BY [b = c]")]
    [InlineData("SELECT a FROM (SELECT b FROM t Start WITH (NOLOCK)) u CONNECT BY c = d", "List SELECT [a] | From FROM [(SELECT b FROM t Start WITH (NOLOCK)) u] | Condition CONNECT BY [c = d]")]
    [InlineData("SELECT a FROM t START WITH b = 1", "List SELECT [a] | From FROM [t START WITH b = 1]")]
    [InlineData("SELECT a FROM t u.CONNECT BY, v.START WITH b CONNECT, c ORDER SIBLINGS, d", "List SELECT [a] | From FROM [t u.CONNECT BY, v.START WITH b CONNECT, c ORDER SIBLINGS, d]")]
    public void HierarchyClausesAreRead(string source, string expected)
    {
        Assert.Equal(expected, Read(source));
    }

    [Theory]
    [InlineData("INSERT INTO t (a, b) VALUES (1, 2), (3, 4)", "Insert INSERT INTO [t (a, b)] | Values VALUES [(1, 2), (3, 4)]")]
    [InlineData("INSERT t VALUES (1)", "Insert INSERT [t] | Values VALUES [(1)]")]
    [InlineData("INSERT OR REPLACE INTO t VALUES (1)", "Insert INSERT OR REPLACE INTO [t] | Values VALUES [(1)]")]
    [InlineData("INSERT OR IGNORE INTO t VALUES (1)", "Insert INSERT OR IGNORE INTO [t] | Values VALUES [(1)]")]
    [InlineData("INSERT OR ROLLBACK INTO t VALUES (1)", "Insert INSERT OR ROLLBACK INTO [t] | Values VALUES [(1)]")]
    [InlineData("INSERT OR ABORT INTO t VALUES (1)", "Insert INSERT OR ABORT INTO [t] | Values VALUES [(1)]")]
    [InlineData("INSERT OR FAIL INTO t VALUES (1)", "Insert INSERT OR FAIL INTO [t] | Values VALUES [(1)]")]
    [InlineData("INSERT IGNORE INTO t VALUES (1)", "Insert INSERT IGNORE INTO [t] | Values VALUES [(1)]")]
    [InlineData("INSERT OVERWRITE INTO t VALUES (1)", "Insert INSERT OVERWRITE INTO [t] | Values VALUES [(1)]")]
    [InlineData("INSERT TOP (1) INTO t VALUES (1)", "Insert INSERT TOP (1) INTO [t] | Values VALUES [(1)]")]
    [InlineData("INSERT TOP (1) PERCENT INTO t VALUES (1)", "Insert INSERT TOP (1) PERCENT INTO [t] | Values VALUES [(1)]")]
    [InlineData("INSERT INTO t DEFAULT VALUES", "Insert INSERT INTO [t DEFAULT VALUES]")]
    [InlineData("INSERT INTO t DEFAULT VALUES RETURNING a", "Insert INSERT INTO [t DEFAULT VALUES] | List RETURNING [a]")]
    [InlineData("INSERT INTO t WITH (TABLOCK) (a) VALUES (1)", "Insert INSERT INTO [t WITH (TABLOCK) (a)] | Values VALUES [(1)]")]
    [InlineData("INSERT INTO t OUTPUT inserted.a INTO b VALUES (1)", "Insert INSERT INTO [t] | List OUTPUT [inserted.a] | Inline INTO [b] | Values VALUES [(1)]")]
    [InlineData("INSERT INTO t VALUES (1) RETURNING a, b INTO :c, :d", "Insert INSERT INTO [t] | Values VALUES [(1)] | List RETURNING [a, b] | Inline INTO [:c, :d]")]
    [InlineData("INSERT INTO t VALUES (1) RETURNING a, b", "Insert INSERT INTO [t] | Values VALUES [(1)] | List RETURNING [a, b]")]
    [InlineData("INSERT INTO t VALUES (1) ON CONFLICT DO NOTHING", "Insert INSERT INTO [t] | Values VALUES [(1)] | List ON CONFLICT DO NOTHING []")]
    [InlineData("INSERT INTO t VALUES (1) ON CONFLICT DO NOTHING RETURNING a", "Insert INSERT INTO [t] | Values VALUES [(1)] | List ON CONFLICT DO NOTHING [] | List RETURNING [a]")]
    [InlineData("INSERT INTO t VALUES (1) ON CONFLICT (a) WHERE b = 1 DO UPDATE SET c = 1, d = 2 WHERE e = 1", "Insert INSERT INTO [t] | Values VALUES [(1)] | List ON CONFLICT (a) WHERE b = 1 DO UPDATE SET [c = 1, d = 2] | Condition WHERE [e = 1]")]
    [InlineData("INSERT INTO t VALUES (1) ON CONFLICT (a) DO UPDATE b = 1, c = 2 WHERE d = 1", "Insert INSERT INTO [t] | Values VALUES [(1)] | List ON CONFLICT (a) DO UPDATE [b = 1, c = 2] | Condition WHERE [d = 1]")]
    [InlineData("INSERT INTO t VALUES (1) ON CONFLICT (a) DO UPDATE b = 1, Update = 2", "Insert INSERT INTO [t] | Values VALUES [(1)] | List ON CONFLICT (a) DO UPDATE [b = 1, Update = 2]")]
    [InlineData("INSERT INTO t VALUES (1) ON CONFLICT (a) DO UPDATE b SET Set = 1", "Insert INSERT INTO [t] | Values VALUES [(1)] | List ON CONFLICT (a) DO UPDATE b SET [Set = 1]")]
    [InlineData("INSERT INTO t VALUES (1) ON CONFLICT (a) DO", "Insert INSERT INTO [t] | Values VALUES [(1)] | List ON CONFLICT (a) DO []")]
    [InlineData("INSERT INTO t VALUES (1) ON CONFLICT (a) WHERE b = 1", "Insert INSERT INTO [t] | Values VALUES [(1)] | List ON CONFLICT (a) WHERE b = 1 []")]
    [InlineData("INSERT INTO t VALUES (1) ON DUPLICATE KEY UPDATE a = 1, b = 2", "Insert INSERT INTO [t] | Values VALUES [(1)] | List ON DUPLICATE KEY UPDATE [a = 1, b = 2]")]
    [InlineData("INSERT INTO t SELECT a FROM u", "Insert INSERT INTO [t] | List SELECT [a] | From FROM [u]")]
    [InlineData("INSERT INTO t (a) (SELECT a FROM u)", "Insert INSERT INTO [t (a)] | None [(SELECT a FROM u)]")]
    [InlineData("INSERT INTO t (SELECT a FROM u)", "Insert INSERT INTO [t] | None [(SELECT a FROM u)]")]
    [InlineData("INSERT INTO t WITH u AS (SELECT 1) SELECT 2", "Insert INSERT INTO [t] | With WITH [u AS (SELECT 1)] | List SELECT [2]")]
    [InlineData("INSERT INTO t SET a = 1, b = 2", "Insert INSERT INTO [t] | List SET [a = 1, b = 2]")]
    [InlineData("INSERT INTO t (a) VALUES", "Insert INSERT INTO [t (a)] | Values VALUES []")]
    [InlineData("INSERT INTO t VALUES -- a", "Insert INSERT INTO [t] | Values VALUES [-- a]")]
    [InlineData("INSERT INTO Values", "Insert INSERT INTO [Values]")]
    [InlineData("INSERT INTO t OUTPUT Values", "Insert INSERT INTO [t] | List OUTPUT [Values]")]
    [InlineData("INSERT INTO t (a) EXEC p 1, 2", "Insert INSERT INTO [t (a)] | Execute EXEC p [1, 2]")]
    [InlineData("INSERT INTO t EXECUTE a.b.p @c = 1", "Insert INSERT INTO [t] | Execute EXECUTE a.b.p [@c = 1]")]
    [InlineData("INSERT INTO t EXEC a..p", "Insert INSERT INTO [t] | Execute EXEC a..p []")]
    [InlineData("INSERT INTO t EXEC @a = p @b", "Insert INSERT INTO [t] | Execute EXEC @a = p [@b]")]
    [InlineData("INSERT INTO t EXEC ('a') AT b", "Insert INSERT INTO [t] | Execute EXEC [('a') AT b]")]
    [InlineData("INSERT INTO t EXEC", "Insert INSERT INTO [t] | Execute EXEC []")]
    [InlineData("INSERT INTO Exec (a) SELECT Exec", "Insert INSERT INTO [Exec (a)] | List SELECT [Exec]")]
    [InlineData("INSERT INTO t SELECT INSERT(a, 1, 2, b) FROM u", "Insert INSERT INTO [t] | List SELECT [INSERT(a, 1, 2, b)] | From FROM [u]")]
    [InlineData("INSERT LOW_PRIORITY INTO t VALUES (1)", "Insert INSERT LOW_PRIORITY INTO [t] | Values VALUES [(1)]")]
    [InlineData("INSERT HIGH_PRIORITY IGNORE INTO t VALUES (1)", "Insert INSERT HIGH_PRIORITY IGNORE INTO [t] | Values VALUES [(1)]")]
    [InlineData("INSERT DELAYED INTO t VALUES (1)", "Insert INSERT DELAYED INTO [t] | Values VALUES [(1)]")]
    [InlineData("INSERT DELAYED t VALUES (1)", "Insert INSERT [DELAYED t] | Values VALUES [(1)]")]
    public void InsertClausesAreRead(string source, string expected)
    {
        Assert.Equal(expected, Read(source));
    }

    [Theory]
    [InlineData("UPDATE t SET a = 1, b = 2 FROM u WHERE c = 1", "List UPDATE [t] | List SET [a = 1, b = 2] | From FROM [u] | Condition WHERE [c = 1]")]
    [InlineData("UPDATE t SET a = 1 OUTPUT inserted.a WHERE c = 1", "List UPDATE [t] | List SET [a = 1] | List OUTPUT [inserted.a] | Condition WHERE [c = 1]")]
    [InlineData("UPDATE t INNER JOIN u ON t.a = u.a SET t.b = 1", "List UPDATE [t] | Join INNER JOIN [u ON t.a = u.a] | List SET [t.b = 1]")]
    [InlineData("UPDATE t SET (a, b) = (SELECT 1, 2)", "List UPDATE [t] | List SET [(a, b) = (SELECT 1, 2)]")]
    [InlineData("DELETE FROM t WHERE a = 1", "List DELETE FROM [t] | Condition WHERE [a = 1]")]
    [InlineData("DELETE t WHERE a = 1", "List DELETE [t] | Condition WHERE [a = 1]")]
    [InlineData("DELETE TOP (1) FROM t", "List DELETE TOP (1) FROM [t]")]
    [InlineData("DELETE t FROM t INNER JOIN u ON t.a = u.a", "List DELETE [t] | From FROM [t] | Join INNER JOIN [u ON t.a = u.a]")]
    [InlineData("DELETE FROM t USING u, v WHERE t.a = u.a", "List DELETE FROM [t] | From USING [u, v] | Condition WHERE [t.a = u.a]")]
    [InlineData("DELETE FROM t USING u JOIN v USING (a)", "List DELETE FROM [t] | From USING [u] | Join JOIN [v USING (a)]")]
    [InlineData("DELETE FROM Values USING u", "List DELETE FROM [Values] | From USING [u]")]
    [InlineData("DELETE FROM t OUTPUT deleted.a INTO b WHERE a = 1", "List DELETE FROM [t] | List OUTPUT [deleted.a] | Inline INTO [b] | Condition WHERE [a = 1]")]
    [InlineData("DELETE LOW_PRIORITY QUICK IGNORE FROM t WHERE a = 1", "List DELETE LOW_PRIORITY QUICK IGNORE FROM [t] | Condition WHERE [a = 1]")]
    [InlineData("DELETE QUICK t FROM t JOIN u USING (a)", "List DELETE [QUICK t] | From FROM [t] | Join JOIN [u USING (a)]")]
    public void UpdateAndDeleteClausesAreRead(string source, string expected)
    {
        Assert.Equal(expected, Read(source));
    }

    [Theory]
    [InlineData("MERGE INTO t USING u ON (t.a = u.a) WHEN MATCHED THEN UPDATE SET b = 1 WHEN NOT MATCHED THEN INSERT (a) VALUES (1)", "Merge MERGE INTO [t] | Using USING [u ON (t.a = u.a)] | When WHEN MATCHED [THEN] | Action [UPDATE SET b = 1] | List UPDATE [] | List SET [b = 1] | When WHEN NOT MATCHED [THEN] | Action [INSERT (a) VALUES (1)] | Insert INSERT [(a)] | Values VALUES [(1)]")]
    [InlineData("MERGE INTO t USING u ON (t.a = u.a) WHEN NOT MATCHED BY TARGET THEN INSERT (a) VALUES (1) WHEN NOT MATCHED BY SOURCE AND t.b = 1 THEN DELETE", "Merge MERGE INTO [t] | Using USING [u ON (t.a = u.a)] | When WHEN NOT MATCHED BY TARGET [THEN] | Action [INSERT (a) VALUES (1)] | Insert INSERT [(a)] | Values VALUES [(1)] | When WHEN NOT MATCHED BY SOURCE [AND t.b = 1 THEN] | Action [DELETE] | List DELETE []")]
    [InlineData("MERGE INTO t USING u ON (t.a = u.a) WHEN MATCHED THEN UPDATE SET b = 1 DELETE WHERE c = 1", "Merge MERGE INTO [t] | Using USING [u ON (t.a = u.a)] | When WHEN MATCHED [THEN] | Action [UPDATE SET b = 1 DELETE WHERE c = 1] | List UPDATE [] | List SET [b = 1] | List DELETE [] | Condition WHERE [c = 1]")]
    [InlineData("MERGE INTO t USING u ON (t.a = u.a) WHEN MATCHED THEN DELETE OUTPUT $action, deleted.a INTO b OPTION (RECOMPILE)", "Merge MERGE INTO [t] | Using USING [u ON (t.a = u.a)] | When WHEN MATCHED [THEN] | Action [DELETE] | List DELETE [] | List OUTPUT [$action, deleted.a] | Inline INTO [b] | Inline OPTION [(RECOMPILE)]")]
    [InlineData("MERGE INTO t USING u ON (t.a = u.a) WHEN MATCHED THEN DO NOTHING RETURNING t.a", "Merge MERGE INTO [t] | Using USING [u ON (t.a = u.a)] | When WHEN MATCHED [THEN] | Action [DO NOTHING] | None [DO NOTHING] | List RETURNING [t.a]")]
    [InlineData("MERGE INTO t USING u ON (t.a = u.a) WHEN MATCHED THEN DELETE OPTION (RECOMPILE)", "Merge MERGE INTO [t] | Using USING [u ON (t.a = u.a)] | When WHEN MATCHED [THEN] | Action [DELETE] | List DELETE [] | Inline OPTION [(RECOMPILE)]")]
    [InlineData("MERGE INTO t USING u ON (t.a = u.a) WHEN MATCHED THEN OUTPUT $action", "Merge MERGE INTO [t] | Using USING [u ON (t.a = u.a)] | When WHEN MATCHED [THEN] | List OUTPUT [$action]")]
    [InlineData("MERGE INTO t USING u ON (t.a = u.a) WHEN MATCHED THEN WHEN NOT MATCHED THEN DELETE", "Merge MERGE INTO [t] | Using USING [u ON (t.a = u.a)] | When WHEN MATCHED [THEN] | When WHEN NOT MATCHED [THEN] | Action [DELETE] | List DELETE []")]
    [InlineData("MERGE INTO t USING u ON (t.a = u.a) WHEN MATCHED THEN /* b */ DELETE", "Merge MERGE INTO [t] | Using USING [u ON (t.a = u.a)] | When WHEN MATCHED [THEN /* b */] | Action [DELETE] | List DELETE []")]
    [InlineData("MERGE INTO t USING u ON (t.a = u.a) WHEN MATCHED THEN UPDATE SET Output = 1, Returning = Option(a) WHERE b = 2 OUTPUT $action", "Merge MERGE INTO [t] | Using USING [u ON (t.a = u.a)] | When WHEN MATCHED [THEN] | Action [UPDATE SET Output = 1, Returning = Option(a) WHERE b = 2] | List UPDATE [] | List SET [Output = 1, Returning = Option(a)] | Condition WHERE [b = 2] | List OUTPUT [$action]")]
    [InlineData("MERGE TOP (1) INTO t USING u ON (t.a = u.a)", "Merge MERGE TOP (1) INTO [t] | Using USING [u ON (t.a = u.a)]")]
    [InlineData("MERGE t USING (SELECT 1) u ON (t.a = u.a)", "Merge MERGE [t] | Using USING [(SELECT 1) u ON (t.a = u.a)]")]
    public void MergeClausesAreRead(string source, string expected)
    {
        Assert.Equal(expected, Read(source));
    }

    [Theory]
    [InlineData("WITH a AS (SELECT 1) SELECT 2", "With WITH [a AS (SELECT 1)] | List SELECT [2]")]
    [InlineData("WITH a AS (SELECT 1), b (c, d) AS (SELECT 1, 2) SELECT 2", "With WITH [a AS (SELECT 1), b (c, d) AS (SELECT 1, 2)] | List SELECT [2]")]
    [InlineData("WITH [a] AS (SELECT 1) SELECT 2", "With WITH [[a] AS (SELECT 1)] | List SELECT [2]")]
    [InlineData("WITH RECURSIVE a AS (SELECT 1) SELECT 2", "With WITH RECURSIVE [a AS (SELECT 1)] | List SELECT [2]")]
    [InlineData("WITH a AS MATERIALIZED (SELECT 1), b AS NOT MATERIALIZED (SELECT 1) SELECT 2", "With WITH [a AS MATERIALIZED (SELECT 1), b AS NOT MATERIALIZED (SELECT 1)] | List SELECT [2]")]
    [InlineData("WITH XMLNAMESPACES ('a' AS b) SELECT 2", "With WITH [XMLNAMESPACES ('a' AS b)] | List SELECT [2]")]
    [InlineData("WITH a AS (SELECT 1) SEARCH DEPTH FIRST BY b SET c SELECT 2", "With WITH [a AS (SELECT 1) SEARCH DEPTH FIRST BY b SET c] | List SELECT [2]")]
    [InlineData("WITH a AS (SELECT 1) Search SELECT 2", "With WITH [a AS (SELECT 1)] | None [Search] | List SELECT [2]")]
    [InlineData("WITH a AS (SELECT 1) CYCLE b SET c USING d SELECT 2", "With WITH [a AS (SELECT 1) CYCLE b SET c USING d] | List SELECT [2]")]
    [InlineData("WITH a AS (SELECT 1) CYCLE b SET c TO 'Y' DEFAULT 'N' SELECT 2", "With WITH [a AS (SELECT 1) CYCLE b SET c TO 'Y' DEFAULT 'N'] | List SELECT [2]")]
    [InlineData("WITH a AS (SELECT 1) (SELECT 2)", "With WITH [a AS (SELECT 1)] | None [(SELECT 2)]")]
    [InlineData("WITH a AS (SELECT 1) UPDATE t SET b = 1", "With WITH [a AS (SELECT 1)] | List UPDATE [t] | List SET [b = 1]")]
    [InlineData("WITH a AS (SELECT 1) DELETE FROM t", "With WITH [a AS (SELECT 1)] | List DELETE FROM [t]")]
    [InlineData("WITH a AS (SELECT 1) INSERT INTO t SELECT 2", "With WITH [a AS (SELECT 1)] | Insert INSERT INTO [t] | List SELECT [2]")]
    [InlineData("WITH a AS (SELECT 1) MERGE INTO t USING a ON 1 = 1", "With WITH [a AS (SELECT 1)] | Merge MERGE INTO [t] | Using USING [a ON 1 = 1]")]
    [InlineData("/* a */ WITH a AS (SELECT 1) SELECT 2", "None [/* a */] | With WITH [a AS (SELECT 1)] | List SELECT [2]")]
    public void CommonTableExpressionsAreRead(string source, string expected)
    {
        Assert.Equal(expected, Read(source));
    }

    [Theory]
    [InlineData("SELECT a FROM t WITH (NOLOCK) WHERE b = 1", "List SELECT [a] | From FROM [t WITH (NOLOCK)] | Condition WHERE [b = 1]")]
    [InlineData("SELECT CAST(a AS timestamp with time zone), b::time with time zone FROM t", "List SELECT [CAST(a AS timestamp with time zone), b::time with time zone] | From FROM [t]")]
    [InlineData("SELECT a FROM t GROUP BY a WITH ROLLUP", "List SELECT [a] | From FROM [t] | List GROUP BY [a WITH ROLLUP]")]
    [InlineData("WITH (NOLOCK)", "None [WITH (NOLOCK)]")]
    [InlineData("WITH a", "None [WITH a]")]
    [InlineData("WITH a (b) SELECT 1", "None [WITH a (b)] | List SELECT [1]")]
    [InlineData("SELECT 1 WITH a AS (SELECT 2) SELECT 3", "List SELECT [1 WITH a AS (SELECT 2)] | List SELECT [3]")]
    public void OtherWithIsPartOfBody(string source, string expected)
    {
        Assert.Equal(expected, Read(source));
    }

    [Theory]
    [InlineData("CREATE VIEW v AS SELECT 1", "Create CREATE VIEW v AS [] | List SELECT [1]")]
    [InlineData("CREATE OR REPLACE VIEW v (a, b) AS SELECT 1", "Create CREATE OR REPLACE VIEW v (a, b) AS [] | List SELECT [1]")]
    [InlineData("CREATE VIEW v WITH SCHEMABINDING AS SELECT 1", "Create CREATE VIEW v WITH SCHEMABINDING AS [] | List SELECT [1]")]
    [InlineData("CREATE VIEW v AS WITH a AS (SELECT 1) SELECT 2", "Create CREATE VIEW v AS [] | With WITH [a AS (SELECT 1)] | List SELECT [2]")]
    [InlineData("CREATE VIEW v AS (SELECT 1)", "Create CREATE VIEW v AS [] | None [(SELECT 1)]")]
    [InlineData("CREATE VIEW v AS VALUES (1)", "Create CREATE VIEW v AS [] | Values VALUES [(1)]")]
    [InlineData("CREATE VIEW v AS /*% if (a) { */ VALUES (1) /*% } */", "Create CREATE VIEW v AS [/*% if (a) { */] | Values VALUES [(1) /*% } */]")]
    [InlineData("CREATE TABLE t AS SELECT 1", "Create CREATE TABLE t AS [] | List SELECT [1]")]
    [InlineData("SELECT 1 CREATE VIEW v AS SELECT 2", "List SELECT [1 CREATE VIEW v AS] | List SELECT [2]")]
    public void CreateClausesAreRead(string source, string expected)
    {
        Assert.Equal(expected, Read(source));
    }

    [Theory]
    [InlineData("CREATE TABLE t (a int)", "Table CREATE TABLE t [(a int)]")]
    [InlineData("CREATE TABLE IF NOT EXISTS t (a int)", "Table CREATE TABLE IF NOT EXISTS t [(a int)]")]
    [InlineData("CREATE TABLE a.b (a int) WITH (x = 1)", "Table CREATE TABLE a.b [(a int) WITH (x = 1)]")]
    [InlineData("CREATE TABLE /* a */ t /* b */ (a int)", "Table CREATE TABLE /* a */ t /* b */ [(a int)]")]
    [InlineData("/* a */ CREATE TABLE t (a int)", "None [/* a */] | Table CREATE TABLE t [(a int)]")]
    [InlineData("CREATE TABLE t /*% if (a) { */ (a int) /*% } */", "Table CREATE TABLE t /*% if (a) { */ [(a int) /*% } */]")]
    [InlineData("CREATE TABLE a/*# b */1 (a int)", "Table CREATE TABLE a/*# b */1 [(a int)]")]
    [InlineData("CREATE TABLE t PARTITION OF u (a NOT NULL) FOR VALUES IN (1)", "Table CREATE TABLE t PARTITION OF u [(a NOT NULL) FOR VALUES IN (1)]")]
    [InlineData("CREATE TABLE t ()", "Table CREATE TABLE t [()]")]
    public void ColumnListIsBodyOfTable(string source, string expected)
    {
        Assert.Equal(expected, Read(source));
    }

    [Theory]
    [InlineData("CREATE TABLE t LIKE u", "Definition CREATE [TABLE t LIKE u]")]
    [InlineData("CREATE TABLE t PARTITION OF u FOR VALUES IN (1)", "Definition CREATE [TABLE t PARTITION OF u FOR VALUES IN (1)]")]
    [InlineData("CREATE TABLE t (SELECT 1)", "Definition CREATE [TABLE t (SELECT 1)]")]
    [InlineData("CREATE TABLE t", "Definition CREATE [TABLE t]")]
    [InlineData("CREATE TABLE", "Definition CREATE [TABLE]")]
    [InlineData("CREATE VIEW v", "Definition CREATE [VIEW v]")]
    [InlineData("CREATE VIEW v AS a", "Definition CREATE [VIEW v AS a]")]
    [InlineData("CREATE INDEX i ON t (a) WHERE b = 1", "Definition CREATE [INDEX i ON t (a) WHERE b = 1]")]
    [InlineData("/* a */ CREATE /* b */ INDEX i ON t (a)", "None [/* a */] | Definition CREATE [/* b */ INDEX i ON t (a)]")]
    [InlineData("CREATE INDEX i ON t (a) AS SELECT 1", "Definition CREATE [INDEX i ON t (a) AS SELECT 1]")]
    public void OtherDefinitionsAreOneClause(string source, string expected)
    {
        Assert.Equal(expected, Read(source));
    }

    [Theory]
    [InlineData("CREATE VIEW v AS SELECT 1 WITH CHECK OPTION", "Create CREATE VIEW v AS [] | List SELECT [1] | Inline WITH [CHECK OPTION]")]
    [InlineData("CREATE VIEW v AS SELECT a FROM t WITH CASCADED CHECK OPTION", "Create CREATE VIEW v AS [] | List SELECT [a] | From FROM [t] | Inline WITH [CASCADED CHECK OPTION]")]
    [InlineData("CREATE VIEW v AS SELECT a FROM t WITH LOCAL CHECK OPTION", "Create CREATE VIEW v AS [] | List SELECT [a] | From FROM [t] | Inline WITH [LOCAL CHECK OPTION]")]
    [InlineData("CREATE VIEW v AS SELECT a FROM t WITH READ ONLY", "Create CREATE VIEW v AS [] | List SELECT [a] | From FROM [t] | Inline WITH [READ ONLY]")]
    [InlineData("CREATE VIEW v AS SELECT a FROM t WITH DATA", "Create CREATE VIEW v AS [] | List SELECT [a] | From FROM [t] | Inline WITH [DATA]")]
    [InlineData("CREATE VIEW v AS SELECT a FROM t WITH NO DATA", "Create CREATE VIEW v AS [] | List SELECT [a] | From FROM [t] | Inline WITH [NO DATA]")]
    [InlineData("CREATE TABLE t AS SELECT a FROM u WITH NO DATA", "Create CREATE TABLE t AS [] | List SELECT [a] | From FROM [u] | Inline WITH [NO DATA]")]
    [InlineData("CREATE VIEW v AS SELECT a FROM t WITH (NOLOCK) WITH /* b */ CHECK OPTION /* c */", "Create CREATE VIEW v AS [] | List SELECT [a] | From FROM [t WITH (NOLOCK)] | Inline WITH [/* b */ CHECK OPTION /* c */]")]
    [InlineData("CREATE VIEW v AS (SELECT 1) WITH CHECK OPTION", "Create CREATE VIEW v AS [] | None [(SELECT 1)] | Inline WITH [CHECK OPTION]")]
    [InlineData("CREATE VIEW v AS VALUES (1) WITH NO DATA", "Create CREATE VIEW v AS [] | Values VALUES [(1)] | Inline WITH [NO DATA]")]
    [InlineData("CREATE VIEW v AS SELECT a::timestamp WITH DATA, b FROM t", "Create CREATE VIEW v AS [] | List SELECT [a::timestamp WITH DATA, b] | From FROM [t]")]
    [InlineData("CREATE VIEW v AS SELECT a::timestamp WITH NO DATA, b FROM t", "Create CREATE VIEW v AS [] | List SELECT [a::timestamp WITH NO DATA, b] | From FROM [t]")]
    [InlineData("CREATE VIEW v AS SELECT a WITH CHECK, b WITH READ, c WITH LOCAL, d WITH CASCADED CHECK, e WITH NO, f WITH g", "Create CREATE VIEW v AS [] | List SELECT [a WITH CHECK, b WITH READ, c WITH LOCAL, d WITH CASCADED CHECK, e WITH NO, f WITH g]")]
    [InlineData("SELECT 1 WITH CHECK OPTION", "List SELECT [1 WITH CHECK OPTION]")]
    public void OptionsBehindQueryAreClauses(string source, string expected)
    {
        Assert.Equal(expected, Read(source));
    }

    [Theory]
    [InlineData("SELECT 1 UNION SELECT 2", "List SELECT [1] | SetOperator UNION [] | List SELECT [2]")]
    [InlineData("SELECT 1 UNION ALL SELECT 2", "List SELECT [1] | SetOperator UNION ALL [] | List SELECT [2]")]
    [InlineData("SELECT 1 UNION DISTINCT SELECT 2", "List SELECT [1] | SetOperator UNION DISTINCT [] | List SELECT [2]")]
    [InlineData("SELECT 1 INTERSECT SELECT 2", "List SELECT [1] | SetOperator INTERSECT [] | List SELECT [2]")]
    [InlineData("SELECT 1 INTERSECT ALL SELECT 2", "List SELECT [1] | SetOperator INTERSECT ALL [] | List SELECT [2]")]
    [InlineData("SELECT 1 EXCEPT SELECT 2", "List SELECT [1] | SetOperator EXCEPT [] | List SELECT [2]")]
    [InlineData("SELECT 1 EXCEPT ALL SELECT 2", "List SELECT [1] | SetOperator EXCEPT ALL [] | List SELECT [2]")]
    [InlineData("SELECT 1 MINUS SELECT 2", "List SELECT [1] | SetOperator MINUS [] | List SELECT [2]")]
    [InlineData("SELECT 1 MINUS ALL SELECT 2", "List SELECT [1] | SetOperator MINUS ALL [] | List SELECT [2]")]
    [InlineData("SELECT 1 MINUS DISTINCT SELECT 2", "List SELECT [1] | SetOperator MINUS DISTINCT [] | List SELECT [2]")]
    [InlineData("SELECT 1 MINUS VALUES (2)", "List SELECT [1] | SetOperator MINUS [] | Values VALUES [(2)]")]
    [InlineData("(SELECT 1) UNION (SELECT 2) ORDER BY 1", "None [(SELECT 1)] | SetOperator UNION [(SELECT 2)] | List ORDER BY [1]")]
    [InlineData("SELECT 1 EXCEPT (SELECT 2)", "List SELECT [1] | SetOperator EXCEPT [(SELECT 2)]")]
    [InlineData("SELECT 1 MINUS (SELECT 2)", "List SELECT [1] | SetOperator MINUS [(SELECT 2)]")]
    [InlineData("VALUES (1) UNION ALL VALUES (1)", "Values VALUES [(1)] | SetOperator UNION ALL [] | Values VALUES [(1)]")]
    [InlineData("SELECT * EXCEPT (a) FROM t", "List SELECT [* EXCEPT (a)] | From FROM [t]")]
    [InlineData("SELECT a Minus, b FROM t", "List SELECT [a Minus, b] | From FROM [t]")]
    public void SetOperatorsAreRead(string source, string expected)
    {
        Assert.Equal(expected, Read(source));
    }

    [Theory]
    [InlineData("SELECT t.Limit, Limit, a AS Limit, b Limit, Limit AS c, [Limit] FROM t", "List SELECT [t.Limit, Limit, a AS Limit, b Limit, Limit AS c, [Limit]] | From FROM [t]")]
    [InlineData("SELECT t.Offset, Offset, a AS Offset, b Offset, Offset AS c, [Offset] FROM t", "List SELECT [t.Offset, Offset, a AS Offset, b Offset, Offset AS c, [Offset]] | From FROM [t]")]
    [InlineData("SELECT t.Values, Values, a AS Values, b Values, Values AS c, [Values] FROM t", "List SELECT [t.Values, Values, a AS Values, b Values, Values AS c, [Values]] | From FROM [t]")]
    [InlineData("SELECT t.Window, Window, a AS Window, b Window, Window AS c, [Window] FROM t", "List SELECT [t.Window, Window, a AS Window, b Window, Window AS c, [Window]] | From FROM [t]")]
    [InlineData("SELECT t.Returning, Returning, a AS Returning, b Returning, Returning AS c, [Returning] FROM t", "List SELECT [t.Returning, Returning, a AS Returning, b Returning, Returning AS c, [Returning]] | From FROM [t]")]
    [InlineData("SELECT t.Output, Output, a AS Output, b Output, Output AS c, [Output] FROM t", "List SELECT [t.Output, Output, a AS Output, b Output, Output AS c, [Output]] | From FROM [t]")]
    [InlineData("SELECT t.Option, Option, a AS Option, b Option, Option AS c, [Option] FROM t", "List SELECT [t.Option, Option, a AS Option, b Option, Option AS c, [Option]] | From FROM [t]")]
    [InlineData("SELECT t.Fetch, Fetch, a AS Fetch, b Fetch, Fetch AS c, [Fetch] FROM t", "List SELECT [t.Fetch, Fetch, a AS Fetch, b Fetch, Fetch AS c, [Fetch]] | From FROM [t]")]
    [InlineData("SELECT Limit FROM t", "List SELECT [Limit] | From FROM [t]")]
    [InlineData("SELECT a Offset FROM t", "List SELECT [a Offset] | From FROM [t]")]
    [InlineData("SELECT TOP 5 Limit AS a FROM t", "List SELECT TOP 5 [Limit AS a] | From FROM [t]")]
    [InlineData("SELECT Window(a) AS b FROM t", "List SELECT [Window(a) AS b] | From FROM [t]")]
    [InlineData("SELECT Option(a) FROM t", "List SELECT [Option(a)] | From FROM [t]")]
    [InlineData("SELECT Update, Delete, Merge, Insert FROM t", "List SELECT [Update, Delete, Merge, Insert] | From FROM [t]")]
    [InlineData("SELECT a Update, b Delete, c Merge, d Insert FROM t", "List SELECT [a Update, b Delete, c Merge, d Insert] | From FROM [t]")]
    [InlineData("SELECT TOP 5 Limit = a FROM t", "List SELECT TOP 5 [Limit = a] | From FROM [t]")]
    [InlineData("SELECT a FROM t Output FOR UPDATE", "List SELECT [a] | From FROM [t Output] | Inline FOR [UPDATE]")]
    [InlineData("VALUES (1) Update", "Values VALUES [(1) Update]")]
    [InlineData("DEFAULT VALUES (1)", "None [DEFAULT VALUES (1)]")]
    [InlineData("UPDATE t SET Update = 1", "List UPDATE [t] | List SET [Update = 1]")]
    [InlineData("DELETE FROM Delete WHERE Delete = 1", "List DELETE FROM [Delete] | Condition WHERE [Delete = 1]")]
    [InlineData("MERGE INTO Merge USING u ON Merge = 1", "Merge MERGE INTO [Merge] | Using USING [u ON Merge = 1]")]
    [InlineData("SELECT a FROM t WHERE Limit = 1 AND Offset > 2 ORDER BY Offset", "List SELECT [a] | From FROM [t] | Condition WHERE [Limit = 1 AND Offset > 2] | List ORDER BY [Offset]")]
    [InlineData("SELECT Offset * Limit FROM t", "List SELECT [Offset * Limit] | From FROM [t]")]
    [InlineData("UPDATE t SET Set = 1, Offset = 2, Values = 3 WHERE Output = 4", "List UPDATE [t] | List SET [Set = 1, Offset = 2, Values = 3] | Condition WHERE [Output = 4]")]
    [InlineData("UPDATE Output SET a = 1", "List UPDATE [Output] | List SET [a = 1]")]
    [InlineData("SELECT a FROM Limit LIMIT 1", "List SELECT [a] | From FROM [Limit] | Limit LIMIT [1]")]
    [InlineData("SELECT a FROM t Limit -> 1", "List SELECT [a] | From FROM [t Limit -> 1]")]
    [InlineData("SELECT a FROM t LIMIT + 1", "List SELECT [a] | From FROM [t] | Limit LIMIT [+ 1]")]
    [InlineData("SELECT a FROM t ORDER BY Offset LIMIT 1", "List SELECT [a] | From FROM [t] | List ORDER BY [Offset] | Limit LIMIT [1]")]
    [InlineData("DELETE FROM Output OUTPUT deleted.a", "List DELETE FROM [Output] | List OUTPUT [deleted.a]")]
    [InlineData("SELECT Output FROM t", "List SELECT [Output] | From FROM [t]")]
    [InlineData("SELECT a FROM t JOIN u Offset ON b = c", "List SELECT [a] | From FROM [t] | Join JOIN [u Offset ON b = c]")]
    [InlineData("SELECT High_Priority INTO u FROM t", "List SELECT [High_Priority] | Inline INTO [u] | From FROM [t]")]
    [InlineData("SELECT a FROM t STRAIGHT_JOIN Limit l ON b = c LIMIT 1", "List SELECT [a] | From FROM [t] | Join STRAIGHT_JOIN [Limit l ON b = c] | Limit LIMIT [1]")]
    [InlineData("SELECT a FROM t Hash STRAIGHT_JOIN u ON b = Hash STRAIGHT_JOIN v", "List SELECT [a] | From FROM [t Hash] | Join STRAIGHT_JOIN [u ON b = Hash] | Join STRAIGHT_JOIN [v]")]
    public void KeywordsInNamePositionAreNames(string source, string expected)
    {
        Assert.Equal(expected, Read(source));
    }

    [Theory]
    [InlineData("CROSS JOIN u")]
    [InlineData("EXCEPT SELECT 1")]
    [InlineData("FULL JOIN u ON b = c")]
    [InlineData("GROUP BY a")]
    [InlineData("HAVING a = 1")]
    [InlineData("INNER JOIN u ON b = c")]
    [InlineData("INTERSECT SELECT 1")]
    [InlineData("JOIN u ON b = c")]
    [InlineData("LEFT JOIN u ON b = c")]
    [InlineData("NATURAL JOIN u")]
    [InlineData("ORDER BY a")]
    [InlineData("RIGHT JOIN u ON b = c")]
    [InlineData("UNION SELECT 1")]
    [InlineData("WHERE b = 1")]
    public void AliasesInFrontOfClausesAreNames(string clause)
    {
        Assert.StartsWith("List SELECT [a] | From FROM [t Limit] | ", Read($"SELECT a FROM t Limit {clause}"), StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("AND b")]
    [InlineData("AS b")]
    [InlineData("BETWEEN 1 AND 2")]
    [InlineData("IN (1)")]
    [InlineData("IS NULL")]
    [InlineData("LIKE 'b'")]
    [InlineData("OR b")]
    public void ColumnsInFrontOfOperatorsAreNames(string text)
    {
        Assert.Equal($"List SELECT [High_Priority {text}] | From FROM [t]", Read($"SELECT High_Priority {text} FROM t"));
    }

    [Theory]
    [InlineData("/*% if (a) { */ INSERT INTO t /*% } else { */ INSERT INTO u /*% } */ (b) VALUES (1)", "None [/*% if (a) { */] | Insert INSERT INTO [t /*% } else { */] | Insert INSERT INTO [u /*% } */ (b)] | Values VALUES [(1)]")]
    [InlineData("/*% if (a) { */ UPDATE t /*% } else { */ UPDATE u /*% } */ SET b = 1", "None [/*% if (a) { */] | List UPDATE [t /*% } else { */] | List UPDATE [u /*% } */] | List SET [b = 1]")]
    [InlineData("/*% if (a) { */ DELETE FROM t /*% } else { */ DELETE FROM u /*% } */ WHERE b = 1", "None [/*% if (a) { */] | List DELETE FROM [t /*% } else { */] | List DELETE FROM [u /*% } */] | Condition WHERE [b = 1]")]
    [InlineData("/*% if (a) { */ MERGE INTO t /*% } else { */ MERGE INTO u /*% } */ USING v ON (b = 1)", "None [/*% if (a) { */] | Merge MERGE INTO [t /*% } else { */] | Merge MERGE INTO [u /*% } */] | Using USING [v ON (b = 1)]")]
    [InlineData("/*% if (a) { */ SELECT b /*% } else { */ SELECT c /*% } */ FROM t", "None [/*% if (a) { */] | List SELECT [b /*% } else { */] | List SELECT [c /*% } */] | From FROM [t]")]
    public void BranchesHaveOwnClauses(string source, string expected)
    {
        Assert.Equal(expected, Read(source));
    }

    [Theory]
    [InlineData("SELECT a -- b\r\nFROM t /* c */ WHERE d = 1", "List SELECT [a -- b] | From FROM [t /* c */] | Condition WHERE [d = 1]")]
    [InlineData("GROUP /* a */ BY b", "List GROUP /* a */ BY [b]")]
    [InlineData("SELECT -- a\r\nb", "List SELECT [-- a\r\nb]")]
    [InlineData("/* a */ SELECT b", "None [/* a */] | List SELECT [b]")]
    [InlineData("SELECT a /*% if (b) { */ FROM t /*% } */", "List SELECT [a /*% if (b) { */] | From FROM [t /*% } */]")]
    [InlineData("MERGE INTO t USING u ON (t.a = u.a) WHEN MATCHED THEN -- b\r\n/* c */ DELETE", "Merge MERGE INTO [t] | Using USING [u ON (t.a = u.a)] | When WHEN MATCHED [THEN -- b] | Action [/* c */ DELETE] | None [/* c */] | List DELETE []")]
    [InlineData("MERGE INTO t USING u ON (t.a = u.a) WHEN MATCHED THEN -- b", "Merge MERGE INTO [t] | Using USING [u ON (t.a = u.a)] | When WHEN MATCHED [THEN -- b]")]
    [InlineData("/* a */", "None [/* a */]")]
    public void CommentsStayInClause(string source, string expected)
    {
        Assert.Equal(expected, Read(source));
    }

    [Theory]
    [InlineData("MERGE INTO t USING u ON (t.a = u.a) WHEN MATCHED THEN UPDATE SET a = 1, b = 2 WHERE c = 1 DELETE WHERE d = 1", "List UPDATE [] | List SET [a = 1, b = 2] | Condition WHERE [c = 1] | List DELETE [] | Condition WHERE [d = 1]")]
    [InlineData("MERGE INTO t USING u ON (t.a = u.a) WHEN NOT MATCHED THEN INSERT (a) VALUES (1)", "Insert INSERT [(a)] | Values VALUES [(1)]")]
    [InlineData("MERGE INTO t USING u ON (t.a = u.a) WHEN MATCHED THEN DELETE", "List DELETE []")]
    public void ActionIsReadAsStatement(string source, string expected)
    {
        var nesting = SyntaxSource.Read(source);
        var clauses = new List<SqlClause>();
        ClauseReader.Read(nesting, 0, nesting.Tokens.Length, clauses);
        var action = Assert.Single(clauses, static x => x.Kind == SqlClauseKind.Action);
        var inner = clauses.Skip(clauses.IndexOf(action) + 1).TakeWhile(x => x.Start < action.End);

        Assert.Equal(expected, String.Join(" | ", inner.Select(x => GetText(nesting, x))));
        Assert.Equal(expected, Read(nesting, action.Start, action.End));
    }

    [Fact]
    public void ActionWithoutCodeIsNotRead()
    {
        var nesting = SyntaxSource.Read("MERGE INTO t USING u ON (t.a = u.a) WHEN MATCHED THEN\r\n-- b\r\nWHEN NOT MATCHED THEN");
        var clauses = new List<SqlClause>();
        ClauseReader.Read(nesting, 0, nesting.Tokens.Length, clauses);

        Assert.Equal([SqlClauseKind.Merge, SqlClauseKind.Using, SqlClauseKind.When, SqlClauseKind.When], clauses.Select(static x => x.Kind));
    }

    [Fact]
    public void QueryInParenthesesIsReadAsStatement()
    {
        var nesting = SyntaxSource.Read("SELECT (WITH a AS (SELECT 1) SELECT 2 FROM a) b");

        Assert.Equal("With WITH [a AS (SELECT 1)] | List SELECT [2] | From FROM [a]", Read(nesting, 2, nesting.GetPartner(1).GetValueOrDefault()));
    }

    [Fact]
    public void EmptyRangeHasNoClauses()
    {
        Assert.Empty(Read(string.Empty));
    }

    private static string Read(string source)
    {
        var nesting = SyntaxSource.Read(source);
        return Read(nesting, 0, nesting.Tokens.Length);
    }

    private static string Read(SqlNesting nesting, int start, int end)
    {
        var clauses = new List<SqlClause>();
        ClauseReader.Read(nesting, start, end, clauses);

        var position = start;
        foreach (var clause in clauses)
        {
            Assert.Equal(position, clause.Start);
            Assert.InRange(clause.BodyStart, clause.Start, clause.End);
            position = clause.Kind == SqlClauseKind.Action ? clause.Start : clause.End;
        }

        Assert.Equal(end, position);
        return String.Join(" | ", clauses.Select(x => GetText(nesting, x)));
    }

    private static string GetText(SqlNesting nesting, SqlClause clause)
    {
        var head = SyntaxSource.GetText(nesting, clause.Start, clause.BodyStart);
        var body = SyntaxSource.GetText(nesting, clause.BodyStart, clause.End);
        return head.Length == 0 ? $"{clause.Kind} [{body}]" : $"{clause.Kind} {head} [{body}]";
    }
}
