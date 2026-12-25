namespace BeaverKnife.FormatSql.Core.Syntax;

using BeaverKnife.FormatSql.Core.Formatting;
using BeaverKnife.FormatSql.Core.Options;

public sealed class WordRoleReaderTests
{
    private const SqlTokenRoles WordRoles = SqlTokenRoles.Keyword | SqlTokenRoles.ExtraKeyword | SqlTokenRoles.Function | SqlTokenRoles.DataType | SqlTokenRoles.Identifier;

    [Theory]
    [InlineData("select id, COUNT(*), SUM(t.price) as total from users t where LOWER(name) like 'a%' order by id desc")]
    [InlineData("select LEFT(a, 3), RIGHT(a, 2), IF(a, b, c), REPLACE(a, b, c), INSERT(a, 1, 2, 'x'), CHAR(10), DATE(a), YEAR(a), USER() from t")]
    [InlineData("select F(), F(*), F(distinct a), F(all a), F((a)), F(G()), F (a), F /* a */ (a) from t")]
    [InlineData("select \"f\"(1), [f](2), \"a\".\"b\"(3), F(\"a\"), array[1], a[b], ROW(1, 2) from t")]
    [InlineData("select t.sysdate, sysdate.a, a as sysdate, b sysdate from t sysdate")]
    [InlineData("select a, SYSDATE - 1, SYSDATE + 1 b, CURRENT_DATE, SYSDATE c from t where a < SYSDATE and SYSDATE > a and CURRENT_DATE between a and b")]
    [InlineData("select null sysdate, 1 sysdate, 'a' sysdate, (a) sysdate, F(a) sysdate, @p sysdate, :a sysdate, ? sysdate, a::int sysdate, a sysdate from t")]
    [InlineData("select case when COUNT(*) > 0 then MAX(a) else MIN(b) end as x, case F(a) when G(1) then SYSDATE else F(1) end sysdate from t")]
    [InlineData("select ROW_NUMBER() over (partition by F(a) order by b rows between unbounded preceding and current row) c, LAG(a, 1) ignore nulls over (order by a) from t")]
    [InlineData("select LISTAGG(a, ',') within group (order by F(a)), COUNT(*) filter (where a > G(1)), GROUP_CONCAT(distinct a order by F(b) separator ',') from t")]
    [InlineData("select SUM(a) over w, SUM(a) over (w order by b) from t window w as (partition by a order by F(b)), x as (w)")]
    [InlineData("select TRIM(both ' ' from F(a)), TRIM(leading F(a) from b), EXTRACT(year from SYSDATE), SUBSTRING(a from F(1) for 3), POSITION('a' in b) from t")]
    [InlineData("select a div F(b), a mod F(b), a at time zone F(b), a + interval F(b) month, a + interval 1 day from t")]
    [InlineData("select * from t where a = any(select F(b) from t) and not exists (select 1 from t where F(a) = 1) and a in (1, F(2)) and a not in (select F(a) from t)")]
    [InlineData("select * from t where a rlike F(b) and not F(a) and a is distinct from SYSDATE and a like F(b) escape 'a' and a similar to F(b)")]
    [InlineData("select * from t group by a, F(b), rollup(a, F(b)), grouping sets((a), cube(b)) having SUM(a) > 1 order by F(a) desc nulls last, SYSDATE offset 10 rows fetch next 5 rows only")]
    [InlineData("select a from t limit 10 offset F(5)")]
    [InlineData("select ANY(a), SOME(a), CUBE(a), ROLLUP(a), GROUPING(a), MOD(a, b), MATCH(a) from t")]
    [InlineData("select a from t where match (b, c) against (F(d) in boolean mode) and a mod F(b) = 0 and (a, b) overlaps (F(c), d)")]
    [InlineData("select a from t start with (F(a) = 1) and G(b) = 2 connect by nocycle prior F(c) = d order siblings by F(e)")]
    [InlineData("select * from UNNEST(a) with ordinality x (b, c), t for system_time all y (d), F(1) with ordinality sysdate")]
    [InlineData("select a at local sysdate, a at time zone SYSDATE, a at time zone b sysdate, SYSDATE at local from t")]
    [InlineData("select * from t tablesample bernoulli (F(1)) repeatable (G(2)) x (a), u tablesample (10 percent) y (b)")]
    [InlineData("select all F(a) from t union all select G(b) from t except select 1")]
    [InlineData("select top 10 F(a), b from t")]
    [InlineData("select top 10 SYSDATE from t")]
    [InlineData("select top @n SYSDATE from t")]
    [InlineData("select top (10) SYSDATE, a sysdate from t")]
    [InlineData("select distinct top (10) percent F(a) from t")]
    [InlineData("select top 5 with ties F(a) from t")]
    [InlineData("select distinct on (a, G(b)) F(c), d from t")]
    [InlineData("select distinct on (a) SYSDATE from t")]
    [InlineData("select F(1) into sysdate from t")]
    [InlineData("select * from GENERATE_SERIES(1, 10) as g (n), UNNEST(a) as x (a, b), F(1) x (a, b), G(H(1)) as g")]
    [InlineData("select * from users u (id, name), \"t\" x (b), dbo.f(2) y (c), c.d z (e), F(1) sysdate where a = F(1)")]
    [InlineData("select * from a join b x (c) on a.id = x.c and F(a) = 1 and SYSDATE > a, c y (d) join lateral F(3) z (e) on SYSDATE < z.e")]
    [InlineData("select * from a cross apply F(b) x outer apply dbo.f(a.b) y left join F(1) z on SYSDATE = 1 join c using (id) natural join F(2)")]
    [InlineData("select * from (a x join b y (c) on x.a = F(y.c)) join (select F(1) from a x (b)) z on true, (values (1, F(2))) w (c, d)")]
    [InlineData("select * from t where a in (select F(a) from b x (a), c) and G(a) = 1")]
    [InlineData("select * from t pivot (SUM(a) for b in (c, d)) as p, u unpivot (a for b in (c, d)) q")]
    [InlineData("select * from users (nolock), dbo.users (nolock), users u (nolock), users as u (nolock), a.b.users (updlock, holdlock)")]
    [InlineData("select * from users with (nolock, index(ix_name)) join b with (index (ix_a, ix_b), forceseek) on b.id = F(users.id)")]
    [InlineData("select * from users option (recompile, maxdop 1, optimize for (@p = 1), use hint ('x'), label (a))")]
    [InlineData("with a (id, name) as (select 1, F(2)), b as materialized (select COUNT(*) from a) select * from a, b x (c)")]
    [InlineData("insert into dbo.users (id, left) select id, LEFT(name, 1) from t")]
    [InlineData("insert into users as u (id) output F(inserted.id) into ids (id) values (F(1)), (SYSDATE)")]
    [InlineData("insert into #temp (id) values (default, F(1))")]
    [InlineData("insert into t (sysdate, a) values (SYSDATE, 1)")]
    [InlineData("insert into t (a) values (1) on conflict (a) do update set b = excluded.b, c = NOW() where t.a > F(1) returning id, F(id) as x")]
    [InlineData("insert into t (a) values (1) on duplicate key update b = VALUES(b), c = SYSDATE")]
    [InlineData("insert into t exec dbo.getusers 1, @p output")]
    [InlineData("update t set a = F(1), b = SYSDATE, (c, d) = (select 1, F(2)) from x y (a), z where F(a) = 1 returning F(t.a)")]
    [InlineData("update top (10) t set a = F(1)")]
    [InlineData("delete from t using a x (b), c y (d) where F(x.b) = 1")]
    [InlineData("merge into t using users s (a, b) on t.a = s.a and SYSDATE > t.b when matched and G(s.b) = 1 then update set a = F(1) when not matched then insert (a, b) values (G(1), 2);")]
    [InlineData("merge into dbo.t with (holdlock) as t using F(1) as s (a) on t.a = F(s.a) when matched then delete;")]
    [InlineData("create table t (id int default F(1), a datetime default GETDATE(), b decimal(10, 2) check (b > 0 and F(b) = 1), c as (a * G(2)) persisted, d as F(1))")]
    [InlineData("create table t (a timestamp default CURRENT_TIMESTAMP on update CURRENT_TIMESTAMP, b int generated always as (a + F(1)) stored, c int references x (c), d int identity(1, 1))")]
    [InlineData("create table dbo.t (id int, constraint pk_t primary key clustered (id asc, a) with (fillfactor = 70), foreign key (a) references b (c), check (F(a) > 1))")]
    [InlineData("create table t (id int, primary key (id, a(10)), unique (a(5)), index (a(3)), index ix using btree (a(4)), fulltext index ft (a), unique key uk (a(2) desc, id), key (a(1)))")]
    [InlineData("create table if not exists t (a int) partition by range (YEAR(a)) (partition p0 values less than (2000), partition p1 values less than (F(1)))")]
    [InlineData("create table t (a int) partition by list (a)")]
    [InlineData("create table t partition of x for values from (F(1)) to (2)")]
    [InlineData("create table t (a, b) as select F(a), c from x with no data")]
    [InlineData("create unique index ix on t (a, b desc) include (c, d) where a is not null and F(a) = 1")]
    [InlineData("create index ix on t using btree (LOWER(a), (a + F(b)), c varchar_pattern_ops, F(a) desc)")]
    [InlineData("create index ix on dbo.t (a(10), F(a, 1), G(b), F(10, 1), F(G(10)), b(5) desc) with (fillfactor = 70)")]
    [InlineData("create index ix on t (a) with (data_compression = page on partitions (1, 2))")]
    [InlineData("create index concurrently if not exists ix on only t using gin (a)")]
    [InlineData("create or replace view v (a, b) as select F(1), 2 from t with check option")]
    [InlineData("select * from t where /*% if (a) { */ a = 1 /*% } else { */ F(a) = 2 /*% } */ and b = G(1)")]
    [InlineData("select a, /*% if (a) { */ F(a) /*% } else { */ SYSDATE /*% } */ b, a /*% if (a) { */ sysdate /*% } else { */ sysdate /*% } */ from t")]
    [InlineData("select a, /*% if (a) { */ b, /*% if (b) { */ c /*% } else { */ SYSDATE /*% } */ /*% } else { */ SYSDATE /*% } */ from t")]
    [InlineData("select a, /*% if (a) { */ b /*% if (b) { */ sysdate /*% } */ /*% } else { */ SYSDATE /*% } */ from t")]
    [InlineData("select SYSDATE /*% } */ sysdate, /*% } else { */ SYSDATE, a /*% } else { */ sysdate from t")]
    [InlineData("select * from t where a = %s and b = F(%s) and c = F(%(from)s, 1) and F(a) % (b) = 1 limit %(select)s")]
    [InlineData("update %s set a = %s, b = F(%d) where id in %s")]
    public void FunctionsAreRead(string expected)
    {
        Assert.Equal(expected, Mark(expected, static x => x.HasFlag(SqlTokenRoles.Function)));
    }

