namespace BeaverKnife.FormatSql.Core.Formatting;

using BeaverKnife.FormatSql.Core.Options;

public sealed class TableLayoutTests
{
    [Theory]
    [InlineData("create table t (\nId bigint not null generated always as identity,\nName varchar(50) default '',\nPrice numeric(10, 2) not null,\nprimary key (Id)\n)", "CREATE TABLE t (\n    Id     bigint          NOT NULL  GENERATED ALWAYS AS IDENTITY,\n    Name   varchar(50)               DEFAULT '',\n    Price  numeric(10, 2)  NOT NULL,\n    PRIMARY KEY (Id)\n)")]
    [InlineData("create table t (\na int,\nbbb varchar(10)\n)", "CREATE TABLE t (\n    a    int,\n    bbb  varchar(10)\n)")]
    [InlineData("create table t (\na int not null,\nbbb varchar(10)\n)", "CREATE TABLE t (\n    a    int          NOT NULL,\n    bbb  varchar(10)\n)")]
    [InlineData("create table t (\na int default 0,\nbbb varchar(10) unique\n)", "CREATE TABLE t (\n    a    int          DEFAULT 0,\n    bbb  varchar(10)  UNIQUE\n)")]
    [InlineData("create table t (\na,\nbbb not null,\ncc default 1\n)", "CREATE TABLE t (\n    a,\n    bbb  NOT NULL,\n    cc             DEFAULT 1\n)")]
    [InlineData("create table t (\na int\n)", "CREATE TABLE t (\n    a  int\n)")]
    [InlineData("create table t (a int not null, bbb int null)", "CREATE TABLE t (a int NOT NULL, bbb int NULL)")]
    [InlineData("create table t (a int not null, bbb int null)as select 1", "CREATE TABLE t (a int NOT NULL, bbb int NULL) AS SELECT 1")]
    [InlineData("create table t (\nconstraint c primary key (a),\nunique (a, b)\n)", "CREATE TABLE t (\n    CONSTRAINT c PRIMARY KEY (a),\n    UNIQUE (a, b)\n)")]
    [InlineData("create table t (\n)", "CREATE TABLE t ()")]
    [InlineData("create table t (\na int,\nlong_name,\nbbb int\n)", "CREATE TABLE t (\n    a          int,\n    long_name,\n    bbb        int\n)")]
    public void ColumnsAreAligned(string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default with { AlignColumnDefinitions = LayoutMode.Always }));
    }

    [Theory]
    [InlineData("create table t (\na varchar(10) collate x not null,\nbbb int null\n)", "CREATE TABLE t (\n    a    varchar(10) COLLATE x  NOT NULL,\n    bbb  int                    NULL\n)")]
    [InlineData("create table t (\na varchar(10) character set utf8 collate x not null,\nbbb int null\n)", "CREATE TABLE t (\n    a    varchar(10) CHARACTER SET utf8 COLLATE x  NOT NULL,\n    bbb  int                                       NULL\n)")]
    [InlineData("create table t (\na int identity(1, 1) not null,\nbbb int null\n)", "CREATE TABLE t (\n    a    int IDENTITY(1, 1)  NOT NULL,\n    bbb  int                 NULL\n)")]
    [InlineData("create table t (\na int not null auto_increment,\nbbb int auto_increment\n)", "CREATE TABLE t (\n    a    int                 NOT NULL  AUTO_INCREMENT,\n    bbb  int AUTO_INCREMENT\n)")]
    [InlineData("create table t (\na timestamp with time zone not null,\nbbb int null\n)", "CREATE TABLE t (\n    a    timestamp with time zone  NOT NULL,\n    bbb  int                       NULL\n)")]
    [InlineData("create table t (\na int not null collate x,\nbbb int null\n)", "CREATE TABLE t (\n    a    int  NOT NULL  COLLATE x,\n    bbb  int  NULL\n)")]
    public void TypeOptionsBelongToType(string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default with { AlignColumnDefinitions = LayoutMode.Always }));
    }

    [Theory]
    [InlineData("create table t (\na int not null,\nbbb as (a * 2 + 3 + 4) persisted,\ncc varchar(10) null\n)", "CREATE TABLE t (\n    a    int          NOT NULL,\n    bbb  AS (a * 2 + 3 + 4) PERSISTED,\n    cc   varchar(10)  NULL\n)")]
    [InlineData("create table t (\na as (b + 1),\nbbb as c\n)", "CREATE TABLE t (\n    a    AS (b + 1),\n    bbb  AS c\n)")]
    [InlineData("create table t (\na int generated always as (b * 2) stored,\nbbb int not null\n)", "CREATE TABLE t (\n    a    int            GENERATED ALWAYS AS (b * 2) STORED,\n    bbb  int  NOT NULL\n)")]
    public void ComputedColumnsAreNotMeasured(string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default with { AlignColumnDefinitions = LayoutMode.Always }));
    }

    [Theory]
    [InlineData("create table t (\na int not null, -- x\nbbb varchar(10) null -- yy\n)", "CREATE TABLE t (\n    a    int          NOT NULL, -- x\n    bbb  varchar(10)  NULL -- yy\n)")]
    [InlineData("create table t (\n-- xxxxxxxxxxxx\na int not null,\n/* y */\nbbb varchar(10) null\n)", "CREATE TABLE t (\n    -- xxxxxxxxxxxx\n    a    int          NOT NULL,\n    /* y */\n    bbb  varchar(10)  NULL\n)")]
    [InlineData("create table t (\na /* x */ int not null,\nbbb varchar(10) null\n)", "CREATE TABLE t (\n    a /* x */  int          NOT NULL,\n    bbb        varchar(10)  NULL\n)")]
    [InlineData("create table t (\na int /* x */ not null,\nbbb varchar(10) null\n)", "CREATE TABLE t (\n    a    int /* x */  NOT NULL,\n    bbb  varchar(10)  NULL\n)")]
    [InlineData("create table t (\na int not null /* x */,\nbbb varchar(10) null default 0\n)", "CREATE TABLE t (\n    a    int          NOT NULL /* x */,\n    bbb  varchar(10)  NULL      DEFAULT 0\n)")]
    [InlineData("create table t (\n/* x */ a int not null,\nbbb varchar(10) null\n)", "CREATE TABLE t (\n    /* x */ a  int          NOT NULL,\n    bbb        varchar(10)  NULL\n)")]
    [InlineData("create table t (\n/* x\ny */ a int not null,\nbbb varchar(10) null,\nc int not null\n)", "CREATE TABLE t (\n    /* x\n    y */ a int NOT NULL,\n    bbb  varchar(10)  NULL,\n    c    int          NOT NULL\n)")]
    [InlineData("create table t (\na -- x\nint not null,\nbbb varchar(10) null\n)", "CREATE TABLE t (\n    a -- x\n        int NOT NULL,\n    bbb  varchar(10)  NULL\n)")]
    [InlineData("create table t (\na int -- x\nnot null,\nbbb varchar(10) null\n)", "CREATE TABLE t (\n    a    int -- x\n        NOT NULL,\n    bbb  varchar(10)  NULL\n)")]
    [InlineData("create table t (\na int/* x */not null default 0,\nbbb varchar(10) null default 1\n)", "CREATE TABLE t (\n    a    int/* x */NOT NULL DEFAULT 0,\n    bbb  varchar(10)  NULL  DEFAULT 1\n)")]
    [InlineData("create table t (\na\n/* x */ int not null,\nbbb varchar(10) null\n)", "CREATE TABLE t (\n    a\n        /* x */ int NOT NULL,\n    bbb  varchar(10)  NULL\n)")]
    public void CommentsAreNotMeasured(string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default with { AlignColumnDefinitions = LayoutMode.Always }));
    }

    [Theory]
    [InlineData("create table t (\na int\nnot null,\nbbb varchar(10) null\n)", "CREATE TABLE t (\n    a    int\n        NOT NULL,\n    bbb  varchar(10)  NULL\n)")]
    [InlineData("create table t (\na\nvarchar(20) not null,\nbbb int null\n)", "CREATE TABLE t (\n    a\n        varchar(20) NOT NULL,\n    bbb  int  NULL\n)")]
    [InlineData("create table t (\na int not null\ndefault 0,\nbbb varchar(10) null default 1\n)", "CREATE TABLE t (\n    a    int          NOT NULL\n        DEFAULT 0,\n    bbb  varchar(10)  NULL      DEFAULT 1\n)")]
    [InlineData("create table t (\na int not null default (select b from u),\nbbb varchar(10) null default 1\n)", "CREATE TABLE t (\n    a    int          NOT NULL  DEFAULT (\n        SELECT b\n        FROM u\n    ),\n    bbb  varchar(10)  NULL      DEFAULT 1\n)")]
    [InlineData("create table t (\na enum('A',\n'B') not null,\nbbb varchar(10) null\n)", "CREATE TABLE t (\n    a    enum('A', 'B')  NOT NULL,\n    bbb  varchar(10)     NULL\n)")]
    public void PartsBelowAreNotAligned(string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default with { AlignColumnDefinitions = LayoutMode.Always }));
    }

    [Theory]
    [InlineData("create table t (\na int not null,\n/*% if (x) { */\nbbb varchar(10) null,\n/*% } */\ncc int null\n)", "CREATE TABLE t (\n    a    int          NOT NULL,\n/*% if (x) { */\n    bbb  varchar(10)  NULL,\n/*% } */\n    cc   int          NULL\n)")]
    [InlineData("create table t (\na /*% x */ int not null,\nbbb varchar(10) null\n)", "CREATE TABLE t (\n    a\n/*% x */\n    int NOT NULL,\n    bbb  varchar(10)  NULL\n)")]
    [InlineData("create table t (\na/*% x */int not null,\nbbb varchar(10) null\n)", "CREATE TABLE t (\n    a\n/*% x */\n    int NOT NULL,\n    bbb  varchar(10)  NULL\n)")]
    [InlineData("create table t (\na int not null default /*@ x */1,\nbbb varchar(10) null default 0\n)", "CREATE TABLE t (\n    a    int          NOT NULL  DEFAULT /*@ x */1,\n    bbb  varchar(10)  NULL      DEFAULT 0\n)")]
    public void DirectivesInColumnsAreNotAligned(string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default with { AlignColumnDefinitions = LayoutMode.Always }));
    }

    [Theory]
    [InlineData("create table t (\na int not null,\nbbb varchar(10) null,\ncc int null\n)", "CREATE TABLE t (\n    a      int          NOT NULL\n    , bbb  varchar(10)  NULL\n    , cc   int          NULL\n)")]
    [InlineData("create table t (\naaaaa int not null,\nb varchar(10) null\n)", "CREATE TABLE t (\n    aaaaa  int          NOT NULL\n    , b    varchar(10)  NULL\n)")]
    public void LeadingCommasAreMeasured(string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default with { AlignColumnDefinitions = LayoutMode.Always, CommaPosition = TokenPosition.Leading }));
    }

    [Theory]
    [InlineData("create table t (\n番号 int not null,\n名 varchar(10) null,\nabcde int null\n)", "CREATE TABLE t (\n    番号   int          NOT NULL,\n    名     varchar(10)  NULL,\n    abcde  int          NULL\n)")]
    [InlineData("create table t (\na int default '番号',\nbbb 型 default ''\n)", "CREATE TABLE t (\n    a    int  DEFAULT '番号',\n    bbb  型   DEFAULT ''\n)")]
    public void WideCharactersAreMeasured(string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default with { AlignColumnDefinitions = LayoutMode.Always }));
    }

    [Theory]
    [InlineData("create table t (\na int not null,\nbbb varchar(10) null\n)", "CREATE TABLE t (\n    a int NOT NULL,\n    bbb varchar(10) NULL\n)")]
    [InlineData("create table t (\n    a    int          not null,\n    bbb  varchar(10)  null\n)", "CREATE TABLE t (\n    a    int          NOT NULL,\n    bbb  varchar(10)  NULL\n)")]
    [InlineData("create table t (\n  a        int            not null,\n  bbb      varchar(10)    null\n)", "CREATE TABLE t (\n    a        int            NOT NULL,\n    bbb      varchar(10)    NULL\n)")]
    [InlineData("create table t (\n    a      int not null,\n    bbb  varchar(10) null\n)", "CREATE TABLE t (\n    a    int          NOT NULL,\n    bbb  varchar(10)  NULL\n)")]
    [InlineData("create table t (\n    a   int not null,\n    bbb varchar(10) null\n)", "CREATE TABLE t (\n    a    int          NOT NULL,\n    bbb  varchar(10)  NULL\n)")]
    [InlineData("create table t (\n    a   int         not null,\n    bbb varchar(10) null\n)", "CREATE TABLE t (\n    a   int         NOT NULL,\n    bbb varchar(10) NULL\n)")]
    [InlineData("create table t (\n    a\tint\tnot null,\n    bbb\tvarchar(10)\tnull\n)", "CREATE TABLE t (\n    a    int          NOT NULL,\n    bbb  varchar(10)  NULL\n)")]
    [InlineData("create table t (\n\ta\t\tint\t\t\tnot null,\n\tbbb\t\tvarchar(10)\tnull\n)", "CREATE TABLE t (\n    a       int         NOT NULL,\n    bbb     varchar(10) NULL\n)")]
    [InlineData("create table t (\n    a    int          not null,\n    bbb  varchar(10)  null,\n    cc varchar(20) null\n)", "CREATE TABLE t (\n    a    int          NOT NULL,\n    bbb  varchar(10)  NULL,\n    cc   varchar(20)  NULL\n)")]
    [InlineData("create table t (\n    a    int          not null,\n    bbb  varchar(10)  null,\n    primary key    (a)\n)", "CREATE TABLE t (\n    a    int          NOT NULL,\n    bbb  varchar(10)  NULL,\n    PRIMARY KEY (a)\n)")]
    [InlineData("create table t (a    int          not null,\n                 bbb  varchar(10)  null)", "CREATE TABLE t (\n    a    int          NOT NULL,\n    bbb  varchar(10)  NULL\n)")]
    [InlineData("create table t (a    int          not null, bbb  varchar(10)  null\n)", "CREATE TABLE t (\n    a    int          NOT NULL,\n    bbb  varchar(10)  NULL\n)")]
    [InlineData("create table t (a    int, bbb  varchar(10))", "CREATE TABLE t (a int, bbb varchar(10))")]
    [InlineData("create table t (\n    a    varchar(10)not null,\n    bbb  int        null\n)", "CREATE TABLE t (\n    a    varchar(10)  NOT NULL,\n    bbb  int          NULL\n)")]
    [InlineData("create table t (\n    a     int,\n    bbb   as (a + 1),\n    cc    int\n)", "CREATE TABLE t (\n    a     int,\n    bbb   AS (a + 1),\n    cc    int\n)")]
    [InlineData("create table t (\n    a    int  not null  default 0,\n    bbb  int  null      default 1\n)", "CREATE TABLE t (\n    a    int  NOT NULL  DEFAULT 0,\n    bbb  int  NULL      DEFAULT 1\n)")]
    [InlineData("create table t (\n    a    int  not null  default 0,\n    bbb  int            default 1\n)", "CREATE TABLE t (\n    a    int  NOT NULL  DEFAULT 0,\n    bbb  int            DEFAULT 1\n)")]
    [InlineData("create table t (a    int\n)", "CREATE TABLE t (\n    a  int\n)")]
    public void AlignmentIsPreserved(string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default with { AlignColumnDefinitions = LayoutMode.Preserve }));
    }

    [Theory]
    [InlineData("create table t (\n    a      int          not null\n    , bbb  varchar(10)  null\n)", "CREATE TABLE t (\n    a      int          NOT NULL\n    , bbb  varchar(10)  NULL\n)")]
    [InlineData("create table t (\n      a    int          not null\n    , bbb  varchar(10)  null\n)", "CREATE TABLE t (\n    a      int          NOT NULL\n    , bbb  varchar(10)  NULL\n)")]
    [InlineData("create table t (\n    a    int          not null,\n    bbb  varchar(10)  null\n)", "CREATE TABLE t (\n    a      int          NOT NULL\n    , bbb  varchar(10)  NULL\n)")]
    public void AlignmentOfLeadingCommasIsPreserved(string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default with { AlignColumnDefinitions = LayoutMode.Preserve, CommaPosition = TokenPosition.Leading }));
    }

    [Theory]
    [InlineData("create table t (\n    a    int          not null  default 0,\n    bbb  varchar(10)  null      default 1\n)", "CREATE TABLE t (\n    a int NOT NULL DEFAULT 0,\n    bbb varchar(10) NULL DEFAULT 1\n)")]
    [InlineData("create table t (\n    a\tint\tnot null\n)", "CREATE TABLE t (\n    a int NOT NULL\n)")]
    public void AlignmentIsRemoved(string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default with { AlignColumnDefinitions = LayoutMode.Never }));
    }

    [Theory]
    [InlineData("create table t (\na varchar(10) check (a in (1, 234)),\nbbbbbbbbbbbb int\n)", "CREATE TABLE t (\n    a             varchar(10)  CHECK (a IN (1, 234)),\n    bbbbbbbbbbbb  int\n)")]
    [InlineData("create table t (\na varchar(10) check (a in (1, 2345)),\nbbbbbbbbbbbb int\n)", "CREATE TABLE t (\n    a             varchar(10)  CHECK (\n        a IN (1, 2345)\n    ),\n    bbbbbbbbbbbb  int\n)")]
    public void AlignmentIsNotMeasured(string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default with { AlignColumnDefinitions = LayoutMode.Always, MaxLineLength = 40 }));
    }

    [Theory]
    [InlineData("create table t (\na int not null,\nbbb varchar(10) null\n)", "CREATE TABLE t (\n\ta    int          NOT NULL,\n\tbbb  varchar(10)  NULL\n)")]
    public void IndentationIsNotMeasured(string source, string expected)
    {
        Assert.Equal(expected, FormattingSource.Format(source, FormatterOptions.Default with { AlignColumnDefinitions = LayoutMode.Always, IndentStyle = IndentStyle.Tab }));
    }
}
