namespace BeaverKnife.FormatSql.Core.Formatting;

public sealed class TextWidthTests
{
    [Theory]
    [InlineData(0x1100, 0x115F)]
    [InlineData(0x2E80, 0x303E)]
    [InlineData(0x3041, 0xA4CF)]
    [InlineData(0xAC00, 0xD7A3)]
    [InlineData(0xF900, 0xFAFF)]
    [InlineData(0xFE30, 0xFE6F)]
    [InlineData(0xFF01, 0xFF60)]
    [InlineData(0xFFE0, 0xFFE6)]
    [InlineData(0x1F300, 0x1FAFF)]
    [InlineData(0x20000, 0x3FFFD)]
    public void WideCharactersHaveTwoCells(int first, int last)
    {
        Assert.Equal([1, 2, 2, 1], ((int[])[first - 1, first, last, last + 1]).Select(static x => TextWidth.MeasureCells(0, Char.ConvertFromUtf32(x), 4)));
    }

    [Theory]
    [InlineData("", 1)]
    [InlineData("ab", 3)]
    [InlineData("\t", 4)]
    [InlineData("ab\tc", 5)]
    [InlineData("abc\t", 8)]
    [InlineData("\uFF76\uFF9E", 3)]
    public void CellsAreCountedFromColumn(string text, int expected)
    {
        Assert.Equal(expected, TextWidth.MeasureCells(1, text, 4));
    }
}
