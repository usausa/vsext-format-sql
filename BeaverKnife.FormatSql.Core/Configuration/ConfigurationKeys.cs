namespace BeaverKnife.FormatSql.Core.Configuration;

public static class ConfigurationKeys
{
    public const string FileName = ".format-sql.json";

    public const string Schema = "$schema";

    public const string IndentStyle = "indentStyle";

    public const string IndentSize = "indentSize";

    public const string TabWidth = "tabWidth";

    public const string EndOfLine = "endOfLine";

    public const string Encoding = "encoding";

    public const string InsertFinalNewline = "insertFinalNewline";

    public const string Exclude = "exclude";

    public static IReadOnlyList<string> All { get; } =
    [
        IndentStyle,
        IndentSize,
        TabWidth,
        EndOfLine,
        Encoding,
        InsertFinalNewline
    ];
}
