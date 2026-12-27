namespace BeaverKnife.FormatSql.Core.Formatting;

using BeaverKnife.FormatSql.Core.Options;

public sealed class DefinitionLayoutTests
{
    [Theory]
    [InlineData(LayoutMode.Never, "create table t(a int,b int)", "CREATE TABLE t (a int, b int)")]
    [InlineData(LayoutMode.Never, "create table t(a int,\nb int)", "CREATE TABLE t (\n    a int,\n    b int\n)")]
    [InlineData(LayoutMode.Never, "create table t\n(a int, b int)", "CREATE TABLE t (\n    a int,\n    b int\n)")]
    [InlineData(LayoutMode.Never, "create\ntable t (a int)", "CREATE TABLE t (\n    a int\n)")]
    [InlineData(LayoutMode.Never, "create table t (a int, check (a in (select 1)))", "CREATE TABLE t (\n    a int,\n    CHECK (\n        a IN (\n            SELECT 1\n        )\n    )\n)")]
    [InlineData(LayoutMode.Never, "create table t()", "CREATE TABLE t ()")]
    [InlineData(LayoutMode.Preserve, "create table t(a int,b int)", "CREATE TABLE t (a int, b int)")]
    [InlineData(LayoutMode.Preserve, "create table t(a int,b int\n)", "CREATE TABLE t (\n    a int,\n    b int\n)")]
    [InlineData(LayoutMode.Preserve, "create table t(\n)", "CREATE TABLE t ()")]
    [InlineData(LayoutMode.Preserve, "create table t(\n)on u", "CREATE TABLE t () ON u")]
    [InlineData(LayoutMode.Preserve, "create table t (a int) -- x", "CREATE TABLE t (a int) -- x")]
    [InlineData(LayoutMode.Preserve, "create table t (a int, -- x\nb int)", "CREATE TABLE t (\n    a int, -- x\n    b int\n)")]
    [InlineData(LayoutMode.Preserve, "create table t (a int, check (a in (select 1)))", "CREATE TABLE t (a int, CHECK (a IN (SELECT 1)))")]
    [InlineData(LayoutMode.Always, "create table t(a int,b int)", "CREATE TABLE t (\n    a int,\n    b int\n)")]
    [InlineData(LayoutMode.Always, "create table t(a int)", "CREATE TABLE t (\n    a int\n)")]
    [InlineData(LayoutMode.Always, "create table t()", "CREATE TABLE t ()")]
    [InlineData(LayoutMode.Always, "create table t(a int)with(x=1)", "CREATE TABLE t (\n    a int\n) WITH (x = 1)")]
    public void TablesFollowBreakStatements(LayoutMode value, string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default with { BreakStatements = value }));
    }

    [Theory]
    [InlineData("create\ntable\nif not\nexists\ndbo.\nt\n(\na int)", "CREATE TABLE IF NOT EXISTS dbo. t (\n    a int\n)")]
    [InlineData("create temp table t -- x\n(a int)", "CREATE TEMP TABLE t -- x\n(\n    a int\n)")]
    [InlineData("create table -- x\nt (a int)", "CREATE TABLE -- x\n    t (\n        a int\n    )")]
    [InlineData("create table t /* x */ (\na int)", "CREATE TABLE t /* x */ (\n    a int\n)")]
    [InlineData("create table t /* x\ny */ (a int)", "CREATE TABLE t /* x\ny */ (a int)")]
    [InlineData("-- x\ncreate table t (\na int)", "-- x\nCREATE TABLE t (\n    a int\n)")]
    [InlineData("create table t\n-- x\n(a int)", "CREATE TABLE t\n    -- x\n(\n    a int\n)")]
    [InlineData("create table t of\nu (\na not null)", "CREATE TABLE t OF u (\n    a NOT NULL\n)")]
    [InlineData("create table t partition of u (\na not null)\nfor values in (1)", "CREATE TABLE t PARTITION OF u (\n    a NOT NULL\n)\nFOR VALUES IN (1)")]
    public void HeadOfTableIsOnOneLine(string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default));
    }

    [Theory]
    [InlineData(LayoutMode.Never, "create table t (\na int, b int, primary key (a, b))", "CREATE TABLE t (\n    a int,\n    b int,\n    PRIMARY KEY (a, b)\n)")]
    [InlineData(LayoutMode.Preserve, "create table t (\na int, b int,\nprimary key (a,\nb))", "CREATE TABLE t (\n    a int,\n    b int,\n    PRIMARY KEY (a, b)\n)")]
    [InlineData(LayoutMode.Always, "create table t (\na int,\n\nb int,\n-- x\nc int, -- y\nd int -- z\n)", "CREATE TABLE t (\n    a int,\n\n    b int,\n    -- x\n    c int, -- y\n    d int -- z\n)")]
    [InlineData(LayoutMode.Always, "create table t (\na int\n-- x\n, b int\n-- y\n)", "CREATE TABLE t (\n    a int\n    -- x\n    , b int\n    -- y\n)")]
    [InlineData(LayoutMode.Always, "create table t ( -- x\na int, /* y */ b int, c int /* z */)", "CREATE TABLE t ( -- x\n    a int,\n    /* y */ b int,\n    c int /* z */\n)")]
    [InlineData(LayoutMode.Always, "create table t (\n,\na int,, b int,\n)", "CREATE TABLE t (\n    , a int,\n    , b int,\n)")]
    public void ColumnsAreOnTheirOwnLines(LayoutMode value, string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default with { BreakListItems = value }));
    }

    [Theory]
    [InlineData(TokenPosition.Leading, "create table t (\na int, b int, primary key (a, b))", "CREATE TABLE t (\n    a int\n    , b int\n    , PRIMARY KEY (a, b)\n)")]
    [InlineData(TokenPosition.Leading, "create table t (\na int, -- x\nb int -- y\n)", "CREATE TABLE t (\n    a int, -- x\n    b int -- y\n)")]
    [InlineData(TokenPosition.Trailing, "create table t (\na int\n, b int\n, c int\n)", "CREATE TABLE t (\n    a int,\n    b int,\n    c int\n)")]
    [InlineData(TokenPosition.Trailing, "create table t (\na int -- x\n, b int -- y\n, -- z\nc int\n)", "CREATE TABLE t (\n    a int -- x\n    , b int -- y\n    , -- z\n    c int\n)")]
    public void CommasOfColumnsArePlaced(TokenPosition value, string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default with { CommaPosition = value }));
    }

    [Theory]
    [InlineData("create table t (\na int\nnot null\ndefault 0,\nb int)", "CREATE TABLE t (\n    a int\n        NOT NULL\n        DEFAULT 0,\n    b int\n)")]
    [InlineData("create table t (\na int default (\n1 +\n2),\nb int)", "CREATE TABLE t (\n    a int DEFAULT (1 + 2),\n    b int\n)")]
    [InlineData("create table t (\na int, constraint c\nforeign key (a)\nreferences u (b)\non delete cascade)", "CREATE TABLE t (\n    a int,\n    CONSTRAINT c\n        FOREIGN KEY (a)\n        REFERENCES u (b)\n        ON DELETE CASCADE\n)")]
    [InlineData("create table t (\na int, constraint c primary key (\na, b))", "CREATE TABLE t (\n    a int,\n    CONSTRAINT c PRIMARY KEY (a, b)\n)")]
    [InlineData("create table t (\na int check (a in (1, 2)\nand a > 0))", "CREATE TABLE t (\n    a int CHECK (a IN (1, 2) AND a > 0)\n)")]
    [InlineData("create table t (\na int check (a in (select b from u where c = 1)))", "CREATE TABLE t (\n    a int CHECK (\n        a IN (\n            SELECT b\n            FROM u\n            WHERE c = 1\n        )\n    )\n)")]
    [InlineData("create table t (\na int default case when 1 = 1 then 2 else 3 end)", "CREATE TABLE t (\n    a int DEFAULT CASE\n        WHEN 1 = 1 THEN 2\n        ELSE 3\n    END\n)")]
    [InlineData("create table t (\na varchar(\n50), b numeric(10,\n2), c int identity(\n1, 1))", "CREATE TABLE t (\n    a varchar(50),\n    b numeric(10, 2),\n    c int IDENTITY(1, 1)\n)")]
    public void BreaksInColumnsAreKept(string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default));
    }

    [Theory]
    [InlineData("create table t (\na int) engine=InnoDB default charset=utf8", "CREATE TABLE t (\n    a int\n) ENGINE = InnoDB DEFAULT CHARSET = utf8")]
    [InlineData("create table t (\na int)\nengine=InnoDB\ndefault charset=utf8;", "CREATE TABLE t (\n    a int\n)\nENGINE = InnoDB\nDEFAULT CHARSET = utf8;")]
    [InlineData("create table t (\na int) with(fillfactor=80,autovacuum_enabled=off)", "CREATE TABLE t (\n    a int\n) WITH (fillfactor = 80, autovacuum_enabled = OFF)")]
    [InlineData("create table t (\na int)with(\nfillfactor=80,\nautovacuum_enabled=off)", "CREATE TABLE t (\n    a int\n) WITH (fillfactor = 80, autovacuum_enabled = OFF)")]
    [InlineData("create table t (\na int) -- x\nwithout rowid", "CREATE TABLE t (\n    a int\n) -- x\nWITHOUT ROWID")]
    [InlineData("create table t (\na int)on commit\ndelete rows", "CREATE TABLE t (\n    a int\n) ON COMMIT\nDELETE ROWS")]
    [InlineData("create table t (\na int)on[PRIMARY]textimage_on[PRIMARY]", "CREATE TABLE t (\n    a int\n) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]")]
    [InlineData("create table t (\na int)without rowid,strict", "CREATE TABLE t (\n    a int\n) WITHOUT ROWID, STRICT")]
    [InlineData("create table t (\na int\n)\non\n[PRIMARY]", "CREATE TABLE t (\n    a int\n)\nON\n[PRIMARY]")]
    public void TextBehindColumnsIsKept(string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default));
    }

    [Theory]
    [InlineData(LayoutMode.Always, "create table t (\na int) partition by range (a) (partition p0 values less than (10), partition p1 values less than maxvalue)", "CREATE TABLE t (\n    a int\n) PARTITION BY RANGE (a) (\n    PARTITION p0 VALUES LESS THAN (10),\n    PARTITION p1 VALUES LESS THAN MAXVALUE\n)")]
    [InlineData(LayoutMode.Preserve, "create table t (\na int) partition by range (a) (partition p0 values less than (10), partition p1 values less than maxvalue)", "CREATE TABLE t (\n    a int\n) PARTITION BY RANGE (a) (\n    PARTITION p0 VALUES LESS THAN (10), PARTITION p1 VALUES LESS THAN MAXVALUE\n)")]
    [InlineData(LayoutMode.Preserve, "create table t (\na int)\npartition by range (a) (\npartition p0 values less than (10), partition p1 values less than maxvalue)", "CREATE TABLE t (\n    a int\n)\nPARTITION BY RANGE (a) (\n    PARTITION p0 VALUES LESS THAN (10), PARTITION p1 VALUES LESS THAN MAXVALUE\n)")]
    [InlineData(LayoutMode.Never, "create table t (\na int)\npartition by range (a) (\npartition p0 values less than (10),\npartition p1 values less than maxvalue)", "CREATE TABLE t (\n    a int\n)\nPARTITION BY RANGE (a) (\n    PARTITION p0 VALUES LESS THAN (10), PARTITION p1 VALUES LESS THAN MAXVALUE\n)")]
    public void PartitionsAreLists(LayoutMode value, string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default with { BreakListItems = value }));
    }

    [Theory]
    [InlineData(LayoutMode.Always, "create table t like u", "CREATE TABLE t LIKE u")]
    [InlineData(LayoutMode.Always, "create table t partition of u for values from(1)to(2)", "CREATE TABLE t PARTITION OF u FOR VALUES FROM (1) TO (2)")]
    [InlineData(LayoutMode.Never, "create table t partition of u\nfor values from(1)\nto(2)", "CREATE TABLE t PARTITION OF u\n    FOR VALUES FROM (1)\n    TO (2)")]
    [InlineData(LayoutMode.Preserve, "create table t\nlike u", "CREATE TABLE t\n    LIKE u")]
    [InlineData(LayoutMode.Preserve, "create table t (select 1)", "CREATE TABLE t (SELECT 1)")]
    [InlineData(LayoutMode.Preserve, "create table t", "CREATE TABLE t")]
    public void TablesWithoutColumnsAreKept(LayoutMode value, string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default with { BreakStatements = value }));
    }

    [Theory]
    [InlineData(LayoutMode.Preserve, "create table t as select a,b from u", "CREATE TABLE t AS SELECT a, b FROM u")]
    [InlineData(LayoutMode.Preserve, "create table t as\nselect a,b from u with no data", "CREATE TABLE t AS\nSELECT\n    a,\n    b\nFROM u\nWITH NO DATA")]
    [InlineData(LayoutMode.Preserve, "create table t(a int,\nb int)as select a,b from u", "CREATE TABLE t (\n    a int,\n    b int\n) AS\nSELECT\n    a,\n    b\nFROM u")]
    [InlineData(LayoutMode.Never, "create table t(a int,\nb int)\nas\nselect a,b\nfrom u", "CREATE TABLE t (a int, b int) AS SELECT a, b FROM u")]
    [InlineData(LayoutMode.Always, "create table t(a int, b int)as select a,b from u", "CREATE TABLE t (\n    a int,\n    b int\n) AS\nSELECT\n    a,\n    b\nFROM u")]
    [InlineData(LayoutMode.Always, "create table t(a int, b int)with(x=1)as(select a,b from u)", "CREATE TABLE t (\n    a int,\n    b int\n) WITH (x = 1) AS\n(\n    SELECT\n        a,\n        b\n    FROM u\n)")]
    public void TablesWithQueriesAreBroken(LayoutMode value, string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default with { BreakStatements = value }));
    }

    [Theory]
    [InlineData(LayoutMode.Never, "create view v as\nselect a\nfrom t", "CREATE VIEW v AS SELECT a FROM t")]
    [InlineData(LayoutMode.Preserve, "create view v as select a from t", "CREATE VIEW v AS SELECT a FROM t")]
    [InlineData(LayoutMode.Preserve, "create view v as\nselect a from t", "CREATE VIEW v AS\nSELECT a\nFROM t")]
    [InlineData(LayoutMode.Preserve, "create\nor replace view v as select a from t", "CREATE OR REPLACE VIEW v AS\nSELECT a\nFROM t")]
    [InlineData(LayoutMode.Preserve, "create view v\n(a, b)\nas\nselect a, b from t", "CREATE VIEW v (a, b) AS\nSELECT\n    a,\n    b\nFROM t")]
    [InlineData(LayoutMode.Preserve, "create view v(\na,\nb) as\nselect a, b from t", "CREATE VIEW v(a, b) AS\nSELECT\n    a,\n    b\nFROM t")]
    [InlineData(LayoutMode.Always, "create view v as select a from t", "CREATE VIEW v AS\nSELECT a\nFROM t")]
    [InlineData(LayoutMode.Always, "create or replace view v as with u as (select 1) select a from u", "CREATE OR REPLACE VIEW v AS\nWITH u AS (\n    SELECT 1\n)\nSELECT a\nFROM u")]
    [InlineData(LayoutMode.Always, "create view v as values (1), (2)", "CREATE VIEW v AS\nVALUES\n    (1),\n    (2)")]
    [InlineData(LayoutMode.Always, "create view v as (select a from t)", "CREATE VIEW v AS\n(\n    SELECT a\n    FROM t\n)")]
    [InlineData(LayoutMode.Always, "create view v as select a from t union all select b from u", "CREATE VIEW v AS\nSELECT a\nFROM t\nUNION ALL\nSELECT b\nFROM u")]
    [InlineData(LayoutMode.Always, "create materialized view if not exists v with (x = 1) as select a from t", "CREATE MATERIALIZED VIEW IF NOT EXISTS v WITH (x = 1) AS\nSELECT a\nFROM t")]
    public void ViewsFollowBreakStatements(LayoutMode value, string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default with { BreakStatements = value }));
    }

    [Theory]
    [InlineData("create view v as\nselect a from t with check option", "CREATE VIEW v AS\nSELECT a\nFROM t\nWITH CHECK OPTION")]
    [InlineData("create view v as\nselect a from t where b = 1 with cascaded check option;", "CREATE VIEW v AS\nSELECT a\nFROM t\nWHERE b = 1\nWITH CASCADED CHECK OPTION;")]
    [InlineData("create view v as\nselect a from t with(nolock) with local check option", "CREATE VIEW v AS\nSELECT a\nFROM t WITH (NOLOCK)\nWITH LOCAL CHECK OPTION")]
    [InlineData("create view v as\nselect a from t with read only", "CREATE VIEW v AS\nSELECT a\nFROM t\nWITH READ ONLY")]
    [InlineData("create materialized view v as\nselect a from t with no data", "CREATE MATERIALIZED VIEW v AS\nSELECT a\nFROM t\nWITH NO DATA")]
    [InlineData("create view v as\nselect a from t with data", "CREATE VIEW v AS\nSELECT a\nFROM t\nWITH DATA")]
    [InlineData("create view v as\nselect a from t -- x\nwith check option", "CREATE VIEW v AS\nSELECT a\nFROM t -- x\nWITH CHECK OPTION")]
    [InlineData("create view v as\nselect cast(a as timestamp) with read, b from t", "CREATE VIEW v AS\nSELECT\n    cast(a AS timestamp) WITH read,\n    b\nFROM t")]
    [InlineData("create view v as select a from t with check option", "CREATE VIEW v AS SELECT a FROM t WITH CHECK OPTION")]
    public void OptionsOfViewsAreOnTheirOwnLine(string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default));
    }

    [Theory]
    [InlineData("-- x\ncreate view v as\nselect a from t", "-- x\nCREATE VIEW v AS\nSELECT a\nFROM t")]
    [InlineData("create view v -- x\nas\nselect a from t", "CREATE VIEW v -- x\n    AS\nSELECT a\nFROM t")]
    [InlineData("create view v\n-- x\nas\nselect a from t", "CREATE VIEW v\n    -- x\n    AS\nSELECT a\nFROM t")]
    [InlineData("create view v as -- x\nselect a from t", "CREATE VIEW v AS -- x\nSELECT a\nFROM t")]
    [InlineData("create view v as\n-- x\nselect a from t", "CREATE VIEW v AS\n-- x\nSELECT a\nFROM t")]
    [InlineData("create view v as /* x */ select a from t", "CREATE VIEW v AS /* x */ SELECT a FROM t")]
    [InlineData("create view v (\na, -- x\nb -- y\n) as\nselect a, b from t", "CREATE VIEW v (\n    a, -- x\n    b -- y\n) AS\nSELECT\n    a,\n    b\nFROM t")]
    public void CommentsInViewsAreKept(string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default));
    }

    [Theory]
    [InlineData(LayoutMode.Never, "create index i on t(a,b)", "CREATE INDEX i ON t(a, b)")]
    [InlineData(LayoutMode.Never, "create index i\non t(a,b)\nwhere c=1", "CREATE INDEX i\n    ON t(a, b)\n    WHERE c = 1")]
    [InlineData(LayoutMode.Preserve, "create index i on t (a) where c = 1", "CREATE INDEX i ON t (a) WHERE c = 1")]
    [InlineData(LayoutMode.Preserve, "create index i on t (a)\nwhere c = 1\nand d = 2", "CREATE INDEX i ON t (a)\n    WHERE c = 1\n    AND d = 2")]
    [InlineData(LayoutMode.Preserve, "create unique index if not exists i\non t using btree (a desc nulls last)\ninclude (b)\nwith (fillfactor = 80)", "CREATE UNIQUE INDEX IF NOT EXISTS i\n    ON t USING btree (a DESC NULLS LAST)\n    INCLUDE (b)\n    WITH (fillfactor = 80)")]
    [InlineData(LayoutMode.Preserve, "create index i on t (\na,\nb)", "CREATE INDEX i ON t (a, b)")]
    [InlineData(LayoutMode.Always, "create index i on t (a) where c = 1", "CREATE INDEX i ON t (a) WHERE c = 1")]
    [InlineData(LayoutMode.Always, "create index i\n-- x\non t (a) -- y\nwhere c = 1", "CREATE INDEX i\n    -- x\n    ON t (a) -- y\n    WHERE c = 1")]
    [InlineData(LayoutMode.Always, "create\nindex i on t (a)", "CREATE\n    INDEX i ON t (a)")]
    public void BreaksInIndexesAreKept(LayoutMode value, string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default with { BreakStatements = value }));
    }

    [Theory]
    [InlineData("create table t (a varchar(10)not null default ''not null, b numeric(1,2)default 0check(b>0)unique)", "CREATE TABLE t (\n    a varchar(10) NOT NULL DEFAULT '' NOT NULL,\n    b numeric(1, 2) DEFAULT 0CHECK (b > 0) UNIQUE\n)")]
    [InlineData("create table t (\n2fa_enabled int not null, 1key int)", "CREATE TABLE t (\n    2fa_enabled int NOT NULL,\n    1KEY int\n)")]
    [InlineData("create table t (a \"x y\"not null, b [x y](3)null, \"c d\"int)", "CREATE TABLE t (a \"x y\" NOT NULL, b [x y](3) NULL, \"c d\" int)")]
    [InlineData("create table t (a int references u(b)on delete cascade)without rowid", "CREATE TABLE t (a int REFERENCES u(b) ON DELETE CASCADE) WITHOUT ROWID")]
    [InlineData("create table t(a int)on u", "CREATE TABLE t (a int) ON u")]
    [InlineData("create view v(a)as select 1", "CREATE VIEW v(a) AS SELECT 1")]
    [InlineData("create index i on t(a)include(b)where c='x'and d is null", "CREATE INDEX i ON t(a) INCLUDE (b) WHERE c = 'x' AND d IS NULL")]
    [InlineData("create table t (a int identity(1,1)not null, b int identity (1, 1))", "CREATE TABLE t (a int IDENTITY(1, 1) NOT NULL, b int IDENTITY (1, 1))")]
    [InlineData("create table t (primary key(a), foreign key(a)references u(b), unique(a), check(a>0), key k(a))", "CREATE TABLE t (\n    PRIMARY KEY (a),\n    FOREIGN KEY (a) REFERENCES u(b),\n    UNIQUE (a),\n    CHECK (a > 0),\n    KEY k(a)\n)")]
    [InlineData("create table t (a timestamp(3)with time zone, b varchar(10)collate x)", "CREATE TABLE t (a timestamp(3) with time zone, b varchar(10) COLLATE x)")]
    public void WordsBehindOperandsAreSeparate(string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default));
    }

    [Theory]
    [InlineData("create table t (\na int, /*% if (x) { */ b int, /*% } */ c int)", "CREATE TABLE t (\n    a int,\n/*% if (x) { */\n    b int,\n/*% } */\n    c int\n)")]
    [InlineData("create table t (\na int\n/*% if (x) { */\n, b int\n/*% } */\n)", "CREATE TABLE t (\n    a int\n/*% if (x) { */\n    , b int\n/*% } */\n)")]
    [InlineData("create table /*# x */t (\na int)", "CREATE TABLE /*# x */t (\n    a int\n)")]
    [InlineData("create table t_/*# x */2024 (\na int)", "CREATE TABLE t_/*# x */2024 (\n    a int\n)")]
    [InlineData("create table t (\na int default /*@ x */1)", "CREATE TABLE t (\n    a int DEFAULT /*@ x */1\n)")]
    [InlineData("/*% if (x) { */\ncreate table t (a int)\n/*% } */", "/*% if (x) { */\nCREATE TABLE t (a int)\n/*% } */")]
    [InlineData("create view v as\n/*% if (x) { */\nselect a from t\n/*% } else { */\nselect b from t\n/*% } */", "CREATE VIEW v AS\n/*% if (x) { */\nSELECT a\nFROM t\n/*% } else { */\nSELECT b FROM t\n/*% } */")]
    [InlineData("create index i on t (a)\n/*% if (x) { */\nwhere b = 1\n/*% } */", "CREATE INDEX i ON t (a)\n/*% if (x) { */\n    WHERE b = 1\n/*% } */")]
    public void DirectivesInDefinitionsAreKept(string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default));
    }

    [Theory]
    [InlineData("create table t (aaaaaaaa int, bbbbb int)", "CREATE TABLE t (aaaaaaaa int, bbbbb int)")]
    [InlineData("create table t (aaaaaaaa int, bbbbbb int)", "CREATE TABLE t (\n    aaaaaaaa int,\n    bbbbbb int\n)")]
    [InlineData("create table t (\na numeric(10, 2) not null default 0 unique)", "CREATE TABLE t (\n    a numeric(10, 2) NOT NULL DEFAULT 0 UNIQUE\n)")]
    [InlineData("create table t (\na enum('AAAA', 'BBBB', 'CCCC', 'DDDD') not null)", "CREATE TABLE t (\n    a enum(\n        'AAAA',\n        'BBBB',\n        'CCCC',\n        'DDDD'\n    ) NOT NULL\n)")]
    [InlineData("create table t (\na int generated always as identity (start with 1 increment by 1))", "CREATE TABLE t (\n    a int GENERATED ALWAYS AS IDENTITY (START WITH 1 INCREMENT BY 1)\n)")]
    [InlineData("create table t (\na bigint identity(1000000, 1000000) not null)", "CREATE TABLE t (\n    a bigint IDENTITY(1000000, 1000000) NOT NULL\n)")]
    [InlineData("create table t (\na int, foreign key (aaaaaaaa, bbbbbbbb) references u (cc))", "CREATE TABLE t (\n    a int,\n    FOREIGN KEY (\n        aaaaaaaa,\n        bbbbbbbb\n    ) REFERENCES u (cc)\n)")]
    [InlineData("create table t (\na int, foreign key (aa) references u (cc) on delete cascade)", "CREATE TABLE t (\n    a int,\n    FOREIGN KEY (aa) REFERENCES u (cc) ON DELETE CASCADE\n)")]
    [InlineData("create table t (\na int) with (fillfactor = 80, autovacuum_enabled = off)", "CREATE TABLE t (\n    a int\n) WITH (\n    fillfactor = 80,\n    autovacuum_enabled = OFF\n)")]
    [InlineData("create table t (\na int references u (b) on delete cascade -- xxxxxxxxxxxxxx\n)", "CREATE TABLE t (\n    a int REFERENCES u (b) ON DELETE CASCADE -- xxxxxxxxxxxxxx\n)")]
    public void LongTablesAreSplit(string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default with { MaxLineLength = 40 }));
    }

    [Theory]
    [InlineData("create index i on t (aaaaaaaa, bbbbbbbb)", "CREATE INDEX i ON t (aaaaaaaa, bbbbbbbb)")]
    [InlineData("create index i on t (aaaaaaaa, bbbbbbbbb)", "CREATE INDEX i\n    ON t (aaaaaaaa, bbbbbbbbb)")]
    [InlineData("create index i on t (aaaa) where bbbbbbbbb = 1", "CREATE INDEX i\n    ON t (aaaa)\n    WHERE bbbbbbbbb = 1")]
    [InlineData("create index i on t (aaaaaaaa, bbbbbbbb, cccccccc, dddddddd)", "CREATE INDEX i\n    ON t (\n        aaaaaaaa,\n        bbbbbbbb,\n        cccccccc,\n        dddddddd\n    )")]
    [InlineData("create index i on t (aaaa) where bbbbbbbbbb = 1 and cccccccccccc = 1 and dddddddd = 2", "CREATE INDEX i\n    ON t (aaaa)\n    WHERE bbbbbbbbbb = 1 AND cccccccccccc = 1 AND dddddddd = 2")]
    [InlineData("create index i on t (aaaaaaaa, bbbbbbbb) with (fillfactor = 80) on [PRIMARY]", "CREATE INDEX i\n    ON t (\n        aaaaaaaa,\n        bbbbbbbb\n    ) WITH (fillfactor = 80)\n    ON [PRIMARY]")]
    [InlineData("create index i\non t (aaaaaaaa, bbbbbbbb) where ccccccccc = 1", "CREATE INDEX i\n    ON t (aaaaaaaa, bbbbbbbb)\n    WHERE ccccccccc = 1")]
    [InlineData("create table t partition of uuuuuuuuuuuuuuuuu for values in (1, 2)", "CREATE TABLE t PARTITION OF uuuuuuuuuuuuuuuuu\n    FOR VALUES IN (1, 2)")]
    [InlineData("create table t partition of u for values from (1) to (2)", "CREATE TABLE t PARTITION OF u\n    FOR VALUES FROM (1) TO (2)")]
    [InlineData("create table t partition of u for values in (111111, 222222, 333333, 444444)", "CREATE TABLE t PARTITION OF u\n    FOR VALUES IN (\n        111111,\n        222222,\n        333333,\n        444444\n    )")]
    public void LongIndexesAreSplit(string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default with { MaxLineLength = 40 }));
    }

    [Theory]
    [InlineData("create view v as select aaaaaaaa, bbbbbbbbbb", "CREATE VIEW v AS\nSELECT\n    aaaaaaaa,\n    bbbbbbbbbb")]
    [InlineData("create view v (aaaaaaaaaa, bbbbbbbbb) as\nselect a, b from t", "CREATE VIEW v (aaaaaaaaaa, bbbbbbbbb) AS\nSELECT\n    a,\n    b\nFROM t")]
    [InlineData("create view v (aaaaaaaaaa, bbbbbbbbbbb) as\nselect a, b from t", "CREATE VIEW v (\n    aaaaaaaaaa,\n    bbbbbbbbbbb\n) AS\nSELECT\n    a,\n    b\nFROM t")]
    [InlineData("create table t (aaaaaaaa int, bbbbb int) as select a, b from u", "CREATE TABLE t (\n    aaaaaaaa int,\n    bbbbb int\n) AS\nSELECT\n    a,\n    b\nFROM u")]
    public void LongViewsAreSplit(string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default with { MaxLineLength = 40 }));
    }
}