    [Theory]
    [InlineData("select CURRENT_CATALOG, CURRENT_DATE, CURRENT_ROLE, CURRENT_SCHEMA, CURRENT_TIME, CURRENT_TIMESTAMP, CURRENT_USER, SESSION_USER, SYSTEM_USER from t")]
    [InlineData("select LOCALTIME, LOCALTIMESTAMP, SYSDATE, SYSTIMESTAMP, UTC_DATE, UTC_TIME, UTC_TIMESTAMP, user, getdate, now, count from t")]
    public void FunctionsWithoutParenthesesAreRead(string expected)
    {
        Assert.Equal(expected, Mark(expected, static x => x.HasFlag(SqlTokenRoles.Function)));
    }

    [Theory]
    [InlineData("select cast(a as DECIMAL(10, 2)), try_cast(a as INT), cast(a as VARCHAR(MAX)) collate b, cast(a as MYTYPE), cast(a as dbo.mytype) from t")]
    [InlineData("select cast(a as CHARACTER VARYING(10)), cast(a as TIMESTAMP WITH TIME ZONE), cast(a as DOUBLE PRECISION), cast(a as SIGNED INTEGER) from t")]
    [InlineData("select cast(a as VARCHAR(10) CHARACTER SET utf8mb4), cast(a as CHAR CHARSET utf8), cast(a as VARCHAR(10) collate b) from t")]
    [InlineData("select cast(f(a) as INT), cast((select max(a) as b from t) as INT), cast(case when a = 1 then 'a' end as VARCHAR(10)), cast(cast(a as INT) as CHAR) from t")]
    [InlineData("select parse(a as DATE using 'a'), try_parse(a as DATETIME2(3) using 'a'), safe_cast(a as STRING), treat(a as MYTYPE), xmlcast(a as CHAR), xmlserialize(content a as CLOB) from t")]
    [InlineData("select convert(VARCHAR(10), a, 112), convert(INT, a), try_convert(DATE, a, 103), convert(VARCHAR(MAX), a), convert(NVARCHAR(10), f(a, 1), 111) from t")]
    [InlineData("select convert(a, CHAR), convert(a, DECIMAL(10, 2)), convert(f(a), CHAR(10)), convert(a, CHAR CHARACTER SET utf8mb4), convert(DATE, date), convert(date + 1, CHAR) from t")]
    [InlineData("select convert(a using utf8mb4), convert(a, b, c), convert(a), convert(a, b), convert(mytype, a), convert(date.a, b), convert(a, char, b), convert() from t")]
    [InlineData("select convert(DOUBLE PRECISION, a), convert(DATE, date, 1), convert(DATETIME, a), convert(a, SIGNED), cast(convert(INT, a) as CHAR) from t")]
    [InlineData("select a::INT, a::NUMERIC(10, 2), a::TEXT[], a::public.mytype, a::MYTYPE, a::INT::TEXT, (a + b)::BIGINT, f(a)::DATE, 'a'::INTERVAL as b from t")]
    [InlineData("select a::INT b, a::DATE date, a::MYTYPE b, a::TEXT text from t where a::INT = 1 and a::MYTYPE < b")]
    [InlineData("select a::BIT VARYING(3) b, a::CHAR VARYING b, a::CHARACTER VARYING(10) b, a::NCHAR VARYING b, a::NATIONAL CHAR(1) b, a::NATIONAL CHARACTER VARYING(1) b from t")]
    [InlineData("select a::DOUBLE PRECISION b, a::TIME WITH TIME ZONE b, a::TIME(3) WITHOUT TIME ZONE b, a::TIMESTAMP WITHOUT TIME ZONE b, a::TIMESTAMP(3) WITH LOCAL TIME ZONE b from t")]
    [InlineData("select a::INTERVAL YEAR TO MONTH b, a::INTERVAL DAY TO SECOND(3) b, a::INTERVAL HOUR TO MINUTE b, a::INTERVAL MINUTE TO SECOND b, a::INTERVAL DAY TO HOUR b from t")]
    [InlineData("select a::INTERVAL MONTH b, a::INTERVAL HOUR b, a::INTERVAL SECOND b, a::INT varying, a::DOUBLE zone from t")]
    [InlineData("select geography::point(1, 2, 4326), a::GEOMETRY(POINT, 4326), a::\"x\"(1), a::int.b from t")]
    [InlineData("select a::INT (select b from c), a::INT(1) (f(b)) from t")]
    [InlineData("select DATE '1', TIMESTAMP '1', INTERVAL '1 day', TIME '1', TIMESTAMP WITH TIME ZONE '1', TIME(3) '1', INTERVAL(6) '1' from t where a >= DATE '1' and b < now() - INTERVAL '1'")]
    [InlineData("select date, time, timestamp, interval, a.date, date.a, char 'a', a 'b', date + '1', date('a') 'b', date(a, 1) 'b' from t where date = 1 and time > '1'")]
    [InlineData("select a date, b as time, c interval 'a', a.date '1', INTERVAL '1' day, interval 1 day from t date")]
    [InlineData("select cast(a /* b */ as /* c */ DECIMAL /* d */ (10, 2)), a /* b */ :: /* c */ NUMERIC /* d */ (10, 2), DATE /* b */ '1' from t")]
    [InlineData("select convert(/* b */ INT /* c */, a), convert(a, /* b */ CHAR /* c */ (10)) from t")]
    [InlineData("create table t (id INT not null, a VARCHAR(10) character set utf8mb4 collate utf8mb4_bin, b TIMESTAMP WITH TIME ZONE default a, c dbo.mytype, d MYTYPE null, e INT UNSIGNED not null, f TEXT[])")]
    [InlineData("create table t (date DATE, time TIME, timestamp TIMESTAMP(3), key INT, text TEXT, a DATE default DATE '1', b INT default null, c DOUBLE PRECISION, d VARCHAR(MAX))")]
    [InlineData("create table #t (a INT, b ENUM('a', 'b'), c SET('a', 'b'), d as (cast(a as INT) + a::INT)) engine = innodb default charset = utf8mb4")]
    [InlineData("select /*% if (a) { */ a::INT /*% } else { */ DATE '1' /*% } */ b from t")]
    [InlineData("select convert(int,), convert(INT, a), cast(a), cast(), cast(b as INT) from t")]
    [InlineData("create table t (a VARCHAR(MAX) masked with (function = 'x') null, b CHAR(16) collate c encrypted with (d = e, f = g) not null, h TEXT storage external compression i, j INT sparse, k POINT srid 0)")]
    [InlineData("create table t (a VARCHAR(10) character set b collate c invisible, d COMPRESSION not null, e INT UNSIGNED visible, f NUMBER generated always as identity (nocache noorder))")]
    public void DataTypesAreRead(string expected)
    {
        Assert.Equal(expected, Mark(expected, static x => x.HasFlag(SqlTokenRoles.DataType)));
    }

