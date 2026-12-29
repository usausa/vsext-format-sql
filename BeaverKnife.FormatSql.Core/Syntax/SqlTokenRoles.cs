namespace BeaverKnife.FormatSql.Core.Syntax;

[Flags]
public enum SqlTokenRoles
{
    None = 0,
    Keyword = 1,
    ColumnList = 2,
    ColumnSeparator = 4,
    Separate = 8,
    TypeSize = 16,
    ColumnName = 32,
    ColumnType = 64,
    ComputedColumn = 128,
    Nullability = 256,
    ColumnOptions = 512,
    ExtraKeyword = 1024,
    Function = 2048,
    DataType = 4096,
    Identifier = 8192,
    HintList = 16384,
    ArgumentList = 32768
}
