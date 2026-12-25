namespace BeaverKnife.FormatSql.Core.Formatting;

internal readonly record struct TableCell(int Column, int Start, int? Width, int? SourceColumn);
