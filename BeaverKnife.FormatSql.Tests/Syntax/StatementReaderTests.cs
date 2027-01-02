namespace BeaverKnife.FormatSql.Core.Syntax;

public sealed class StatementReaderTests
{
    [Theory]
    [InlineData("SELECT 1; SELECT 2;", "SELECT 1|SELECT 2")]
    [InlineData(";;SELECT 1;;", "SELECT 1")]
    [InlineData("SELECT 1\r\nGO\r\nSELECT 2", "SELECT 1|GO|SELECT 2")]
    [InlineData("SELECT 1\r\n/\r\nSELECT 2", "SELECT 1|/|SELECT 2")]
    [InlineData("SELECT 1\r\nSELECT 2", "SELECT 1|SELECT 2")]
    [InlineData("SELECT 1 SELECT 2", "SELECT 1 SELECT 2")]
    [InlineData("SELECT (1)\r\nSELECT 2", "SELECT (1)|SELECT 2")]
    [InlineData("SELECT CASE WHEN a THEN 1 END\r\nSELECT 2", "SELECT CASE WHEN a THEN 1 END|SELECT 2")]
    [InlineData("(SELECT 1)\r\nSELECT 2", "(SELECT 1)|SELECT 2")]
    [InlineData("SELECT * FROM (\r\nSELECT 1) a", "SELECT * FROM (\r\nSELECT 1) a")]
    [InlineData("SELECT (\r\n1\r\n)\r\nSELECT 2", "SELECT (\r\n1\r\n)|SELECT 2")]
    [InlineData("SELECT (\r\n1) SELECT 2", "SELECT (\r\n1) SELECT 2")]
    [InlineData("SELECT a FROM Key\r\nDELETE FROM t", "SELECT a FROM Key|DELETE FROM t")]
    [InlineData("CREATE TABLE t (a int)\r\nINSERT INTO t VALUES (1)", "CREATE TABLE t (a int)|INSERT INTO t VALUES (1)")]
    [InlineData("CREATE TABLE t (a int) WITH (FILLFACTOR = 80)\r\nINSERT INTO t VALUES (1)", "CREATE TABLE t (a int) WITH (FILLFACTOR = 80)|INSERT INTO t VALUES (1)")]
    [InlineData("SELECT a.\r\nUpdate, b.Set\r\nFROM t", "SELECT a.\r\nUpdate, b.Set\r\nFROM t")]
    [InlineData("SELECT a,\r\nUpdate,\r\nSet FROM t", "SELECT a,\r\nUpdate,\r\nSet FROM t")]
    [InlineData("SELECT a FROM t WHERE b =\r\nReturn", "SELECT a FROM t WHERE b =\r\nReturn")]
    [InlineData("SELECT * FROM t\r\nUSE INDEX (a)", "SELECT * FROM t\r\nUSE INDEX (a)")]
    [InlineData("SELECT * FROM t\r\nUSE KEY (a)", "SELECT * FROM t\r\nUSE KEY (a)")]
    [InlineData("SELECT * FROM t FOR\r\nUPDATE", "SELECT * FROM t FOR\r\nUPDATE")]
    [InlineData("SELECT * FROM t FOR UPDATE\r\nSELECT 2", "SELECT * FROM t FOR UPDATE|SELECT 2")]
    [InlineData("SELECT * FROM t FOR UPDATE\r\nCREATE TABLE u AS SELECT 1", "SELECT * FROM t FOR UPDATE|CREATE TABLE u AS SELECT 1")]
    [InlineData("SELECT * FROM t ORDER BY Offset\r\nSELECT 2", "SELECT * FROM t ORDER BY Offset|SELECT 2")]
    [InlineData("COPY t FROM stdin;\r\n1;2\r\n\\.\r\nSELECT 2", "COPY t FROM stdin|1;2\r\n\\.|SELECT 2")]
    public void StatementsAreSplit(string source, string expected)
    {
        AssertStatements(source, expected);
    }

    [Theory]
    [InlineData("CREATE TABLE\r\nIF NOT EXISTS t (a int)")]
    [InlineData("CREATE VIEW\r\nIF NOT EXISTS v AS SELECT 1")]
    [InlineData("CREATE INDEX\r\nIF NOT EXISTS i ON t (a)")]
    [InlineData("CREATE INDEX CONCURRENTLY\r\nIF NOT EXISTS i ON t (a)")]
    [InlineData("CREATE TABLE t (a int) ON COMMIT\r\nDELETE ROWS")]
    [InlineData("CREATE TABLE t (a int) ON COMMIT -- a\r\nDROP")]
    [InlineData("CREATE UNIQUE\r\nINDEX i ON t (a)\r\nWHERE b = 1")]
    [InlineData("CREATE TABLE t\r\n(a int)\r\nWITH (x = 1)")]
    [InlineData("CREATE VIEW v AS SELECT 1\r\nWITH CHECK OPTION")]
    public void WordsOfDefinitionStartNoStatement(string source)
    {
        AssertStatements(source, source);
    }

    [Theory]
    [InlineData("CREATE TABLE t (a int)\r\nIF @a = 1 SELECT 2", "CREATE TABLE t (a int)|IF @a = 1 SELECT 2")]
    [InlineData("CREATE TABLE t (a int) ON COMMIT DROP\r\nDROP TABLE u", "CREATE TABLE t (a int) ON COMMIT DROP|DROP TABLE u")]
    [InlineData("CREATE TABLE t (a int)\r\nDELETE FROM t", "CREATE TABLE t (a int)|DELETE FROM t")]
    [InlineData("CREATE INDEX i ON t (a)\r\nWHERE b = 1\r\nCREATE INDEX j ON t (b)", "CREATE INDEX i ON t (a)\r\nWHERE b = 1|CREATE INDEX j ON t (b)")]
    [InlineData("INSERT INTO Commit\r\nDELETE FROM t", "INSERT INTO Commit|DELETE FROM t")]
    [InlineData("SELECT a FROM Concurrently\r\nIF @a = 1 SELECT 2", "SELECT a FROM Concurrently|IF @a = 1 SELECT 2")]
    public void StatementsBehindDefinitionAreSplit(string source, string expected)
    {
        AssertStatements(source, expected);
    }