    [Theory]
    [InlineData("BIGINT", "BINARY", "BIT", "BLOB", "BOOL", "BOOLEAN", "BPCHAR", "BYTEA", "CHAR", "CHARACTER", "CLOB", "DATE", "DATETIME", "DATETIME2", "DATETIMEOFFSET", "DEC", "DECIMAL", "DOUBLE")]
    [InlineData("FLOAT", "FLOAT4", "FLOAT8", "GEOGRAPHY", "GEOMETRY", "HALFVEC", "HIERARCHYID", "IMAGE", "INT", "INT2", "INT4", "INT8", "INTEGER", "INTERVAL", "JSON", "JSONB", "MONEY", "NATIONAL")]
    [InlineData("NCHAR", "NTEXT", "NUMBER", "NUMERIC", "NVARCHAR", "NVARCHAR2", "RAW", "REAL", "ROWVERSION", "SIGNED", "SMALLDATETIME", "SMALLINT", "SMALLMONEY", "SPARSEVEC", "SQL_VARIANT", "SYSNAME")]
    [InlineData("TEXT", "TIME", "TIMESTAMP", "TIMESTAMPTZ", "TIMETZ", "TINYINT", "UNIQUEIDENTIFIER", "UNSIGNED", "UUID", "VARBINARY", "VARBIT", "VARCHAR", "VARCHAR2", "VECTOR", "XML", "YEAR")]
    public void TypesOfConvertAreRead(params string[] types)
    {
        Assert.All(types, static x => Assert.Equal($"select convert({x}, a) from t", Mark($"select convert({x}, a) from t", static x => x.HasFlag(SqlTokenRoles.DataType))));
    }

