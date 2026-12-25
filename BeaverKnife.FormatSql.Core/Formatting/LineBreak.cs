namespace BeaverKnife.FormatSql.Core.Formatting;

using BeaverKnife.FormatSql.Core.Options;
using BeaverKnife.FormatSql.Core.Syntax;

internal static class LineBreak
{
    public const string Lf = "\n";

    public const string CrLf = "\r\n";

    private const string Cr = "\r";

    private const int CancellationInterval = 1024;

    public static string? Get(EndOfLine? endOfLine) => endOfLine switch
    {
        EndOfLine.Lf => Lf,
        EndOfLine.CrLf => CrLf,
        _ => null
    };

    public static string Select(string source, EndOfLine? endOfLine, out bool mixed)
    {
        mixed = false;
        return Get(endOfLine) ?? Detect(source, out mixed);
    }

    public static string Detect(string source, out bool mixed)
    {
        var lf = new Counter(Lf);
        var crLf = new Counter(CrLf);
        var cr = new Counter(Cr);
        var span = source.AsSpan();
        var position = 0;
        while (true)
        {
            var found = span[position..].IndexOfAny('\r', '\n');
            if (found < 0)
            {
                break;
            }

            var index = position + found;
            if (span[index] == '\n')
            {
                lf.Add(index);
                position = index + 1;
            }
            else if ((index + 1 < span.Length) && (span[index + 1] == '\n'))
            {
                crLf.Add(index);
                position = index + 2;
            }
            else
            {
                cr.Add(index);
                position = index + 1;
            }
        }

        var selected = Select(Select(lf, crLf), cr);
        mixed = selected.Count != lf.Count + crLf.Count + cr.Count;
        return selected.Count == 0 ? Lf : selected.Value;
    }

    public static int IndexOfOther(ReadOnlySpan<char> text, string lineBreak, out int length)
    {
        var crLf = lineBreak.Length == CrLf.Length;
        var position = 0;
        while (true)
        {
            var found = crLf ? text[position..].IndexOfAny('\r', '\n') : text[position..].IndexOf('\r');
            if (found < 0)
            {
                length = 0;
                return -1;
            }

            var index = position + found;
            length = (text[index] == '\r') && (index + 1 < text.Length) && (text[index + 1] == '\n') ? 2 : 1;
            if (!crLf || (length == 1))
            {
                return index;
            }

            position = index + length;
        }
    }

    public static void AddFinalEdit(string source, ReadOnlySpan<SqlToken> tokens, bool insert, bool keepExisting, string lineBreak, List<TextEdit> edits)
    {
        if (tokens.IsEmpty || ToolLineReader.IsOpenData(source, tokens))
        {
            return;
        }

        var start = tokens[^1].Range.End;
        var trailing = source.AsSpan(start);
        var replacement = !insert ? string.Empty : (keepExisting ? GetFirst(trailing) : null) ?? lineBreak;
        if (!trailing.SequenceEqual(replacement))
        {
            edits.Add(new TextEdit(start, trailing.Length, replacement));
        }
    }

    public static List<TextEdit> Convert(string source, ReadOnlySpan<SqlToken> tokens, List<TextEdit> edits, string lineBreak, CancellationToken cancellationToken)
    {
        var result = new List<TextEdit>(edits.Count);
        var token = 0;
        var position = 0;
        for (var i = 0; ; i++)
        {
            if ((i % CancellationInterval) == 0)
            {
                cancellationToken.ThrowIfCancellationRequested();
            }

            var end = i < edits.Count ? edits[i].Offset : source.Length;
            while (true)
            {
                var index = IndexOfOther(source.AsSpan(position, end - position), lineBreak, out var length);
                if (index < 0)
                {
                    break;
                }

                position += index;
                while ((token < tokens.Length) && (tokens[token].Range.End <= position))
                {
                    token++;
                }

                if ((token < tokens.Length) && (tokens[token].Range.Offset <= position) && IsKept(source, tokens[token]))
                {
                    position = tokens[token].Range.End;
                    continue;
                }

                result.Add(new TextEdit(position, length, lineBreak));
                position += length;
            }

            if (i == edits.Count)
            {
                return result;
            }

            result.Add(edits[i]);
            position = edits[i].Offset + edits[i].Length;
        }
    }

    private static bool IsKept(string source, SqlToken token) =>
        (token.Kind is SqlTokenKind.StringLiteral or SqlTokenKind.Name or SqlTokenKind.ExcludedRange or SqlTokenKind.ToolLine) || SqlTokens.HasMultilineText(source, token);

    private static string? GetFirst(ReadOnlySpan<char> text)
    {
        var index = text.IndexOfAny('\r', '\n');
        if (index < 0)
        {
            return null;
        }

        if (text[index] == '\n')
        {
            return Lf;
        }

        return (index + 1 < text.Length) && (text[index + 1] == '\n') ? CrLf : Cr;
    }

    private static Counter Select(Counter current, Counter candidate) =>
        (candidate.Count > current.Count) || ((candidate.Count == current.Count) && (candidate.First < current.First)) ? candidate : current;

    private struct Counter
    {
        public Counter(string value)
        {
            Value = value;
        }

        public string Value { get; }

        public int Count { get; private set; }

        public int First { get; private set; } = Int32.MaxValue;

        public void Add(int offset)
        {
            if (Count == 0)
            {
                First = offset;
            }

            Count++;
        }
    }
}
