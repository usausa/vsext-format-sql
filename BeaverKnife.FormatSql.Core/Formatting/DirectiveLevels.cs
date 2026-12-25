namespace BeaverKnife.FormatSql.Core.Formatting;

using BeaverKnife.FormatSql.Core.Syntax;

internal static class DirectiveLevels
{
    public static void Write(ReadOnlySpan<SqlToken> tokens, ReadOnlySpan<CommentPlacement> placements, bool isIndented, Span<TokenGap> gaps)
    {
        var levels = new Stack<int>();
        var lineLevel = 0;
        for (var i = 0; i < tokens.Length; i++)
        {
            lineLevel = gaps[i].Kind == TokenGapKind.LineBreak ? gaps[i].Level : lineLevel;
            var level = Read(tokens[i].Directive, lineLevel, levels);
            if ((tokens[i].Directive != DirectiveKind.None) && (placements[i] == CommentPlacement.OwnLine))
            {
                gaps[i] = new TokenGap(TokenGapKind.LineBreak, isIndented ? level : 0);
            }
        }
    }

    private static int Read(DirectiveKind directive, int level, Stack<int> levels)
    {
        switch (directive)
        {
            case DirectiveKind.Open:
                levels.Push(level);
                return level;
            case DirectiveKind.Middle:
                return levels.TryPeek(out var open) ? open : level;
            case DirectiveKind.Close:
                return levels.TryPop(out var close) ? close : level;
            default:
                return level;
        }
    }
}
