namespace BeaverKnife.FormatSql.Core.Options;

public sealed record FormatterOptions
{
    public static FormatterOptions Default { get; } = new();

    public IndentStyle IndentStyle { get; init; } = IndentStyle.Space;

    public int IndentSize { get; init; } = 4;

    public int TabWidth { get; init; } = 4;

    public EndOfLine? EndOfLine { get; init; }

    public FileEncoding? Encoding { get; init; }

    public bool? InsertFinalNewline { get; init; }
}