    [Theory]
    [InlineData("select ID, count(*), sum(T.PRICE) as TOTAL from USERS T where lower(NAME) like 'a%' and T.KEY = 1 order by ID desc")]
    [InlineData("select KEY, VALUE, TYPE, NAME, STATUS, LEVEL, TEXT, COUNT, SUM, LEFT, RIGHT, USER, DATE from T")]
    [InlineData("select A.B, A.*, A.KEY, T.DATE, A.LOCATION.LAT, DBO.f(A), A.SYSDATE, SYSDATE.A, A . B from DBO.T")]
    [InlineData("select A B, A as B, 1 C, 'a' SYSDATE, (A) F, null I, case when A then B end J, A::int K from T L")]
    [InlineData("select * from T where A = TRUE and B is FALSE and not C")]
    [InlineData("select dateadd(DAY, 1, A), extract(YEAR from B), trim(both ' ' from C), A + INTERVAL 1 DAY, A at time zone 'a' from T")]
    [InlineData("select cast(A as varchar(10) character set UTF8MB4), cast(A as char charset UTF8), convert(A using UTF8MB4), A::PUBLIC.MYTYPE from T")]
    [InlineData("select DATE, TIME, A.DATE, DATE.A, INTERVAL from T where DATE = 1 order by TIME")]
    [InlineData("select * from A X (B, C), F G, f(1) as Y (D), (select 1) as Z (E), DBO.USERS (nolock), USERS U (nolock)")]
    [InlineData("select * from T with (nolock, index(IX_A), index (IX_B, IX_C), index = IX_D) option (recompile, maxdop 1, label (A), label = B)")]
    [InlineData("select * from openjson(@a) with (NOLOCK INT '$.a', INDEX INT) X, T with (NOLOCK, A), U with (A = 1, NOLOCK), v (SNAPSHOT), NOLOCK (nolock)")]
    [InlineData("select coalesce(NOLOCK, 0), f(NOLOCK) from T NOLOCK where NOLOCK in (NOLOCK, ROWLOCK) option (table hint (DBO.NOLOCK, nolock))")]
    [InlineData("select * from T pivot (max(A) for B in (C, D)) P, U unpivot (A for B in (C, D)) Q option (hash group, keep plan, optimize for (@p unknown))")]
    [InlineData("select A MOD, DIV B, C as ROLLUP from T CUBE, U AT where PRIOR = 1 and XOR = MATCH")]
    [InlineData("select next value for S, next value for DBO.S from T for update of A")]
    [InlineData("select max(A) over W, B over (W order by A) from T window W as (partition by A)")]
    [InlineData("with A (B) as (select C from D) select * from A")]
    [InlineData("insert into USERS (ID, NAME) output INSERTED.ID into IDS (ID) values (1, A)")]
    [InlineData("insert into #TEMP (ID) select ID from #OTHER where f(#OTHER.A) = 1")]
    [InlineData("insert into T exec DBO.GETUSERS 1, @p OUTPUT")]
    [InlineData("insert into T exec GETUSERS @a")]
    [InlineData("select A into #T from T")]
    [InlineData("update T U set A = B, U.C = X.D from X where U.ID = X.ID")]
    [InlineData("update SYSDATE S set A = 1, B = sysdate")]
    [InlineData("update or ignore SYSDATE, only UTC_DATE set A = 1")]
    [InlineData("update low_priority ignore SYSDATE set A = 1")]
    [InlineData("update top (1) percent SYSDATE set A = 1")]
    [InlineData("delete from only SYSDATE where A = sysdate")]
    [InlineData("delete top (1) SYSDATE, UTC_DATE from T")]
    [InlineData("insert ignore SYSDATE values (sysdate)")]
    [InlineData("with SYSDATE as (select sysdate), UTC_DATE as (select A from B) select A from only SYSDATE, only UTC_DATE")]
    [InlineData("select A from (SYSDATE X join (UTC_DATE Y cross join only SYSDATE) on X.A = sysdate) fetch first 1 rows only")]
    [InlineData("merge SYSDATE using only UTC_DATE U on U.A = sysdate when matched then delete")]
    [InlineData("merge top (1) into only SYSDATE T using U on T.A = U.A when matched then delete")]
    [InlineData("merge into DBO.T with (holdlock) as T using U S (A, B) on T.A = S.A when matched then delete output $action;")]
    [InlineData("create table DBO.T (ID int not null, DATE date, constraint PK primary key (ID asc, A), foreign key (A) references B (C), index IX (A(10)), key IY using BTREE (A)) engine = INNODB")]
    [InlineData("create table T (A int collate JAPANESE_CI_AS, B varchar(10) character set UTF8) partition by hash (A)")]
    [InlineData("create table T (A text, fulltext FT (A), spatial SP (B), C int default next value for SYSDATE)")]
    [InlineData("create table T (A int) partition by range columns (A, B)")]
    [InlineData("create table T (A int) partition by list columns (A)")]
    [InlineData("create table T (A int) partition by range (A) (partition SYSDATE values less than (1))")]
    [InlineData("create table SYSDATE as select A from B")]
    [InlineData("create index if not exists SYSDATE on T (A)")]
    [InlineData("create index IX on only SYSDATE using BTREE (A)")]
    [InlineData("create index IX on T using BTREE (lower(A), B VARCHAR_PATTERN_OPS, C(10) desc) include (D) tablespace TS")]
    [InlineData("create index IX on T (SYSDATE, lower(A), (A + sysdate)) include (UTC_DATE)")]
    [InlineData("create table T (A int, key (SYSDATE), check (A < sysdate)) inherits (SYSDATE)")]
    [InlineData("create table T (A int) partition by range (SYSDATE) subpartition by hash (SYSDATE)")]
    [InlineData("create table T (A int) partition by list (SYSDATE) subpartition by range columns (SYSDATE, UTC_DATE)")]
    [InlineData("create view DBO.V (A, B) with schemabinding as select C from D")]
    [InlineData("create view V (A, SYSDATE) as select sysdate")]
    [InlineData("select /*% if (a) { */ A /*% } else { */ B /*% } */ C, /*# d */ E from T order by /*# f */ G")]
    public void NamesAreRead(string expected)
    {
        Assert.Equal(expected, Mark(expected, static x => x.HasFlag(SqlTokenRoles.Identifier)));
    }

