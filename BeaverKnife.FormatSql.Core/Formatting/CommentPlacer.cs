namespace BeaverKnife.FormatSql.Core.Formatting;

using BeaverKnife.FormatSql.Core.Syntax;

internal ref struct CommentPlacer
{
    private readonly ReadOnlySpan<SqlToken> tokens;

    private readonly TokenSpacing spacing;

    private readonly Span<CommentPlacement> placements;

    private SqlTokenKind? previous;

    private int? waiting;

    private CommentPlacer(ReadOnlySpan<SqlToken> tokens, TokenSpacing spacing, Span<CommentPlacement> placements)
    {
        this.tokens = tokens;
        this.spacing = spacing;
        this.placements = placements;
    }

    public static void Place(ReadOnlySpan<SqlToken> tokens, int start, TokenSpacing spacing, Span<CommentPlacement> placements) =>
        new CommentPlacer(tokens, spacing, placements).Place(start);

    private void Place(int start)
    {
        for (var index = start; index < tokens.Length;)
        {
            var token = tokens[index];
            index = token.IsComment && (token.Directive == DirectiveKind.None) ? PlaceComments(index) : PlaceToken(index, token);
        }

        SeparateWaiting(tokens.Length);
    }

    private int PlaceToken(int index, SqlToken token)
    {
        if (token.Directive != DirectiveKind.None)
        {
            PlaceDirective(index, token.Directive);
            return index + 1;
        }

        if (token.Kind == SqlTokenKind.CloseParenthesis)
        {
            SeparateWaiting(index);
        }

        waiting = null;
        previous = token.Kind;
        return index + 1;
    }

    private void PlaceDirective(int index, DirectiveKind directive)
    {
        if (placements[index] == CommentPlacement.OwnLine)
        {
            SeparateWaiting(index);
            previous = null;
        }
        else if ((directive == DirectiveKind.Close) && (tokens[index].LineBreaks == 0) && (waiting is null) && (previous is not null))
        {
            placements[index] = CommentPlacement.Previous;
        }
        else
        {
            Wait(index, index + 1);
            if (spacing.EndsLine(index))
            {
                SeparateWaiting(index + 1);
            }
        }
    }

    private int PlaceComments(int start)
    {
        var end = FindRunEnd(start);
        var isLineStart = tokens[start].LineBreaks > 0;
        var isLineEnd = IsLineEnd(end);
        var isLineComment = spacing.IsLineEndComment(end - 1);
        if (isLineStart && isLineEnd)
        {
            SeparateWaiting(start);
            Separate(start, end);
        }
        else if ((waiting is not null) ? !spacing.EndsLine(end - 1) : !isLineEnd && (isLineStart || (previous is null or SqlTokenKind.Comma or SqlTokenKind.OpenParenthesis)))
        {
            Wait(start, end);
        }
        else if ((waiting is not null) || (isLineEnd && ((previous == SqlTokenKind.Comma) || ((previous is not null) && isLineComment))))
        {
            Separate(waiting ?? start, end);
        }
        else
        {
            placements[start..end].Fill(CommentPlacement.Previous);
            PlaceAttached(start, end);
        }

        return end;
    }

    private readonly int FindRunEnd(int start)
    {
        var end = start + 1;
        while ((end < tokens.Length) && tokens[end].IsComment && (tokens[end].Directive == DirectiveKind.None) && (tokens[end].LineBreaks == 0))
        {
            end++;
        }

        return end;
    }

    private readonly bool IsLineEnd(int index) =>
        (index == tokens.Length) ||
        (tokens[index].LineBreaks > 0) ||
        (tokens[index].Kind == SqlTokenKind.CloseParenthesis) ||
        (placements[index] == CommentPlacement.OwnLine);

    private void Wait(int start, int end)
    {
        waiting ??= start;
        placements[start..end].Fill(CommentPlacement.Next);
    }

    private void SeparateWaiting(int end)
    {
        if (waiting is { } start)
        {
            Separate(start, end);
        }
    }

    private void Separate(int start, int end)
    {
        var isLineStart = (previous is null) || (tokens[start].LineBreaks > 0);
        placements[start] = isLineStart ? CommentPlacement.OwnLine : CommentPlacement.LineEnd;
        for (var i = start + 1; i < end; i++)
        {
            placements[i] = isLineStart && (tokens[i].Directive != DirectiveKind.None) ? CommentPlacement.OwnLine : CommentPlacement.Previous;
        }

        waiting = null;
        previous = null;
    }

    private readonly void PlaceAttached(int start, int end)
    {
        if ((end == tokens.Length) || tokens[end].IsComment || (tokens[end].Kind is SqlTokenKind.Comma or SqlTokenKind.CloseParenthesis) || (tokens[end].LineBreaks > 0))
        {
            return;
        }

        for (var i = end; (i > start) && spacing.IsAttached(i); i--)
        {
            placements[i - 1] = CommentPlacement.Next;
        }
    }
}
