namespace BeaverKnife.FormatSql.Core.Formatting;

[Flags]
internal enum GroupTraits
{
    None = 0,
    Parenthesis = 1,
    Case = 2,
    Subquery = 4,
    DerivedTable = 8,
    Condition = 16,
    MultiLine = 32,
    Below = 64,
    Breakable = 128,
    BelowWhenMultiLine = 256,
    CommonTable = 512,
    InsertList = 1024,
    InsertRow = 2048,
    TableColumns = 4096,
    Hanging = 8192,
    Container = 16384,
    MultiRowColumns = 32768,
    Function = 65536
}