    [Theory]
    [InlineData("INSERT INTO t VALUES (1)")]
    [InlineData("UPDATE t SET a = 1")]
    [InlineData("DELETE FROM t")]
    [InlineData("MERGE INTO t USING a ON 1 = 1")]
    [InlineData("CREATE TABLE t (a int)")]
    [InlineData("ALTER TABLE t ADD a int")]
    [InlineData("DROP TABLE t")]
    [InlineData("TRUNCATE TABLE t")]
    [InlineData("GRANT SELECT ON t TO a")]
    [InlineData("REVOKE SELECT ON t FROM a")]
    [InlineData("DENY SELECT ON t TO a")]
    [InlineData("DECLARE @a int")]
    [InlineData("SET @a = 1")]
    [InlineData("EXEC p")]
    [InlineData("EXECUTE p")]
    [InlineData("IF @a = 1 SELECT 2")]
    [InlineData("WHILE @a = 1 SELECT 2")]
    [InlineData("BEGIN SELECT 2 END")]
    [InlineData("RETURN")]
    [InlineData("PRINT 'a'")]
    [InlineData("RAISERROR('a', 16, 1)")]
    [InlineData("THROW 50000, 'a', 1")]
    [InlineData("COMMIT")]
    [InlineData("ROLLBACK")]
    [InlineData("USE a")]
    public void StatementStartsAtLineStart(string statement)
    {
        AssertStatements($"SELECT 1\r\n{statement}", $"SELECT 1|{statement}");
    }

    [Theory]
    [InlineData("SELECT 1\r\nUNION\r\nSELECT 2", "SELECT 1\r\nUNION\r\nSELECT 2")]
    [InlineData("SELECT 1\r\nUNION ALL\r\nSELECT 2", "SELECT 1\r\nUNION ALL\r\nSELECT 2")]
    [InlineData("SELECT 1\r\nINTERSECT\r\nSELECT 2", "SELECT 1\r\nINTERSECT\r\nSELECT 2")]
    [InlineData("SELECT 1\r\nEXCEPT\r\nSELECT 2", "SELECT 1\r\nEXCEPT\r\nSELECT 2")]
    [InlineData("SELECT 1\r\nMINUS\r\nSELECT 2", "SELECT 1\r\nMINUS\r\nSELECT 2")]
    [InlineData("INSERT INTO t\r\nSELECT 1\r\nSELECT 2", "INSERT INTO t\r\nSELECT 1|SELECT 2")]
    [InlineData("SELECT 1 FROM t JOIN u ON\r\nIF(a, b, c) = 1\r\nSELECT 2", "SELECT 1 FROM t JOIN u ON\r\nIF(a, b, c) = 1|SELECT 2")]
    [InlineData("SELECT 1 FROM t JOIN u ON -- a\r\nTRUNCATE(a, 0) = 1", "SELECT 1 FROM t JOIN u ON -- a\r\nTRUNCATE(a, 0) = 1")]
    [InlineData("MERGE INTO t USING u ON\r\nINSERT(a, 1, 2, 'b') = c", "MERGE INTO t USING u ON\r\nINSERT(a, 1, 2, 'b') = c")]
    [InlineData("SELECT 1 WHERE a XOR\r\nIF(a, b, c)", "SELECT 1 WHERE a XOR\r\nIF(a, b, c)")]
    [InlineData("SELECT 1 WHERE a DIV\r\nIF(a, b, c) = 1", "SELECT 1 WHERE a DIV\r\nIF(a, b, c) = 1")]
    [InlineData("SELECT 1 WHERE a MOD\r\nIF(a, b, c) = 1", "SELECT 1 WHERE a MOD\r\nIF(a, b, c) = 1")]
    [InlineData("SELECT 1 WHERE a REGEXP\r\nIF(a, b, c)", "SELECT 1 WHERE a REGEXP\r\nIF(a, b, c)")]
    [InlineData("SELECT 1 WHERE a RLIKE\r\nIF(a, b, c)", "SELECT 1 WHERE a RLIKE\r\nIF(a, b, c)")]
    [InlineData("SELECT 1 WHERE a ILIKE\r\nIF(a, b, c)", "SELECT 1 WHERE a ILIKE\r\nIF(a, b, c)")]
    [InlineData("INSERT INTO t (a)\r\nSELECT 1\r\nSELECT 2", "INSERT INTO t (a)\r\nSELECT 1|SELECT 2")]
    [InlineData("INSERT INTO t WITH (TABLOCK)\r\nSELECT 1\r\nSELECT 2", "INSERT INTO t WITH (TABLOCK)\r\nSELECT 1|SELECT 2")]
    [InlineData("INSERT INTO t\r\n(SELECT 1)\r\nSELECT 2", "INSERT INTO t\r\n(SELECT 1)|SELECT 2")]
    [InlineData("INSERT INTO t\r\nEXEC p\r\nSELECT 2", "INSERT INTO t\r\nEXEC p|SELECT 2")]
    [InlineData("INSERT INTO t\r\nEXECUTE p\r\nSELECT 2", "INSERT INTO t\r\nEXECUTE p|SELECT 2")]
    [InlineData("INSERT INTO t WITH (TABLOCK)\r\nEXEC p\r\nSELECT 2", "INSERT INTO t WITH (TABLOCK)\r\nEXEC p|SELECT 2")]
    [InlineData("INSERT INTO t\r\nSET a = 1\r\nSELECT 2", "INSERT INTO t\r\nSET a = 1|SELECT 2")]
    [InlineData("INSERT INTO t\r\nVALUES (1)\r\nSELECT 2", "INSERT INTO t\r\nVALUES (1)|SELECT 2")]
    [InlineData("INSERT INTO t DEFAULT VALUES\r\nSELECT 2", "INSERT INTO t DEFAULT VALUES|SELECT 2")]
    [InlineData("INSERT INTO t WITH a AS (SELECT 1)\r\nSELECT 1\r\nSELECT 2", "INSERT INTO t WITH a AS (SELECT 1)\r\nSELECT 1|SELECT 2")]
    [InlineData("INSERT INTO t VALUES (1) ON CONFLICT (a) DO\r\nUPDATE\r\nSET a = 1\r\nSELECT 2", "INSERT INTO t VALUES (1) ON CONFLICT (a) DO\r\nUPDATE\r\nSET a = 1|SELECT 2")]
    [InlineData("INSERT INTO t VALUES (1) ON DUPLICATE KEY\r\nUPDATE a = 1\r\nSELECT 2", "INSERT INTO t VALUES (1) ON DUPLICATE KEY\r\nUPDATE a = 1|SELECT 2")]
    [InlineData("UPDATE t\r\nSET a = 1\r\nSELECT 2", "UPDATE t\r\nSET a = 1|SELECT 2")]
    [InlineData("UPDATE t SET a = 1\r\nSET NOCOUNT ON", "UPDATE t SET a = 1|SET NOCOUNT ON")]
    [InlineData("WITH a AS (SELECT 1)\r\nSELECT 1\r\nSELECT 2", "WITH a AS (SELECT 1)\r\nSELECT 1|SELECT 2")]
    [InlineData("WITH a AS (SELECT 1)\r\nINSERT INTO t\r\nSELECT 1\r\nSELECT 2", "WITH a AS (SELECT 1)\r\nINSERT INTO t\r\nSELECT 1|SELECT 2")]
    [InlineData("WITH a AS (SELECT 1)\r\nINSERT INTO t\r\n(SELECT 1)\r\nSELECT 2", "WITH a AS (SELECT 1)\r\nINSERT INTO t\r\n(SELECT 1)|SELECT 2")]
    [InlineData("WITH a AS (SELECT 1)\r\nUPDATE t\r\nSET a = 1\r\nSET NOCOUNT ON", "WITH a AS (SELECT 1)\r\nUPDATE t\r\nSET a = 1|SET NOCOUNT ON")]
    [InlineData("WITH a AS (SELECT 1)\r\nDELETE FROM t\r\nDELETE FROM u", "WITH a AS (SELECT 1)\r\nDELETE FROM t|DELETE FROM u")]
    [InlineData("WITH a AS (SELECT 1)\r\nMERGE INTO t USING a ON 1 = 1 WHEN MATCHED THEN\r\nDELETE\r\nDELETE FROM u", "WITH a AS (SELECT 1)\r\nMERGE INTO t USING a ON 1 = 1 WHEN MATCHED THEN\r\nDELETE|DELETE FROM u")]
    [InlineData("MERGE INTO t USING a ON 1 = 1 WHEN MATCHED THEN\r\nUPDATE SET a = 1\r\nWHEN NOT MATCHED THEN\r\nINSERT (a) VALUES (1)\r\nSELECT 2", "MERGE INTO t USING a ON 1 = 1 WHEN MATCHED THEN\r\nUPDATE SET a = 1\r\nWHEN NOT MATCHED THEN\r\nINSERT (a) VALUES (1)|SELECT 2")]
    [InlineData("MERGE INTO t USING a ON 1 = 1 WHEN MATCHED THEN UPDATE\r\nSET a = 1\r\nDELETE WHERE b = 1\r\nSELECT 2", "MERGE INTO t USING a ON 1 = 1 WHEN MATCHED THEN UPDATE\r\nSET a = 1\r\nDELETE WHERE b = 1|SELECT 2")]
    [InlineData("WITH a AS (SELECT 1)\r\nMERGE INTO t USING a ON 1 = 1 WHEN MATCHED THEN UPDATE SET a = 1\r\nDELETE WHERE b = 1\r\nSELECT 2", "WITH a AS (SELECT 1)\r\nMERGE INTO t USING a ON 1 = 1 WHEN MATCHED THEN UPDATE SET a = 1\r\nDELETE WHERE b = 1|SELECT 2")]
    [InlineData("CREATE VIEW v AS\r\nSELECT 1\r\nSELECT 2", "CREATE VIEW v AS\r\nSELECT 1|SELECT 2")]
    [InlineData("CREATE VIEW v AS WITH a AS (SELECT 1)\r\nSELECT 1\r\nSELECT 2", "CREATE VIEW v AS WITH a AS (SELECT 1)\r\nSELECT 1|SELECT 2")]
    [InlineData("CREATE TABLE t AS\r\nSELECT 1\r\nSELECT 2", "CREATE TABLE t AS\r\nSELECT 1|SELECT 2")]
    public void ExpectedWordContinuesStatement(string source, string expected)
    {
        AssertStatements(source, expected);
    }

