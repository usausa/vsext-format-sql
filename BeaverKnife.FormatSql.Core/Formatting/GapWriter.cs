namespace BeaverKnife.FormatSql.Core.Formatting;

using System.Runtime.InteropServices;
using System.Text;

using BeaverKnife.FormatSql.Core.Options;
using BeaverKnife.FormatSql.Core.Syntax;

internal sealed class GapWriter
{
    private const int CancellationInterval = 1024;

    private const string Space = " ";

    private readonly string source;

    private readonly FormatterOptions options;

    private readonly string lineBreak;

    private readonly int maxLineBreaks;

    private readonly Dictionary<int, string> indents = [];

    private readonly Dictionary<int, string> breaks = [];

    private readonly StringBuilder builder = new();

    private readonly List<(string Text, int Offset, int Length)> parts = [];

    private readonly List<TextEdit> edits = [];

    private GapWriter(string source, FormatterOptions options, string lineBreak)
    {
        this.source = source;
        this.options = options;
        this.lineBreak = lineBreak;
        maxLineBreaks = options.MaxBlankLines is { } maxBlankLines and < Int32.MaxValue ? maxBlankLines + 1 : Int32.MaxValue;
    }

    public static List<TextEdit> CreateEdits(string source, ReadOnlySpan<SqlToken> tokens, ScriptLayout layout, FormatterOptions options, string lineBreak, CancellationToken cancellationToken)
    {
        var writer = new GapWriter(source, options, lineBreak);
        var keptStatements = layout.KeptStatements;
        var kept = 0;
        var start = 0;
        for (var i = 0; i < tokens.Length; i++)
        {
            if ((i % CancellationInterval) == 0)
            {
                cancellationToken.ThrowIfCancellationRequested();
            }

            if ((kept < keptStatements.Count) && (i == keptStatements[kept].End))
            {
                kept++;
            }

            var token = tokens[i];
            writer.AddGapEdit(start, token.Range.Offset, layout.Gaps[i], layout.GetPadding(i));
            var letterCase = WordCase.Get(layout.Roles[i], options);
            if (letterCase != LetterCase.Preserve)
            {
                writer.AddCaseEdit(token, letterCase);
            }
            else if (options.IndentComments && (token.Kind == SqlTokenKind.BlockComment) && ((kept == keptStatements.Count) || (i < keptStatements[kept].BodyStart)))
            {
                writer.AddCommentEdits(token);
            }

            start = token.Range.End;
        }

        return writer.edits;
    }

    private void AddGapEdit(int start, int end, TokenGap gap, int padding)
    {
        var whitespace = source.AsSpan(start, end - start);
        switch (gap.Kind)
        {
            case TokenGapKind.None:
                AddEdit(start, whitespace, string.Empty);
                break;
            case TokenGapKind.Space:
                AddEdit(start, whitespace, padding == 0 ? Space : new string(' ', padding + 1));
                break;
            case TokenGapKind.LineBreak:
                AddEdit(start, whitespace, start == 0 ? GetIndent(gap.Indent) : CreateBreaks(whitespace, gap.Indent));
                break;
            case TokenGapKind.Limited when whitespace.ContainsAny('\r', '\n'):
                AddEdit(start, whitespace, LimitBreaks(whitespace, start == 0 ? 0 : maxLineBreaks));
                break;
        }
    }

    private void AddEdit(int start, ReadOnlySpan<char> text, string replacement)
    {
        if (!text.SequenceEqual(replacement))
        {
            edits.Add(new TextEdit(start, text.Length, replacement));
        }
    }

    private string GetIndent(int indent)
    {
        if (!indents.TryGetValue(indent, out var text))
        {
            text = options.IndentStyle == IndentStyle.Tab ? new string('\t', indent / options.TabWidth) + new string(' ', indent % options.TabWidth) : new string(' ', indent);
            indents.Add(indent, text);
        }

        return text;
    }

    private string CreateBreaks(ReadOnlySpan<char> whitespace, int indent)
    {
        if (!breaks.TryGetValue(indent, out var single))
        {
            single = lineBreak + GetIndent(indent);
            breaks.Add(indent, single);
        }

        if (whitespace.SequenceEqual(single) || !whitespace.ContainsAny('\r', '\n'))
        {
            return single;
        }

        AppendBreaks(whitespace, maxLineBreaks);
        builder.Append(GetIndent(indent));
        return builder.Equals(single.AsSpan()) ? single : builder.ToString();
    }

    private void AppendBreaks(ReadOnlySpan<char> whitespace, int limit)
    {
        builder.Clear();
        var count = 0;
        for (var i = 0; i < whitespace.Length; i++)
        {
            if (whitespace[i] is not ('\r' or '\n'))
            {
                continue;
            }

            var length = (whitespace[i] == '\r') && (i + 1 < whitespace.Length) && (whitespace[i + 1] == '\n') ? 2 : 1;
            if (count < limit)
            {
                builder.Append(options.EndOfLine is null ? whitespace.Slice(i, length) : lineBreak);
            }

            count++;
            i += length - 1;
        }
    }

    private string LimitBreaks(ReadOnlySpan<char> whitespace, int limit)
    {
        AppendBreaks(whitespace, limit);
        return builder.Append(whitespace[(whitespace.LastIndexOfAny('\r', '\n') + 1)..]).ToString();
    }

    private void AddCaseEdit(SqlToken token, LetterCase letterCase)
    {
        var offset = token.Range.Offset;
        if (WordCase.Convert(source.AsSpan(offset, token.Range.Length), token.Keyword, letterCase) is not { } text)
        {
            return;
        }

        if ((edits.Count > 0) && (edits[^1].Offset == offset))
        {
            edits[^1] = new TextEdit(offset, token.Range.Length, edits[^1].Replacement + text);
        }
        else
        {
            edits.Add(new TextEdit(offset, token.Range.Length, text));
        }
    }

    private void AddCommentEdits(SqlToken token)
    {
        if (source.AsSpan(token.Range.Offset, token.Range.Length).ContainsAny('\r', '\n') && !SqlTokens.HasMultilineText(source, token))
        {
            CommentLayout.AddIndentEdits(source, token, GetOutputLinePrefix(token.Range.Offset), options, edits);
        }
    }

    private string GetOutputLinePrefix(int offset)
    {
        parts.Clear();
        var position = offset;
        var added = CollectionsMarshal.AsSpan(edits);
        for (var i = added.Length - 1; ; i--)
        {
            var start = i >= 0 ? added[i].Offset + added[i].Length : 0;
            if (AddPart(source, start, position - start) || (i < 0) || AddPart(added[i].Replacement, 0, added[i].Replacement.Length))
            {
                break;
            }

            position = added[i].Offset;
        }

        builder.Clear();
        for (var i = parts.Count - 1; i >= 0; i--)
        {
            builder.Append(parts[i].Text, parts[i].Offset, parts[i].Length);
        }

        return builder.ToString();
    }

    private bool AddPart(string text, int offset, int length)
    {
        var lineStart = text.AsSpan(offset, length).LastIndexOfAny('\r', '\n') + 1;
        parts.Add((text, offset + lineStart, length - lineStart));
        return lineStart > 0;
    }
}
