namespace BeaverKnife.FormatSql.Core.Syntax;

using System.Collections.Frozen;

internal static class SqlWords
{
    private const int MaxPhraseLength = 32;

    private static readonly FrozenSet<string>.AlternateLookup<ReadOnlySpan<char>> Functions = Create(
        "CURRENT_CATALOG",
        "CURRENT_DATE",
        "CURRENT_ROLE",
        "CURRENT_SCHEMA",
        "CURRENT_TIME",
        "CURRENT_TIMESTAMP",
        "CURRENT_USER",
        "LOCALTIME",
        "LOCALTIMESTAMP",
        "SESSION_USER",
        "SYSDATE",
        "SYSTEM_USER",
        "SYSTIMESTAMP",
        "UTC_DATE",
        "UTC_TIME",
        "UTC_TIMESTAMP");

    private static readonly FrozenSet<string>.AlternateLookup<ReadOnlySpan<char>> DataTypes = Create(
        "BIGINT",
        "BINARY",
        "BIT",
        "BLOB",
        "BOOL",
        "BOOLEAN",
        "BPCHAR",
        "BYTEA",
        "CHAR",
        "CHARACTER",
        "CLOB",
        "DATE",
        "DATETIME",
        "DATETIME2",
        "DATETIMEOFFSET",
        "DEC",
        "DECIMAL",
        "DOUBLE",
        "FLOAT",
        "FLOAT4",
        "FLOAT8",
        "GEOGRAPHY",
        "GEOMETRY",
        "HALFVEC",
        "HIERARCHYID",
        "IMAGE",
        "INT",
        "INT2",
        "INT4",
        "INT8",
        "INTEGER",
        "INTERVAL",
        "JSON",
        "JSONB",
        "MONEY",
        "NATIONAL",
        "NCHAR",
        "NTEXT",
        "NUMBER",
        "NUMERIC",
        "NVARCHAR",
        "NVARCHAR2",
        "RAW",
        "REAL",
        "ROWVERSION",
        "SIGNED",
        "SMALLDATETIME",
        "SMALLINT",
        "SMALLMONEY",
        "SPARSEVEC",
        "SQL_VARIANT",
        "SYSNAME",
        "TEXT",
        "TIME",
        "TIMESTAMP",
        "TIMESTAMPTZ",
        "TIMETZ",
        "TINYINT",
        "UNIQUEIDENTIFIER",
        "UNSIGNED",
        "UUID",
        "VARBINARY",
        "VARBIT",
        "VARCHAR",
        "VARCHAR2",
        "VECTOR",
        "XML",
        "YEAR");

    private static readonly FrozenSet<string>.AlternateLookup<ReadOnlySpan<char>> TypePhrases = Create(
        "BIT VARYING",
        "CHAR VARYING",
        "CHARACTER VARYING",
        "NCHAR VARYING",
        "NATIONAL CHAR",
        "NATIONAL CHARACTER",
        "DOUBLE PRECISION",
        "TIME WITH",
        "TIME WITHOUT",
        "TIME ZONE",
        "TIMESTAMP WITH",
        "TIMESTAMP WITHOUT",
        "WITH TIME",
        "WITH LOCAL",
        "WITHOUT TIME",
        "LOCAL TIME",
        "INTERVAL YEAR",
        "INTERVAL MONTH",
        "INTERVAL DAY",
        "INTERVAL HOUR",
        "INTERVAL MINUTE",
        "INTERVAL SECOND",
        "YEAR TO",
        "DAY TO",
        "HOUR TO",
        "MINUTE TO",
        "TO MONTH",
        "TO HOUR",
        "TO MINUTE",
        "TO SECOND");

    private static readonly FrozenSet<string>.AlternateLookup<ReadOnlySpan<char>> LiteralTypes = Create(
        "DATE",
        "INTERVAL",
        "TIME",
        "TIMESTAMP");

    private static readonly FrozenDictionary<string, WordGroup>.AlternateLookup<ReadOnlySpan<char>> Groups = new Dictionary<string, WordGroup>(StringComparer.OrdinalIgnoreCase)
    {
        ["CAST"] = WordGroup.Cast,
        ["CONVERT"] = WordGroup.Convert,
        ["PARSE"] = WordGroup.Cast,
        ["SAFE_CAST"] = WordGroup.Cast,
        ["TREAT"] = WordGroup.Cast,
        ["TRY_CAST"] = WordGroup.Cast,
        ["TRY_CONVERT"] = WordGroup.Convert,
        ["TRY_PARSE"] = WordGroup.Cast,
        ["XMLCAST"] = WordGroup.Cast,
        ["XMLNAMESPACES"] = WordGroup.Fixed,
        ["XMLSERIALIZE"] = WordGroup.Cast
    }.ToFrozenDictionary(StringComparer.OrdinalIgnoreCase).GetAlternateLookup<ReadOnlySpan<char>>();

    public static bool IsFunction(ReadOnlySpan<char> word) => Functions.Contains(word);

    public static bool IsDataType(ReadOnlySpan<char> word) => DataTypes.Contains(word);

    public static bool IsLiteralType(ReadOnlySpan<char> word) => LiteralTypes.Contains(word);

    public static bool IsInterval(ReadOnlySpan<char> word) => word.Equals("INTERVAL", StringComparison.OrdinalIgnoreCase);

    public static bool IsTypePhrase(ReadOnlySpan<char> word, ReadOnlySpan<char> next)
    {
        Span<char> phrase = stackalloc char[MaxPhraseLength];
        return phrase.TryWrite($"{word} {next}", out var length) && TypePhrases.Contains(phrase[..length]);
    }

    public static WordGroup GetGroup(ReadOnlySpan<char> word) => Groups.TryGetValue(word, out var group) ? group : WordGroup.None;

    private static FrozenSet<string>.AlternateLookup<ReadOnlySpan<char>> Create(params ReadOnlySpan<string> words) =>
        FrozenSet.Create(StringComparer.OrdinalIgnoreCase, words).GetAlternateLookup<ReadOnlySpan<char>>();
}