    [Theory]
    [InlineData("IF @a = 1\r\nSELECT 1; SELECT 2", "IF @a = 1\r\nSELECT 1|SELECT 2")]
    [InlineData("DECLARE c CURSOR FOR\r\nSELECT 1; SELECT 2", "DECLARE c CURSOR FOR\r\nSELECT 1|SELECT 2")]
    [InlineData("DECLARE\r\na int\r\nSELECT 1; SELECT 2", "DECLARE\r\na int\r\nSELECT 1|SELECT 2")]
    [InlineData("ALTER TABLE t\r\nDROP COLUMN a; SELECT 2", "ALTER TABLE t\r\nDROP COLUMN a|SELECT 2")]
    [InlineData("GRANT\r\nSELECT ON t TO a; SELECT 2", "GRANT\r\nSELECT ON t TO a|SELECT 2")]
    [InlineData("BEGIN\r\nSELECT 1; SELECT 2", "BEGIN\r\nSELECT 1|SELECT 2")]
    [InlineData("DROP TABLE t\r\nGO\r\nSELECT 2", "DROP TABLE t|GO|SELECT 2")]
    [InlineData("IF a = 1\r\nBEGIN\r\nSELECT 1;\r\nSELECT 2;\r\nEND; SELECT 3", "IF a = 1\r\nBEGIN\r\nSELECT 1;\r\nSELECT 2;\r\nEND|SELECT 3")]
    [InlineData("BEGIN TRAN; SELECT 1; COMMIT", "BEGIN TRAN|SELECT 1|COMMIT")]
    [InlineData("DO $$ BEGIN SELECT 1; END $$; SELECT 2", "DO $$ BEGIN SELECT 1; END $$|SELECT 2")]
    [InlineData("UPDATE STATISTICS t\r\nSELECT 1; SELECT 2", "UPDATE STATISTICS t\r\nSELECT 1|SELECT 2")]
    [InlineData("ALTER VIEW v AS\r\nSELECT 1; SELECT 2", "ALTER VIEW v AS\r\nSELECT 1|SELECT 2")]
    [InlineData("CREATE RULE r AS ON UPDATE TO Package DO INSTEAD NOTHING; SELECT 2", "CREATE RULE r AS ON UPDATE TO Package DO INSTEAD NOTHING|SELECT 2")]
    [InlineData("CREATE CAST (a AS b) WITH FUNCTION f(a) AS IMPLICIT; SELECT 2", "CREATE CAST (a AS b) WITH FUNCTION f(a) AS IMPLICIT|SELECT 2")]
    [InlineData("CREATE STREAM s (Package int) AS SELECT 1; SELECT 2", "CREATE STREAM s (Package int) AS SELECT 1|SELECT 2")]
    public void KeptStatementEndsAtSemicolonOrToolLine(string source, string expected)
    {
        AssertStatements(source, expected);
    }

