namespace BeaverKnife.FormatSql.Core.Formatting;

using BeaverKnife.FormatSql.Core.Syntax;

internal static class DirectiveIndents
{
    public static void Write(ReadOnlySpan<SqlToken> tokens, ReadOnlySpan<CommentPlacement> placements, bool isIndented, Span<TokenGap> gaps)
    {
        var indents = new Stack<int>();
        var lineIndent = 0;
        for (var i = 0; i < tokens.Length; i++)
        {
            lineIndent = gaps[i].Kind == TokenGapKind.LineBreak ? gaps[i].Indent : lineIndent;
            var indent = Read(tokens[i].Directive, lineIndent, indents);
            if ((tokens[i].Directive != DirectiveKind.None) && (placements[i] == CommentPlacement.OwnLine))
            {
                gaps[i] = new TokenGap(TokenGapKind.LineBreak, isIndented ? indent : 0);
            }
        }
    }

    private static int Read(DirectiveKind directive, int indent, Stack<int> indents)
    {
        switch (directive)
        {
            case DirectiveKind.Open:
                indents.Push(indent);
                return indent;
            case DirectiveKind.Middle:
                return indents.TryPeek(out var open) ? open : indent;
            case DirectiveKind.Close:
                return indents.TryPop(out var close) ? close : indent;
            default:
                return indent;
        }
    }
}
