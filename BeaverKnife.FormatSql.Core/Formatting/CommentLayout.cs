namespace BeaverKnife.FormatSql.Core.Formatting;

using BeaverKnife.FormatSql.Core.Options;
using BeaverKnife.FormatSql.Core.Syntax;

internal static class CommentLayout
{
    public static void AddIndentEdits(string source, SqlToken token, ReadOnlySpan<char> outputPrefix, FormatterOptions options, List<TextEdit> edits)
    {
        var prefix = source.AsSpan(0, token.Range.Offset);
        prefix = prefix[(prefix.LastIndexOfAny('\r', '\n') + 1)..];
        if (prefix.SequenceEqual(outputPrefix))
        {
            return;
        }

        var tabWidth = options.TabWidth;
        var column = TextWidth.Measure(0, prefix, tabWidth);
        var delta = TextWidth.Measure(0, outputPrefix, tabWidth) - column;
        var shift = new Shift(column, delta, CreateAlignment(outputPrefix), tabWidth, (options.IndentStyle == IndentStyle.Tab) && ((delta % tabWidth) == 0));
        var count = edits.Count;
        var position = token.Range.Offset;
        while (true)
        {
            var lineBreak = source.AsSpan(position, token.Range.End - position).IndexOfAny('\r', '\n');
            if (lineBreak < 0)
            {
                return;
            }

            position += lineBreak + 1;
            var length = source.AsSpan(position, token.Range.End - position).IndexOfAnyExcept(' ', '\t');
            if ((source[position + length] is not ('\r' or '\n')) && !AddIndentEdit(source, position, length, in shift, edits))
            {
                edits.RemoveRange(count, edits.Count - count);
                return;
            }

            position += length;
        }
    }

    private static string CreateAlignment(ReadOnlySpan<char> prefix) =>
        String.Create(prefix.Length, prefix, static (span, state) =>
        {
            for (var i = 0; i < span.Length; i++)
            {
                span[i] = state[i] == '\t' ? '\t' : ' ';
            }
        });

    private static bool AddIndentEdit(string source, int start, int length, in Shift shift, List<TextEdit> edits)
    {
        var whitespace = source.AsSpan(start, length);
        var head = GetLength(whitespace, shift.Column, shift.TabWidth, out var column);
        var rest = whitespace[head..];
        if ((column == shift.Column) && (shift.KeepTabs || !rest.Contains('\t')))
        {
            AddEdit(source, start, start + head, shift.Alignment, edits);
            return true;
        }

        var target = TextWidth.Measure(column, rest, shift.TabWidth) + shift.Delta;
        if (target < 0)
        {
            return false;
        }

        var aligned = GetLength(shift.Alignment, target, shift.TabWidth, out column);
        AddEdit(source, start, start + length, String.Concat(shift.Alignment.AsSpan(0, aligned), new string(' ', target - column)), edits);
        return true;
    }

    private static int GetLength(ReadOnlySpan<char> text, int maxColumn, int tabWidth, out int column)
    {
        column = 0;
        for (var i = 0; i < text.Length; i++)
        {
            var next = TextWidth.Measure(column, text.Slice(i, 1), tabWidth);
            if (next > maxColumn)
            {
                return i;
            }

            column = next;
        }

        return text.Length;
    }

    private static void AddEdit(string source, int start, int end, string replacement, List<TextEdit> edits)
    {
        if (!source.AsSpan(start, end - start).SequenceEqual(replacement))
        {
            edits.Add(new TextEdit(start, end - start, replacement));
        }
    }

    private readonly record struct Shift(int Column, int Delta, string Alignment, int TabWidth, bool KeepTabs);
}
