namespace BeaverKnife.FormatSql.Core.Formatting;

using BeaverKnife.FormatSql.Core.Options;
using BeaverKnife.FormatSql.Core.Syntax;

internal ref partial struct StatementLayout
{
    private static BreakPlaces GetKeptPlaces(FormatterOptions options) =>
        BreakPlaces.Line |
        BreakPlaces.Definition |
        GetKeptPlace(options.BreakListItems, BreakPlaces.List) |
        GetKeptPlace(options.BreakConditions, BreakPlaces.Condition) |
        GetKeptPlace(options.BreakJoinConditions, BreakPlaces.Join) |
        GetKeptPlace(options.BreakParentheses, BreakPlaces.Parenthesis) |
        GetKeptPlace(options.BreakSubqueries, BreakPlaces.Subquery) |
        GetKeptPlace(options.BreakCaseExpressions, BreakPlaces.Case) |
        GetKeptPlace(options.BreakInsertLists, BreakPlaces.Insert) |
        GetKeptPlace(options.BreakInsertMultiRowColumns, BreakPlaces.Insert);

    private static BreakPlaces GetKeptPlace(BreakMode mode, BreakPlaces place) => mode == BreakMode.IfWritten ? place : BreakPlaces.None;

    private void WriteContents(int head)
    {
        do
        {
            contents.Clear();
            WriteGaps(head + 1);
            SplitColumns();
            WriteContent(new LayoutContent(null, head, queries.Statement.End, 0));
            var isLineStart = IsLineStart;
            var index = 0;
            while (index < contents.Count)
            {
                WriteContent(contents[index]);
                index++;
            }

            IsLineStart = isLineStart;
        }
        while (Restart());
    }

    private void WriteContent(LayoutContent content)
    {
        var count = contents.Count;
        do
        {
            contents.RemoveRange(count, contents.Count - count);
            isContentChanged = false;
            IsLineStart = true;
            nextCode = 0;
            WriteLines(content);
            EndLine(IsLineStart ? content.End : rules.SkipSemicolon(content.End));
        }
        while (isContentChanged);
    }

    private void WriteLines(LayoutContent content)
    {
        if (content.Open is not { } open)
        {
            WriteClauses(queries.GetClauses(queries.Statement), content.Start, content.End, content.Indent);
        }
        else if (groups[open].HasFlag(GroupTraits.Case))
        {
            WriteCase(content.Start, content.End, content.Indent);
        }
        else
        {
            WriteParenthesis(open, content.Start, content.End, content.Indent);
        }
    }

    private void EndLine(int end)
    {
        if (lineStart is { } start)
        {
            var limit = lineLength.GetLimit((options.MaxInsertLineLength is not null) && HasInsertList(start, end));
            if (lineLength.IsExceeded(start, end, lineIndent, limit))
            {
                SplitLine(start, end, limit);
            }
        }

        lineStart = null;
        place = default;
    }

    private readonly bool HasInsertList(int start, int end)
    {
        for (var i = start; i < end; i = nesting.GetNext(i))
        {
            if (groups[i].HasFlag(GroupTraits.InsertList) && (nesting.GetNext(i) <= end))
            {
                return true;
            }
        }

        return false;
    }

    private void SplitLine(int start, int end, int? limit)
    {
        if (place.Kind == BreakPlaces.None)
        {
            SplitGroups(start, end, limit);
        }
        else if ((place.Start <= start) || !lineLength.IsExceeded(start, place.FrontEnd, lineIndent, limit) || !SplitGroups(start, place.Start, limit))
        {
            Split(place.Kind, place.Index);
        }
    }

    private bool SplitGroups(int start, int end, int? limit)
    {
        var hasSplit = false;
        for (var i = start; i < end;)
        {
            if ((groups[i] & (GroupTraits.Container | GroupTraits.MultiLine)) == GroupTraits.Container)
            {
                groups[i] |= GroupTraits.MultiLine;
                i++;
                continue;
            }

            if ((groups[i] & (GroupTraits.Breakable | GroupTraits.MultiLine)) != GroupTraits.Breakable)
            {
                i = groups[i].HasFlag(GroupTraits.MultiLine) ? i + 1 : nesting.GetNext(i);
                continue;
            }

            if (IsBeforeCommonTable(i, start, end, limit))
            {
                i = nesting.GetNext(i);
                continue;
            }

            SplitGroup(i);
            hasSplit = true;
            var close = nesting.GetPartner(i)!.Value;
            if (!lineLength.IsExceeded(nodes.FindStart(close), end, lineIndent, limit))
            {
                break;
            }

            i = close;
        }

        return hasSplit;
    }

    private readonly bool IsBeforeCommonTable(int open, int start, int end, int? limit)
    {
        if (!roles[open].HasFlag(SqlTokenRoles.ColumnList))
        {
            return false;
        }

        for (var i = nesting.GetNext(open); i < end; i = nesting.GetNext(i))
        {
            if (tokens[i].Kind == SqlTokenKind.OpenParenthesis)
            {
                return ((groups[i] & (GroupTraits.CommonTable | GroupTraits.Breakable | GroupTraits.MultiLine)) == (GroupTraits.CommonTable | GroupTraits.Breakable)) &&
                    !lineLength.IsExceeded(start, i + 1, lineIndent, limit);
            }
        }

        return false;
    }

    private void SplitGroup(int open)
    {
        var traits = groups[open];
        groups[open] = traits | GroupTraits.MultiLine | (traits.HasFlag(GroupTraits.BelowWhenMultiLine) ? GroupTraits.Below : GroupTraits.None);
        if (traits.HasFlag(GroupTraits.Hanging) && !rules.IsContentBelow(open, rules.ReadContent(open)))
        {
            SplitHanging(open);
            return;
        }

        Split(GetPlaceKind(traits), open);
    }

    private void SplitHanging(int open)
    {
        places[open] |= BreakPlaces.Parenthesis;
        places[nodes.FindBody(open)] |= BreakPlaces.Condition;
        hasSplits = true;
        isContentChanged = true;
        isStatementChanged |= (options.BreakParentheses == BreakMode.IfWritten) && (options.BreakConditions != BreakMode.IfLong);
    }

    private static BreakPlaces GetPlaceKind(GroupTraits traits)
    {
        if (traits.HasFlag(GroupTraits.Case))
        {
            return BreakPlaces.Case;
        }

        if (traits.HasFlag(GroupTraits.Subquery))
        {
            return BreakPlaces.Subquery;
        }

        return traits.HasFlag(GroupTraits.InsertList) ? BreakPlaces.Insert : BreakPlaces.Parenthesis;
    }

    private void Split(BreakPlaces kind, int index)
    {
        places[index] |= kind;
        hasSplits = true;
        isContentChanged = true;
        isStatementChanged |= (kind & keptPlaces) != BreakPlaces.None;
    }

    private bool Restart()
    {
        if (hasSplits)
        {
            KeepLineEnds();
        }

        if (!isStatementChanged)
        {
            return false;
        }

        isStatementChanged = false;
        foreach (ref var tokenPlaces in places[queries.Statement.Start..queries.Statement.End])
        {
            tokenPlaces &= keptPlaces;
        }

        GroupReader.Read(nesting, queries, options, roles, placements, places, groups);
        return true;
    }

    private void KeepLineEnds()
    {
        var code = queries.Statement.Start;
        for (var i = code + 1; i < queries.Statement.End; i++)
        {
            var isLineStart = gaps[i].Kind == TokenGapKind.LineBreak;
            if (isLineStart && !places[i - 1].HasFlag(BreakPlaces.Line) && spacing.HasNumberSign(tokens[code]))
            {
                places[i - 1] |= BreakPlaces.Line;
                isStatementChanged = true;
            }

            code = isLineStart || (tokens[i].Kind != SqlTokenKind.BlockComment) ? i : code;
        }
    }
}