    [Theory]
    [InlineData("SET NOCOUNT ON\r\nSELECT 1", "SET NOCOUNT ON|SELECT 1")]
    [InlineData("SET IDENTITY_INSERT t ON\r\nINSERT INTO t VALUES (1)\r\nSET IDENTITY_INSERT t OFF", "SET IDENTITY_INSERT t ON|INSERT INTO t VALUES (1)|SET IDENTITY_INSERT t OFF")]
    [InlineData("USE a\r\nSELECT 1", "USE a|SELECT 1")]
    [InlineData("PRINT 'a'\r\nSELECT 1", "PRINT 'a'|SELECT 1")]
    [InlineData("TRUNCATE TABLE t\r\nINSERT INTO t VALUES (1)", "TRUNCATE TABLE t|INSERT INTO t VALUES (1)")]
    [InlineData("DROP TABLE t\r\nCREATE TABLE t (a int)", "DROP TABLE t|CREATE TABLE t (a int)")]
    [InlineData("COMMIT\r\nSELECT 1", "COMMIT|SELECT 1")]
    [InlineData("ROLLBACK TRAN\r\nSELECT 1", "ROLLBACK TRAN|SELECT 1")]
    [InlineData("BEGIN TRAN\r\nUPDATE t SET a = 1\r\nCOMMIT", "BEGIN TRAN|UPDATE t SET a = 1|COMMIT")]
    [InlineData("BEGIN TRANSACTION\r\nSELECT 1", "BEGIN TRANSACTION|SELECT 1")]
    [InlineData("DECLARE @a int\r\nSET @a = 1\r\nSELECT @a", "DECLARE @a int|SET @a = 1|SELECT @a")]
    [InlineData("DECLARE @a int,\r\n@b int\r\nIF @a = 1 SELECT 2", "DECLARE @a int,\r\n@b int|IF @a = 1 SELECT 2")]
    [InlineData("EXEC p\r\n@a = 1,\r\n@b = 2\r\nSELECT 1", "EXEC p\r\n@a = 1,\r\n@b = 2|SELECT 1")]
    [InlineData("EXECUTE p\r\nSELECT 1", "EXECUTE p|SELECT 1")]
    [InlineData("PRINT 'a' -- b\r\n-- c\r\nSELECT 1", "PRINT 'a' -- b|-- c\r\nSELECT 1")]
    [InlineData("SET a = 1\r\n/*% if (b) { */\r\nSELECT 1\r\n/*% } */", "SET a = 1|/*% if (b) { */\r\nSELECT 1\r\n/*% } */")]
    public void ShortKeptStatementEndsAtNextLineStart(string source, string expected)
    {
        AssertStatements(source, expected);
    }

    [Theory]
    [InlineData("SET @a = 1 SELECT 2")]
    [InlineData("SET @a =\r\nSELECT 2")]
    [InlineData("SET @a =\r\n(SELECT 2)")]
    [InlineData("SET @a = CURSOR FOR\r\nSELECT 2")]
    [InlineData("SET @a = 1,\r\nSET = 2")]
    [InlineData("DROP TABLE t,\r\nUse")]
    [InlineData("DECLARE @a TABLE (\r\nUpdate int\r\n)")]
    [InlineData("EXEC p @a =\r\nSELECT")]
    public void ShortKeptStatementContinues(string source)
    {
        AssertStatements(source, source);
    }

