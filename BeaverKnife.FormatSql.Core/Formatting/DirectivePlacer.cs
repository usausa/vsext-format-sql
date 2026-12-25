namespace BeaverKnife.FormatSql.Core.Formatting;

using BeaverKnife.FormatSql.Core.Options;
using BeaverKnife.FormatSql.Core.Syntax;

internal static class DirectivePlacer
{
    public static void PlaceSeparate(ReadOnlySpan<SqlToken> tokens, SqlStatement statement, Span<CommentPlacement> placements)
    {
        for (var index = statement.Start; index < statement.End;)
        {
            var code = FindLineCode(tokens, index);
            if ((code >= statement.End) || (tokens[code].LineBreaks > 0) || (tokens[code].Kind == SqlTokenKind.CloseParenthesis))
            {
                PlaceLine(tokens[..Math.Min(code, statement.End)], index, placements);
            }

            index = FindNextLine(tokens, Math.Max(code, index + 1));
        }
    }

    public static void PlaceAll(ReadOnlySpan<SqlToken> tokens, SqlStatement statement, FormatterOptions options, Span<CommentPlacement> placements)
    {
        var attached = new Stack<bool>();
        var isLineStart = true;
        for (var i = statement.BodyStart; i < statement.End; i++)
        {
            var token = tokens[i];
            if (token.Directive == DirectiveKind.None)
            {
                isLineStart = false;
                continue;
            }

            var isAttached = (options.DirectiveSyntax == DirectiveSyntax.S2Dao) && IsAttached(tokens, i, attached);
            isLineStart = (placements[i] == CommentPlacement.OwnLine) ||
                ((token.Directive == DirectiveKind.Close) && (isLineStart || (token.LineBreaks > 0))) ||
                ((options.BreakDirectives == LayoutMode.Always) && !isAttached);
            placements[i] = isLineStart ? CommentPlacement.OwnLine : CommentPlacement.None;
        }
    }

    private static int FindLineCode(ReadOnlySpan<SqlToken> tokens, int start)
    {
        var index = start;
        while ((index < tokens.Length) && tokens[index].IsComment && ((index == start) || (tokens[index].LineBreaks == 0)))
        {
            index++;
        }

        return index;
    }

    private static void PlaceLine(ReadOnlySpan<SqlToken> tokens, int start, Span<CommentPlacement> placements)
    {
        for (var i = start; i < tokens.Length; i++)
        {
            if (tokens[i].Directive != DirectiveKind.None)
            {
                placements[i] = CommentPlacement.OwnLine;
            }
        }
    }

    private static int FindNextLine(ReadOnlySpan<SqlToken> tokens, int start)
    {
        var index = start;
        while ((index < tokens.Length) && (tokens[index].LineBreaks == 0))
        {
            index++;
        }

        return index;
    }

    private static bool IsAttached(ReadOnlySpan<SqlToken> tokens, int index, Stack<bool> attached)
    {
        var next = index + 1;
        var isBeforeComma = (next < tokens.Length) && (tokens[next].Kind == SqlTokenKind.Comma) && !tokens[next].HasLeadingSpace;
        switch (tokens[index].Directive)
        {
            case DirectiveKind.Open:
                attached.Push(isBeforeComma);
                return isBeforeComma;
            case DirectiveKind.Middle:
                return isBeforeComma || (attached.TryPeek(out var isOpenAttached) && isOpenAttached);
            default:
                return attached.TryPop(out var isAttached) && isAttached;
        }
    }
}
