namespace BeaverKnife.FormatSql.Core.Formatting;

internal readonly record struct LinePlace(BreakPlaces Kind, int Index, int Start)
{
    public int FrontEnd { get; init; } = Start;
}
