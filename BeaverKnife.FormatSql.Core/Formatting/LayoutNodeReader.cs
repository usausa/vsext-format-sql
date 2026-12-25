namespace BeaverKnife.FormatSql.Core.Formatting;

using BeaverKnife.FormatSql.Core.Syntax;

internal readonly ref struct LayoutNodeReader
{
    private readonly SqlNesting nesting;

    private readonly ReadOnlySpan<CommentPlacement> placements;

    private readonly ReadOnlySpan<BreakPlaces> places;

    private readonly TokenSpacing spacing;

    public LayoutNodeReader(SqlNesting nesting, ReadOnlySpan<CommentPlacement> placements, ReadOnlySpan<BreakPlaces> places, TokenSpacing spacing)
    {
        this.nesting = nesting;
        this.placements = placements;
        this.places = places;
        this.spacing = spacing;
    }

    public LayoutNode Read(int start)
    {
        var main = start;
        while (placements[main] == CommentPlacement.Next)
        {
            main++;
        }

        return new LayoutNode(start, main, SkipPrevious(nesting.GetNext(main)));
    }

    public bool EndsLine(LayoutNode node) => spacing.EndsLine(node.End - 1) || places[node.End - 1].HasFlag(BreakPlaces.Line);

    public bool HasLineBreak(LayoutNode node) => HasLineBreak(node.Start, node.Main + 1);

    public bool HasLineBreak(int start, int end) =>
        SqlTokens.HasLineBreak(nesting.Tokens.Span[start..end]) || placements[start..end].Contains(CommentPlacement.OwnLine) || IsBehindOwnLine(start);

    private bool IsBehindOwnLine(int index)
    {
        var previous = index - 1;
        while ((previous >= 0) && (placements[previous] == CommentPlacement.Previous))
        {
            previous--;
        }

        return (previous >= 0) && (placements[previous] == CommentPlacement.OwnLine);
    }

    public int FindStart(int index)
    {
        var start = index;
        while ((start > 0) && (placements[start - 1] == CommentPlacement.Next))
        {
            start--;
        }

        return start < index ? start : SkipPrevious(index);
    }

    public int FindContent(int open) => SkipPrevious(open + 1);

    public int FindBody(int open)
    {
        var start = FindContent(open);
        var first = Read(start);
        return placements[first.Main] == CommentPlacement.LineEnd ? first.End : start;
    }

    public int FindHead(int start, int end)
    {
        var head = start;
        while ((head < end) && (placements[head] == CommentPlacement.OwnLine))
        {
            head = Read(head).End;
        }

        return head;
    }

    public int FindTail(int start, int end)
    {
        var tail = end;
        while (tail > start)
        {
            var index = tail - 1;
            while ((index > start) && (placements[index] == CommentPlacement.Previous))
            {
                index--;
            }

            if (placements[index] != CommentPlacement.OwnLine)
            {
                break;
            }

            tail = index;
        }

        return tail;
    }

    public int SkipPrevious(int index)
    {
        var next = index;
        while ((next < placements.Length) && (placements[next] == CommentPlacement.Previous))
        {
            next++;
        }

        return next;
    }
}
