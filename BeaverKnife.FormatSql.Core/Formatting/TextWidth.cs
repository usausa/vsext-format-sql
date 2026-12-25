namespace BeaverKnife.FormatSql.Core.Formatting;

internal static class TextWidth
{
    public static int Measure(int column, ReadOnlySpan<char> text, int tabWidth)
    {
        foreach (var c in text)
        {
            if (c is '\r' or '\n')
            {
                column = 0;
            }
            else if (c == '\t')
            {
                column += tabWidth - (column % tabWidth);
            }
            else
            {
                column++;
            }
        }

        return column;
    }

    public static int MeasureCells(int column, ReadOnlySpan<char> text, int tabWidth)
    {
        foreach (var rune in text.EnumerateRunes())
        {
            if (rune.Value == '\t')
            {
                column += tabWidth - (column % tabWidth);
            }
            else
            {
                column += IsWide(rune.Value) ? 2 : 1;
            }
        }

        return column;
    }

    private static bool IsWide(int value) => value is
        (>= 0x1100 and <= 0x115F) or
        (>= 0x2E80 and <= 0x303E) or
        (>= 0x3041 and <= 0xA4CF) or
        (>= 0xAC00 and <= 0xD7A3) or
        (>= 0xF900 and <= 0xFAFF) or
        (>= 0xFE30 and <= 0xFE6F) or
        (>= 0xFF01 and <= 0xFF60) or
        (>= 0xFFE0 and <= 0xFFE6) or
        (>= 0x1F300 and <= 0x1FAFF) or
        (>= 0x20000 and <= 0x3FFFD);
}
