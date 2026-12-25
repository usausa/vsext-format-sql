namespace BeaverKnife.FormatSql.Core.Syntax;

internal static class QueryPhrases
{
    private static readonly KeywordPhrases Common = new("""
        AT TIME ZONE
        PIVOT (FOR
        PIVOT XML
        UNPIVOT (FOR
        UNPIVOT EXCLUDE|INCLUDE NULLS
        """);

    public static KeywordPhrases Table { get; } = Common.With("""
        AND MAXVALUE
        AS OF PERIOD FOR
        AS OF SCN|TIMESTAMP
        FOR SYSTEM_TIME ALL|BETWEEN|FROM
        FOR SYSTEM_TIME AS OF
        FOR SYSTEM_TIME CONTAINED IN
        x FORCE|IGNORE|USE INDEX|KEY
        FORCE|IGNORE|USE INDEX|KEY FOR JOIN
        INDEXED BY
        NOT INDEXED
        , ONLY y
        OVERRIDING SYSTEM|USER VALUE
        x PARTITION|SUBPARTITION (
        PARTITION|SUBPARTITION FOR (
        x TABLESAMPLE y
        x TABLESAMPLE BERNOULLI|SYSTEM
        VERSIONS BETWEEN SCN|TIMESTAMP
        VERSIONS BETWEEN SCN|TIMESTAMP MINVALUE
        x WITH ORDINALITY
        """);

    public static KeywordPhrases Period { get; } = Table.With("TO");

    public static KeywordPhrases Expression { get; } = Common.With("""
        ( ALL y
        = ALL|ANY|SOME (
        x AT LOCAL
        BETWEEN ASYMMETRIC|SYMMETRIC y
        CONNECT_BY_ROOT y
        CURRENT OF
        x DIV|MOD|XOR y
        x IGNORE|RESPECT NULLS
        x MATCH y
        MEMBER OF
        x NOT MATCH
        x OVERLAPS (
        x PLACING y
        x SEPARATOR y
        x SOUNDS LIKE
        """);

    public static KeywordPhrases Hierarchy { get; } = Expression.With("PRIOR y");

    public static KeywordPhrases Grouping { get; } = Expression.With("""
        CUBE|ROLLUP (
        GROUPING SETS
        WITH CUBE|ROLLUP
        """);

    public static KeywordPhrases Frame { get; } = Expression.With("""
        EXCLUDE CURRENT ROW
        EXCLUDE GROUP|TIES
        EXCLUDE NO OTHERS
        """);

    public static KeywordPhrases Sample { get; } = Expression.With("PERCENT|ROWS");

    public static KeywordPhrases Search { get; } = Expression.With("""
        IN BOOLEAN MODE
        IN NATURAL LANGUAGE MODE
        WITH QUERY EXPANSION
        """);

    public static KeywordPhrases Hint { get; } = Expression.With("x UNKNOWN");

    public static KeywordPhrases Output { get; } = Expression.With("""
        BINARY BASE64
        ELEMENTS ABSENT|XSINIL
        ELEMENTS|INCLUDE_NULL_VALUES|ROOT|TYPE|WITHOUT_ARRAY_WRAPPER|XMLDATA|XMLSCHEMA
        """);
}