    [Theory]
    [InlineData("select dbo.F(a), dbo.F(a).G(b), a.b.C(d, e(1)), t.SYSDATE(), sysdate.A(), a . F (b), a.location.lat from t")]
    [InlineData("select geography::POINT(1, 2, 4326), a::FOO(1), a::date, a::x.F(1) from t")]
    [InlineData("select * from dbo.GETUSERS(1) u outer apply dbo.F(a.b) x cross apply t.data.NODES('/a/b') as y (z) where y.z.VALUE('.', 'int') = 1")]
    [InlineData("select @b.VALUE('x', 'int'), :user.NAME, :user.ADDRESS.CITY, :a + f(:b), $(a).B from t where a = :user.NAME and b = f(:user.ID) and c = @x.Y.Z(1)")]
    [InlineData("with xmlnamespaces ('a' as NS, default 'b') select a.VALUE('(/ns:a)[1]', 'int') from t")]
    [InlineData("insert into t select xmlnamespaces('a' as NS, F(B)), a from t")]
    [InlineData("select a /* b */ . C /* d */ (1), dbo.\"f\"(1) from t")]
    [InlineData("select * from t where a = /*@ b */'c' and d = /*@ e */F and g = /*@ h */I(1) and j = /*@ k */L.M and n = /*@ o */SYSDATE")]
    [InlineData("select * from t where a = /*@ b */DATE'1' and c = /*@ d */-E and f in /*@ g */(1, 2) and h = /* i */J")]
    [InlineData("select a from t where b <%S and c <%(d)s")]
    public void FixedWordsAreRead(string expected)
    {
        Assert.Equal(expected, Mark(expected, static x => (x & WordRoles) == SqlTokenRoles.None));
    }

