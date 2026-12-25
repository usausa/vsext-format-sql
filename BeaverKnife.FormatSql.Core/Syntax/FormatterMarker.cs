namespace BeaverKnife.FormatSql.Core.Syntax;

internal static class FormatterMarker
{
    private const int DelimiterLength = 2;

    private const string Off = "@formatter:off";

    private const string On = "@formatter:on";

    private const string Spaces = " \t";

    private const string LineSpaces = " \t\r\n";

    public static bool IsOff(ReadOnlySpan<char> comment)
    {
        var text = comment[DelimiterLength..].TrimStart(LineSpaces);
        return text.StartsWith(Off, StringComparison.Ordinal) && IsEnd(text[Off.Length..]);
    }

    public static int FindEnd(string source, int start)
    {
        var index = start;
        while (true)
        {
            var offset = source.AsSpan(index).IndexOf(On, StringComparison.Ordinal);
            if (offset < 0)
            {
                return start + source.AsSpan(start).TrimEnd(LineSpaces).Length;
            }

            index += offset;
            var before = source.AsSpan(start, index - start);
            index += On.Length;
            if (IsEnd(source.AsSpan(index)) && (FindComment(before) is { } comment))
            {
                return start + before[..comment].TrimEnd(LineSpaces).Length;
            }
        }
    }

    private static bool IsEnd(ReadOnlySpan<char> text) => text.IsEmpty || !(Char.IsLetterOrDigit(text[0]) || (text[0] == '_'));

    private static int? FindComment(ReadOnlySpan<char> text)
    {
        var block = text.TrimEnd(LineSpaces);
        if (block.EndsWith("/*", StringComparison.Ordinal))
        {
            return block.Length - DelimiterLength;
        }

        var line = text.TrimEnd(Spaces);
        return line.EndsWith("--", StringComparison.Ordinal) && !line.EndsWith("---", StringComparison.Ordinal) ? line.Length - DelimiterLength : null;
    }
}
