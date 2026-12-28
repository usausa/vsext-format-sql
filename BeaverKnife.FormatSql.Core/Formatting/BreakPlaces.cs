namespace BeaverKnife.FormatSql.Core.Formatting;

[Flags]
internal enum BreakPlaces
{
    None = 0,
    List = 1,
    Condition = 2,
    When = 4,
    Join = 8,
    Parenthesis = 16,
    Subquery = 32,
    Case = 64,
    Line = 128,
    Statement = 256,
    Insert = 512,
    Values = 1024,
    Definition = 2048
}
