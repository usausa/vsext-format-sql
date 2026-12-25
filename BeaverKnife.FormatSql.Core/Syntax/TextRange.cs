namespace BeaverKnife.FormatSql.Core.Syntax;

public readonly record struct TextRange(int Offset, int Length)
{
    public int End => Offset + Length;
}