    [Theory]
    [InlineData("CREATE PROCEDURE p AS\r\nSELECT 1;\r\nSELECT 2\r\nGO\r\nSELECT 3", "CREATE PROCEDURE p AS\r\nSELECT 1;\r\nSELECT 2|GO|SELECT 3")]
    [InlineData("CREATE PROC p AS BEGIN SELECT 1; END; SELECT 2", "CREATE PROC p AS BEGIN SELECT 1; END; SELECT 2")]
    [InlineData("create proc p as select 1;\r\ngo\r\nselect 2", "create proc p as select 1;|go|select 2")]
    [InlineData("CREATE PROCEDURE p", "CREATE PROCEDURE p")]
    [InlineData("CREATE PROCEDURE p AS", "CREATE PROCEDURE p AS")]
    [InlineData("CREATE PROCEDURE p\r\nGO\r\nSELECT 1 AS a; SELECT 2", "CREATE PROCEDURE p|GO|SELECT 1 AS a|SELECT 2")]
    [InlineData("CREATE PROCEDURE Begin AS SELECT 1; SELECT 2\r\nGO", "CREATE PROCEDURE Begin AS SELECT 1; SELECT 2|GO")]
    [InlineData("CREATE OR ALTER PROCEDURE p (@a AS int = 1) AS SELECT 1; SELECT 2\r\nGO", "CREATE OR ALTER PROCEDURE p (@a AS int = 1) AS SELECT 1; SELECT 2|GO")]
    [InlineData("ALTER PROCEDURE p AS SELECT 1; SELECT 2\r\nGO\r\nSELECT 3", "ALTER PROCEDURE p AS SELECT 1; SELECT 2|GO|SELECT 3")]
    [InlineData("ALTER FUNCTION f() OWNER TO a; SELECT 2", "ALTER FUNCTION f() OWNER TO a|SELECT 2")]
    [InlineData("CREATE FUNCTION f() RETURNS int AS BEGIN RETURN 1; END; SELECT 2\r\nGO", "CREATE FUNCTION f() RETURNS int AS BEGIN RETURN 1; END; SELECT 2|GO")]
    [InlineData("CREATE FUNCTION f() RETURNS int AS $$ SELECT 1; $$ LANGUAGE sql; SELECT 2", "CREATE FUNCTION f() RETURNS int AS $$ SELECT 1; $$ LANGUAGE sql|SELECT 2")]
    [InlineData("CREATE FUNCTION f() RETURNS int AS 'SELECT 1;' LANGUAGE sql; SELECT 2", "CREATE FUNCTION f() RETURNS int AS 'SELECT 1;' LANGUAGE sql|SELECT 2")]
    [InlineData("CREATE FUNCTION f() RETURNS int LANGUAGE sql AS -- a\r\n$$ SELECT 1; $$; SELECT 2", "CREATE FUNCTION f() RETURNS int LANGUAGE sql AS -- a\r\n$$ SELECT 1; $$|SELECT 2")]
    [InlineData("CREATE FUNCTION f() RETURNS int RETURN 1; SELECT 2", "CREATE FUNCTION f() RETURNS int RETURN 1|SELECT 2")]
    [InlineData("CREATE PROCEDURE p()\r\nBEGIN\r\nSELECT 1;\r\nEND;\r\nSELECT 2", "CREATE PROCEDURE p()\r\nBEGIN\r\nSELECT 1;\r\nEND|SELECT 2")]
    [InlineData("CREATE FUNCTION f(a int) RETURNS int DETERMINISTIC BEGIN IF a THEN RETURN 1; END IF; RETURN 2; END; SELECT 2", "CREATE FUNCTION f(a int) RETURNS int DETERMINISTIC BEGIN IF a THEN RETURN 1; END IF; RETURN 2; END|SELECT 2")]
    [InlineData("CREATE TRIGGER r AFTER INSERT ON t BEGIN UPDATE u SET a = 1; END; SELECT 2", "CREATE TRIGGER r AFTER INSERT ON t BEGIN UPDATE u SET a = 1; END|SELECT 2")]
    [InlineData("CREATE TRIGGER r AFTER UPDATE ON t WHEN NEW.a IS NOT NULL BEGIN DELETE FROM u; END; SELECT 2", "CREATE TRIGGER r AFTER UPDATE ON t WHEN NEW.a IS NOT NULL BEGIN DELETE FROM u; END|SELECT 2")]
    [InlineData("CREATE TRIGGER r BEFORE UPDATE ON t FOR EACH ROW WHEN (NEW.a IS NULL) EXECUTE FUNCTION f(); SELECT 2", "CREATE TRIGGER r BEFORE UPDATE ON t FOR EACH ROW WHEN (NEW.a IS NULL) EXECUTE FUNCTION f()|SELECT 2")]
    [InlineData("CREATE TRIGGER r AFTER INSERT ON t REFERENCING NEW TABLE AS n FOR EACH STATEMENT EXECUTE FUNCTION f(); SELECT 2", "CREATE TRIGGER r AFTER INSERT ON t REFERENCING NEW TABLE AS n FOR EACH STATEMENT EXECUTE FUNCTION f()|SELECT 2")]
    [InlineData("CREATE TRIGGER r ON t AFTER INSERT AS SELECT 1; SELECT 2\r\nGO", "CREATE TRIGGER r ON t AFTER INSERT AS SELECT 1; SELECT 2|GO")]
    [InlineData("CREATE OR REPLACE TRIGGER r BEFORE INSERT ON t FOR EACH ROW BEGIN NULL; END;\r\n/\r\nSELECT 2", "CREATE OR REPLACE TRIGGER r BEFORE INSERT ON t FOR EACH ROW BEGIN NULL; END|/|SELECT 2")]
    [InlineData("CREATE OR REPLACE PROCEDURE p IS a int; BEGIN NULL; END;\r\n/\r\nSELECT 2", "CREATE OR REPLACE PROCEDURE p IS a int; BEGIN NULL; END;|/|SELECT 2")]
    [InlineData("CREATE PACKAGE p AS PROCEDURE a; END;\r\n/\r\nSELECT 2", "CREATE PACKAGE p AS PROCEDURE a; END;|/|SELECT 2")]
    [InlineData("CREATE PACKAGE BODY p IS PROCEDURE a IS BEGIN NULL; END; END;\r\n/", "CREATE PACKAGE BODY p IS PROCEDURE a IS BEGIN NULL; END; END;|/")]
    [InlineData("CREATE TYPE BODY b AS MEMBER FUNCTION a RETURN int IS BEGIN RETURN 1; END; END;\r\n/", "CREATE TYPE BODY b AS MEMBER FUNCTION a RETURN int IS BEGIN RETURN 1; END; END;|/")]
    [InlineData("CREATE TYPE b AS (a int); SELECT 2", "CREATE TYPE b AS (a int)|SELECT 2")]
    [InlineData("CREATE PROCEDURE p AS SELECT 1\r\n:setvar a b\r\nSELECT 2\r\nGO", "CREATE PROCEDURE p AS SELECT 1\r\n:setvar a b\r\nSELECT 2|GO")]
    public void ProceduresAreKept(string source, string expected)
    {
        AssertStatements(source, expected);
        Assert.Equal(SqlStatementKind.Other, Read(SyntaxSource.Read(source))[0].Kind);
    }