    [Theory]
    [InlineData("cast false", "", "SELECT CAST(a AS int), b FROM t WHERE c = FALSE")]
    [InlineData("Cast FALSE", "", "SELECT CAST(a AS int), b FROM t WHERE c = FALSE")]
    [InlineData("int decimal date", "", "SELECT cast(a AS INT), a::DECIMAL(10, 2), DATE '1', DATE FROM t")]
    [InlineData("a", "", "SELECT A, t.a, a.b, A b, \"a\", A(1), dbo.a(1) FROM A")]
    [InlineData("sysdate getusers", "", "SELECT SYSDATE FROM t SYSDATE, GETUSERS(1), dbo.getusers(1)")]
    [InlineData("name nolock", "", "SELECT NAME, a AS NAME FROM t WITH (NOLOCK, foo)")]
    [InlineData("ns", "", "WITH XMLNAMESPACES ('a' AS NS) SELECT a FROM t")]
    [InlineData("containing f", "", "SELECT a CONTAINING sysdate, a CONTAINING F(b), @p.f, :a.f FROM t")]
    [InlineData("id", "", "CREATE TABLE t (ID int NOT NULL, a int, PRIMARY KEY (ID))")]
    [InlineData("b c", "", "SELECT * FROM t WHERE a = /*@ b */B AND d = /*@ c */-c")]
    [InlineData("s", "", "SELECT a FROM t WHERE b <%s")]
    [InlineData("", "as", "SELECT cast(a as int) as b FROM t")]
    [InlineData("", "AS From", "SELECT cast(a as int) as b from t")]
    [InlineData("as cast", "as", "SELECT CAST(a as int) as b FROM t")]
    [InlineData("", "null not", "CREATE TABLE t (id int not null, a int null)")]
    [InlineData("", "nolock recompile", "SELECT * FROM t WITH (nolock, ROWLOCK) OPTION (recompile, HASH JOIN)")]
    [InlineData("", "mod time", "SELECT a mod b, a AT time ZONE b, a DIV b FROM t")]
    [InlineData("", "count a", "SELECT count(a) FROM t")]
    public void KeywordListsAreApplied(string extra, string ignored, string expected)
    {
        Assert.Equal(expected, Mark(expected, static x => WordCase.Get(x, FormatterOptions.Default) == LetterCase.Upper, extra, ignored));
    }

