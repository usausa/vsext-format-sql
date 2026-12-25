namespace BeaverKnife.FormatSql.Core.Formatting;

using BeaverKnife.FormatSql.Core.Syntax;

internal ref partial struct StatementLayout
{
    private readonly void SplitColumns()
    {
        if ((queries.Definition?.List is { } list) && (nodes.FindContent(list) < nodes.FindStart(nesting.GetPartner(list)!.Value)))
        {
            groups[list] |= GroupTraits.MultiLine;
        }
    }

    private void WriteTable(int body, int tail, int level)
    {
        for (var index = body; index < tail;)
        {
            var node = nodes.Read(index);
            if (IsOwnLine(node))
            {
                WriteOwnLine(node, level);
            }
            else
            {
                WriteItem(node, level, index == body, false, default);
            }

            index = node.End;
        }
    }

    private void WriteDefinition(int body, int tail, int level)
    {
        var isSplit = places[body].HasFlag(BreakPlaces.Definition);
        for (var index = body; index < tail;)
        {
            var node = nodes.Read(index);
            index = node.End;
            if (IsOwnLine(node))
            {
                WriteOwnLine(node, level);
                continue;
            }

            var isPlace = IsDefinitionPlace(node.Main);
            IsLineStart |= isPlace && isSplit;
            WriteItem(node, level, false, false, isPlace && !isSplit && !nodes.HasLineBreak(node) ? new LinePlace(BreakPlaces.Definition, body, 0) : default);
        }
    }

    private readonly bool IsDefinitionPlace(int index) => roles[index].HasFlag(SqlTokenRoles.Keyword) && tokens[index].Keyword switch
    {
        SqlKeyword.On or SqlKeyword.Where => tokens[queries.Definition!.Value.Target].Keyword == SqlKeyword.Index,
        SqlKeyword.For => SqlTokens.GetKeyword(tokens, SqlTokens.FindCode(tokens, index + 1)) == SqlKeyword.Values,
        _ => false
    };
}