    [Theory]
    [InlineData("SELECT 1 -- a\r\nSELECT 2", "SELECT 1 -- a|SELECT 2")]
    [InlineData("SELECT 1\r\n-- a\r\nSELECT 2", "SELECT 1|-- a\r\nSELECT 2")]
    [InlineData("SELECT 1 -- a\r\n-- b\r\n/* c */ SELECT 2", "SELECT 1 -- a|-- b\r\n/* c */ SELECT 2")]
    [InlineData("SELECT 1 /* a */ SELECT 2", "SELECT 1 /* a */ SELECT 2")]
    [InlineData("SELECT 1; -- a\r\nSELECT 2", "SELECT 1|-- a\r\nSELECT 2")]
    [InlineData("-- a", "-- a")]
    [InlineData("SELECT 1;\r\n-- a", "SELECT 1|-- a")]
    [InlineData("-- a\r\nGO\r\nSELECT 1", "-- a|GO|SELECT 1")]
    [InlineData("-- a\r\n; SELECT 1", "-- a|SELECT 1")]
    [InlineData("SELECT 1; /*% } */", "SELECT 1|/*% } */")]
    [InlineData("/*% if (a) { */\r\nSELECT 1\r\n/*% } else { */\r\nSELECT 2\r\n/*% } */", "/*% if (a) { */\r\nSELECT 1|/*% } else { */\r\nSELECT 2\r\n/*% } */")]
    [InlineData("SELECT 1 /*% } */\r\n/*% if (a) { */ SELECT 2", "SELECT 1 /*% } */|/*% if (a) { */ SELECT 2")]
    [InlineData("SELECT 1\r\n/*% if (a) { */\r\nUNION ALL\r\nSELECT 2\r\n/*% } */", "SELECT 1\r\n/*% if (a) { */\r\nUNION ALL\r\nSELECT 2\r\n/*% } */")]
    [InlineData("UPDATE t\r\n/*% if (a) { */\r\nSET a = 1\r\n/*% } else { */\r\nSET a = 2\r\n/*% } */\r\nWHERE b = 1", "UPDATE t\r\n/*% if (a) { */\r\nSET a = 1\r\n/*% } else { */\r\nSET a = 2\r\n/*% } */\r\nWHERE b = 1")]
    [InlineData("UPDATE t SET a = 1\r\nSET a = 2", "UPDATE t SET a = 1|SET a = 2")]
    [InlineData("UPDATE t SET a = 1 -- b\r\nSET a = 2", "UPDATE t SET a = 1 -- b|SET a = 2")]
    public void CommentsBelongToStatement(string source, string expected)
    {
        AssertStatements(source, expected);
    }

    [Theory]
    [InlineData("SELECT 1\r\n/*% if (a) { */\r\nFROM t\r\n/*% } */\r\nSELECT 2", "SELECT 1\r\n/*% if (a) { */\r\nFROM t\r\n/*% } */|SELECT 2")]
    [InlineData("SELECT 1 /*% if (a) { */ FROM t\r\n/*% } */ SELECT 2", "SELECT 1 /*% if (a) { */ FROM t\r\n/*% } */|SELECT 2")]
    [InlineData("SELECT 1 /*% if (a) { */ FROM t\r\n-- b\r\n/*% } */ -- c\r\n-- d\r\nSELECT 2", "SELECT 1 /*% if (a) { */ FROM t\r\n-- b\r\n/*% } */ -- c|-- d\r\nSELECT 2")]
    [InlineData("SELECT 1 /*% if (a) { */ FROM t\r\n/*% } */ /* b */ SELECT 2", "SELECT 1 /*% if (a) { */ FROM t\r\n/*% } */|/* b */ SELECT 2")]
    [InlineData("SELECT 1 /*% if (a) { */ FROM t\r\n/*% } else { */\r\nSELECT 2\r\n/*% } */", "SELECT 1 /*% if (a) { */ FROM t\r\n/*% } else { */|SELECT 2\r\n/*% } */")]
    [InlineData("SELECT (1 /*% if (a) { */)\r\n/*% } */\r\nSELECT 2", "SELECT (1 /*% if (a) { */)\r\n/*% } */|SELECT 2")]
    [InlineData("/*% if (a) { */\r\nSELECT 1 /*% if (b) { */ FROM t\r\n/*% } */\r\n/*% } */\r\nSELECT 2", "/*% if (a) { */\r\nSELECT 1 /*% if (b) { */ FROM t\r\n/*% } */|/*% } */\r\nSELECT 2")]
    [InlineData("SELECT 1 /*% if (a) { */ FROM t\r\n/*% if (b) { */\r\n/*% } else { */\r\n/*% } */\r\n/*% } */\r\nSELECT 2", "SELECT 1 /*% if (a) { */ FROM t\r\n/*% if (b) { */\r\n/*% } else { */\r\n/*% } */\r\n/*% } */|SELECT 2")]
    [InlineData("SELECT 1 /*% if (a) { */ FROM t /*% } */\r\n/*% } */\r\nSELECT 2", "SELECT 1 /*% if (a) { */ FROM t /*% } */|/*% } */\r\nSELECT 2")]
    [InlineData("SELECT 1\r\n/*% if (a) { */\r\n/*% } */\r\nSELECT 2", "SELECT 1|/*% if (a) { */\r\n/*% } */\r\nSELECT 2")]
    [InlineData("SELECT 1 /*% if (a) { */\r\nSELECT 2 /*% } */", "SELECT 1|/*% if (a) { */\r\nSELECT 2 /*% } */")]
    [InlineData("SELECT 1 /* b */ /*% if (a) { */ -- c\r\nSELECT 2 /*% } */", "SELECT 1 /* b */|/*% if (a) { */ -- c\r\nSELECT 2 /*% } */")]
    [InlineData("SELECT 1 /*% if (a) { */ /*% if (b) { */\r\nSELECT 2", "SELECT 1|/*% if (a) { */ /*% if (b) { */\r\nSELECT 2")]
    [InlineData("SELECT 1 /*% if (a) { */ FROM t /*% if (b) { */\r\nSELECT 2", "SELECT 1 /*% if (a) { */ FROM t|/*% if (b) { */\r\nSELECT 2")]
    [InlineData("SELECT 1 /*% if (a) { */ FROM t /*% } */ /*% if (b) { */\r\nSELECT 2", "SELECT 1 /*% if (a) { */ FROM t /*% } */|/*% if (b) { */\r\nSELECT 2")]
    [InlineData("SELECT 1 /*% if (a) { */ /*% } */\r\nSELECT 2", "SELECT 1 /*% if (a) { */ /*% } */|SELECT 2")]
    [InlineData("SELECT 1 /*% var a = 1; */\r\nSELECT 2", "SELECT 1 /*% var a = 1; */|SELECT 2")]
    public void DirectivesBelongToStatementOfBranch(string source, string expected)
    {
        AssertStatements(source, expected);
    }