    [Theory]
    [InlineData("select a containing SYSDATE, a containing F(b), containing SYSDATE from t containing SYSDATE")]
    [InlineData("select a from t where a = containing and SYSDATE = 1")]
    public void FunctionsBehindExtraKeywordsAreRead(string expected)
    {
        Assert.Equal(expected, Mark(expected, static x => x.HasFlag(SqlTokenRoles.Function), "containing"));
    }

    private static string Mark(string text, Predicate<SqlTokenRoles> isMarked, string extra = "", string ignored = "")
    {
        var source = String.Concat(text.Select(Char.ToLowerInvariant));
        var nesting = SyntaxSource.Read(source);
        var statement = Assert.Single(StatementReader.Read(nesting, TestContext.Current.CancellationToken));
        var queries = new SqlQueries(nesting);
        queries.Read(statement);
        var roles = new SqlTokenRoles[nesting.Tokens.Length];
        TokenRoleReader.Read(nesting, queries, roles);
        WordRoleReader.Read(nesting, queries, new KeywordLists(extra.Split(' '), ignored.Split(' ')), roles);

        var output = source.ToCharArray();
        foreach (var (token, role) in nesting.Tokens.ToArray().Zip(roles))
        {
            var range = output.AsSpan(token.Range.Offset, token.Range.Length);
            if (((token.Kind == SqlTokenKind.Word) || (range[0] == '#')) && isMarked(role))
            {
                source.AsSpan(token.Range.Offset, token.Range.Length).ToUpperInvariant(range);
            }
        }

        return new string(output);
    }
}