    [Theory]
    [InlineData("SELECT 1;\r\n-- @formatter:off\r\nSELECT 2; SELECT (3;\r\n-- @formatter:on\r\nSELECT 4", "SELECT 1|-- @formatter:off\r\nSELECT 2; SELECT (3;\r\n-- @formatter:on\r\nSELECT 4")]
    [InlineData("SELECT 1\r\n-- @formatter:off\r\nSELECT 2;\r\n-- @formatter:on\r\nSELECT 4", "SELECT 1\r\n-- @formatter:off\r\nSELECT 2;|-- @formatter:on\r\nSELECT 4")]
    [InlineData("SELECT 1,\r\n-- @formatter:off\r\n2,  3,\r\n-- @formatter:on\r\n4; SELECT 5", "SELECT 1,\r\n-- @formatter:off\r\n2,  3,\r\n-- @formatter:on\r\n4|SELECT 5")]
    [InlineData("DROP TABLE t\r\n-- @formatter:off\r\nSELECT 2;\r\n-- @formatter:on\r\nSELECT 4", "DROP TABLE t\r\n-- @formatter:off\r\nSELECT 2;|-- @formatter:on\r\nSELECT 4")]
    [InlineData("-- @formatter:off\r\nSELECT 2", "-- @formatter:off\r\nSELECT 2")]
    [InlineData("CREATE TABLE\r\n-- @formatter:off\r\na\r\n-- @formatter:on\r\nIF NOT EXISTS t (a int)", "CREATE TABLE\r\n-- @formatter:off\r\na\r\n-- @formatter:on\r\nIF NOT EXISTS t (a int)")]
    [InlineData("SELECT 1 -- a;\r\nFROM b; SELECT 2", "SELECT 1 -- a;\r\nFROM b|SELECT 2")]
    public void ExcludedRangeIsReadAsComment(string source, string expected)
    {
        AssertStatements(source, expected);
    }

    [Theory]
    [InlineData("SELECT 1", SqlStatementKind.Dml)]
    [InlineData("select 1", SqlStatementKind.Dml)]
    [InlineData("INSERT INTO t VALUES (1)", SqlStatementKind.Dml)]
    [InlineData("INSERT First (a) VALUES (1)", SqlStatementKind.Dml)]
    [InlineData("INSERT All SELECT 1", SqlStatementKind.Dml)]
    [InlineData("UPDATE t SET a = 1", SqlStatementKind.Dml)]
    [InlineData("DELETE FROM t", SqlStatementKind.Dml)]
    [InlineData("MERGE INTO t USING a ON 1 = 1", SqlStatementKind.Dml)]
    [InlineData("VALUES (1)", SqlStatementKind.Dml)]
    [InlineData("WITH a AS (SELECT 1) SELECT 1", SqlStatementKind.Dml)]
    [InlineData("(SELECT 1)", SqlStatementKind.Dml)]
    [InlineData("((SELECT 1))", SqlStatementKind.Dml)]
    [InlineData("(WITH a AS (SELECT 1) SELECT 1)", SqlStatementKind.Dml)]
    [InlineData("( -- a\r\nSELECT 1)", SqlStatementKind.Dml)]
    [InlineData("-- a\r\nSELECT 1", SqlStatementKind.Dml)]
    [InlineData("/*% if (a) { */ SELECT 1 /*% } */", SqlStatementKind.Dml)]
    [InlineData("CREATE TABLE t (a int)", SqlStatementKind.CreateTable)]
    [InlineData("CREATE TABLE IF NOT EXISTS t (a int)", SqlStatementKind.CreateTable)]
    [InlineData("CREATE TEMP TABLE t (a int)", SqlStatementKind.CreateTable)]
    [InlineData("CREATE TEMPORARY TABLE t (a int)", SqlStatementKind.CreateTable)]
    [InlineData("CREATE GLOBAL TEMPORARY TABLE t (a int)", SqlStatementKind.CreateTable)]
    [InlineData("CREATE LOCAL TEMPORARY TABLE t (a int)", SqlStatementKind.CreateTable)]
    [InlineData("CREATE UNLOGGED TABLE t (a int)", SqlStatementKind.CreateTable)]
    [InlineData("CREATE /* a */ TABLE t (a int)", SqlStatementKind.CreateTable)]
    [InlineData("CREATE TABLE t AS SELECT 1", SqlStatementKind.CreateTable)]
    [InlineData("CREATE VIEW v AS SELECT 1", SqlStatementKind.CreateView)]
    [InlineData("CREATE OR REPLACE VIEW v AS SELECT 1", SqlStatementKind.CreateView)]
    [InlineData("CREATE OR ALTER VIEW v AS SELECT 1", SqlStatementKind.CreateView)]
    [InlineData("CREATE MATERIALIZED VIEW v AS SELECT 1", SqlStatementKind.CreateView)]
    [InlineData("CREATE OR REPLACE TEMP RECURSIVE VIEW v (a) AS SELECT 1", SqlStatementKind.CreateView)]
    [InlineData("CREATE INDEX i ON t (a)", SqlStatementKind.CreateIndex)]
    [InlineData("CREATE UNIQUE INDEX i ON t (a)", SqlStatementKind.CreateIndex)]
    [InlineData("CREATE UNIQUE CLUSTERED INDEX i ON t (a)", SqlStatementKind.CreateIndex)]
    [InlineData("CREATE NONCLUSTERED INDEX i ON t (a)", SqlStatementKind.CreateIndex)]
    [InlineData("CREATE FULLTEXT INDEX i ON t (a)", SqlStatementKind.CreateIndex)]
    [InlineData("CREATE SPATIAL INDEX i ON t (a)", SqlStatementKind.CreateIndex)]
    [InlineData("CREATE BITMAP INDEX i ON t (a)", SqlStatementKind.CreateIndex)]
    [InlineData("CREATE CLUSTERED COLUMNSTORE INDEX i ON t", SqlStatementKind.CreateIndex)]
    [InlineData("CREATE TABLE", SqlStatementKind.CreateTable)]
    [InlineData("ALTER TABLE t ADD a int", SqlStatementKind.Other)]
    [InlineData("ALTER INDEX i ON t REBUILD", SqlStatementKind.Other)]
    [InlineData("CREATE EXTERNAL TABLE t (a int)", SqlStatementKind.Other)]
    [InlineData("CREATE XML INDEX i ON t (a)", SqlStatementKind.Other)]
    [InlineData("CREATE UNIQUE\r\nSELECT 1", SqlStatementKind.Other)]
    [InlineData("CREATE\r\nALTER VIEW v AS SELECT 1", SqlStatementKind.Other)]
    [InlineData("CREATE SYNONYM a FOR b", SqlStatementKind.Other)]
    [InlineData("CREATE SCHEMA a", SqlStatementKind.Other)]
    [InlineData("CREATE", SqlStatementKind.Other)]
    [InlineData("CREATE SEQUENCE s AS int", SqlStatementKind.Other)]
    [InlineData("DROP TABLE t", SqlStatementKind.Other)]
    [InlineData("GRANT SELECT ON t TO a", SqlStatementKind.Other)]
    [InlineData("CALL p()", SqlStatementKind.Other)]
    [InlineData("SET a = 1", SqlStatementKind.Other)]
    [InlineData("PRAGMA a", SqlStatementKind.Other)]
    [InlineData("TRUNCATE TABLE t", SqlStatementKind.Other)]
    [InlineData("UPDATE STATISTICS t", SqlStatementKind.Other)]
    [InlineData("INSERT ALL INTO t VALUES (1) INTO u VALUES (2) SELECT 3", SqlStatementKind.Other)]
    [InlineData("INSERT /* a */ FIRST WHEN a = 1 THEN INTO t ELSE INTO u SELECT 3", SqlStatementKind.Other)]
    [InlineData("(1)", SqlStatementKind.Other)]
    [InlineData("@a = 1", SqlStatementKind.Other)]
    [InlineData("-- a", SqlStatementKind.Other)]
    [InlineData("/*% } */", SqlStatementKind.Other)]
    [InlineData("GO", SqlStatementKind.ToolLine)]
    [InlineData(":setvar a b", SqlStatementKind.ToolLine)]
    public void KindFollowsFirstWords(string source, SqlStatementKind expected)
    {
        Assert.Equal(expected, Assert.Single(Read(SyntaxSource.Read(source))).Kind);
    }

    [Theory]
    [InlineData("SELECT 1", "SELECT 1")]
    [InlineData("-- a\r\n/* b */ SELECT 1", "SELECT 1")]
    [InlineData("-- a\r\n/*% if (a) { */\r\n-- b\r\nSELECT 1 /*% } */", "/*% if (a) { */\r\n-- b\r\nSELECT 1 /*% } */")]
    [InlineData("-- a", "")]
    [InlineData("/*% if (a) { */", "")]
    [InlineData("-- a\r\n/*% } */ /* b */", "")]
    public void BodyStartsBehindComments(string source, string expected)
    {
        var nesting = SyntaxSource.Read(source);
        var statement = Assert.Single(Read(nesting));

        Assert.Equal(expected, SyntaxSource.GetText(nesting, statement.BodyStart, statement.End));
    }

    [Theory]
    [InlineData("/*% if (a) { */;")]
    [InlineData("/*% if (a) { */\r\nGO")]
    public void DirectivesWithoutStatementHaveNoBody(string source)
    {
        var statement = Read(SyntaxSource.Read(source))[0];

        Assert.Equal(statement.End, statement.BodyStart);
    }

    [Theory]
    [InlineData("SELECT 1; /*% } */ SELECT 2", "SELECT 2")]
    [InlineData("SELECT 1;/* a */ /*% } */ /*% } */\r\nSELECT 2", "SELECT 2")]
    [InlineData("SELECT 1; /*% } */ /*% if (a) { */ SELECT 2", "/*% if (a) { */ SELECT 2")]
    [InlineData("SELECT 1; /*% } */\r\n/*% } */ SELECT 2", "/*% } */ SELECT 2")]
    [InlineData("SELECT 1; /* a */\r\n/*% } */ SELECT 2", "/*% } */ SELECT 2")]
    [InlineData("SELECT 1; /*% } else { */ SELECT 2", "/*% } else { */ SELECT 2")]
    [InlineData("SELECT 1; /*% var a = 1; */ SELECT 2", "/*% var a = 1; */ SELECT 2")]
    [InlineData("SELECT 1\r\nGO\r\n/*% } */ SELECT 2", "/*% } */ SELECT 2")]
    [InlineData("/*% } */ SELECT 1", "/*% } */ SELECT 1")]
    public void CloseDirectivesBehindSemicolonAreComments(string source, string expected)
    {
        var nesting = SyntaxSource.Read(source);
        var statement = Read(nesting)[^1];

        Assert.Equal(expected, SyntaxSource.GetText(nesting, statement.BodyStart, statement.End));
    }

    [Theory]
    [InlineData("SELECT 1 SELECT 2 SELECT 3", "SELECT 2 SELECT 3", "SELECT 3")]
    [InlineData("SELECT 1 /* a */ UPDATE t SET b = 1", "UPDATE t SET b = 1", "SET b = 1")]
    [InlineData("UPDATE t SET a = 1 SET b = 1", "SET b = 1")]
    [InlineData("SELECT 1 FROM\r\nt SELECT 2", "SELECT 2")]
    [InlineData("SELECT 1\r\nUNION ALL SELECT 2")]
    [InlineData("SELECT 1 AS Set, a.Update, (SELECT 2)")]
    [InlineData("DROP TABLE t SELECT 1")]
    public void InnerStartsAreRead(string source, params string[] expected)
    {
        var nesting = SyntaxSource.Read(source);
        var statement = Assert.Single(Read(nesting));

        Assert.Equal(expected, statement.InnerStarts.Select(x => SyntaxSource.GetText(nesting, x, statement.End)));
    }

    [Fact]
    public void InnerStartsBelongToTheirStatement()
    {
        Assert.Equal([1, 0], Read(SyntaxSource.Read("SELECT 1 SELECT 2; SELECT 3")).Select(static x => x.InnerStarts.Count));
    }

    [Theory]
    [InlineData("")]
    [InlineData(";;")]
    public void EmptyStatementsAreSkipped(string source)
    {
        Assert.Empty(Read(SyntaxSource.Read(source)));
    }

    [Fact]
    public void CanceledRequestThrows()
    {
        using var cts = new CancellationTokenSource();
        cts.Cancel();

        Assert.Throws<OperationCanceledException>(() => StatementReader.Read(SyntaxSource.Read("SELECT 1"), cts.Token));
    }

    private static void AssertStatements(string source, string expected)
    {
        var nesting = SyntaxSource.Read(source);

        Assert.Equal(expected.Split('|'), Read(nesting).Select(x => SyntaxSource.GetText(nesting, x.Start, x.End)));
    }

    private static IReadOnlyList<SqlStatement> Read(SqlNesting nesting) => StatementReader.Read(nesting, TestContext.Current.CancellationToken);
}
