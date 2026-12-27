namespace BeaverKnife.FormatSql.Core.Formatting;

using BeaverKnife.FormatSql.Core.Options;
using BeaverKnife.FormatSql.Core.Syntax;

internal ref partial struct StatementLayout
{
    private void WriteNames(int body, int tail, int level)
    {
        var isBelow = rules.IsBelow(options.BreakWithNames, FindFirst(body).Start);
        IsLineStart |= isBelow;
        var breaks = rules.ReadBody(body, tail, false);
        WriteList(body, tail, isBelow && options.IndentWithNames ? level + 1 : level, breaks.IsSplit, KeptBreaks.None, GetPlace(BreakPlaces.List, body, breaks));
    }

    private readonly LayoutNode FindFirst(int start)
    {
        var node = nodes.Read(start);
        while (tokens[node.Main].IsComment)
        {
            node = nodes.Read(node.End);
        }

        return node;
    }

    private void WriteTarget(int body, int tail, int level)
    {
        var first = FindFirst(body);
        IsLineStart |= IsTable(first, tail) && rules.IsBelow(options.BreakInsertTables, body);
        for (var index = body; index < tail;)
        {
            var node = nodes.Read(index);
            index = node.End;
            if (IsOwnLine(node))
            {
                WriteOwnLine(node, level);
                continue;
            }

            var isBelow = rules.IsColumnListBelow(node, node.Main > first.Main);
            IsLineStart |= isBelow;
            Write(node, level, isBelow && (options.BreakInsertColumns == LayoutMode.Preserve) && groups[node.Main].HasFlag(GroupTraits.Breakable) ? new LinePlace(BreakPlaces.ColumnList, node.Main, 0) : default);
        }
    }

    private readonly bool IsTable(LayoutNode node, int end) =>
        (node.Main < end) && (tokens[node.Main].Kind != SqlTokenKind.OpenParenthesis) && (tokens[node.Main].Keyword != SqlKeyword.Default);

    private void WriteValues(ReadOnlySpan<SqlClause> clauses, int index, int head, int tail, int start, int end, int level)
    {
        var body = Math.Clamp(nodes.FindStart(clauses[index].BodyStart), head, tail);
        var insert = FindInsert(clauses[..index]);
        var isTableBelow = (insert is { } owner) && IsTableBelow(owner);
        var isSingle = !SqlTokens.HasManyItems(nesting, tokens[..tail], body);
        var mode = rules.GetValuesMode();
        var isBelow = !isSingle || ((mode == LayoutMode.Preserve) && (isTableBelow || ((body < tail) && nodes.HasLineBreak(nodes.Read(body)))));
        var isVertical = isSingle && rules.HasMultiLineGroup(body, tail);
        var isJoined = !IsLineStart &&
            !isTableBelow &&
            !places[head].HasFlag(BreakPlaces.Values) &&
            (index > 0) &&
            (clauses[index - 1].Kind == SqlClauseKind.Insert) &&
            IsJoined(clauses[index - 1], head, isVertical, isBelow || isVertical || (index + 1 < clauses.Length) || (SqlTokens.FindCode(tokens, start) < clauses[index - 1].Start), nodes.Read(start).Main + 1, end);
        IsLineStart = !isJoined;
        place = isJoined ? GetValuesPlace(head) : place;
        WriteHead(head, body, level);
        body = WriteLead(body, tail, level + 1);
        if (body < tail)
        {
            IsLineStart |= isBelow || (!isJoined && (mode == LayoutMode.Always));
            WriteItems(body, tail, level + 1, rules.ReadBody(body, tail, false), false);
        }
    }

    private static SqlClause? FindInsert(ReadOnlySpan<SqlClause> clauses)
    {
        var index = clauses.Length - 1;
        while ((index >= 0) && (clauses[index].Kind is SqlClauseKind.List or SqlClauseKind.Inline))
        {
            index--;
        }

        return (index >= 0) && (clauses[index].Kind == SqlClauseKind.Insert) ? clauses[index] : null;
    }

    private readonly bool IsTableBelow(SqlClause insert)
    {
        var first = FindFirst(nodes.FindStart(insert.BodyStart));
        return IsTable(first, insert.End) && (gaps[first.Start].Kind == TokenGapKind.LineBreak);
    }

    private readonly bool IsJoined(SqlClause insert, int values, bool isVertical, bool hasOtherBreak, int start, int end)
    {
        if (rules.GetValuesMode() == LayoutMode.Preserve)
        {
            return !nodes.HasLineBreak(nodes.Read(values)) && (hasOtherBreak || HasWrittenBreak(insert.Start + 1, values)) && nodes.HasLineBreak(start, end);
        }

        return isVertical && !tokens[values].IsComment && IsColumnListVertical(insert);
    }

    private readonly bool HasWrittenBreak(int start, int end)
    {
        for (var i = start; i < end; i++)
        {
            if (gaps[i].Kind == TokenGapKind.LineBreak)
            {
                return true;
            }
        }

        return false;
    }

    private readonly LinePlace GetValuesPlace(int head) =>
        (place.Kind == BreakPlaces.ColumnList) && (lineStart is { } start) && lineLength.IsExceeded(start, head, lineLevel) ? place : new LinePlace(BreakPlaces.Values, head, head);

    private readonly bool IsColumnListVertical(SqlClause insert)
    {
        for (var i = insert.BodyStart; i < insert.End; i = nesting.GetNext(i))
        {
            if (roles[i].HasFlag(SqlTokenRoles.ColumnList))
            {
                return groups[i].HasFlag(GroupTraits.MultiLine);
            }
        }

        return false;
    }

    private void WriteMatch(int body, int tail, int level)
    {
        var then = FindThen(body, tail);
        var candidate = default(LinePlace);
        if (body < then)
        {
            var breaks = rules.ReadMatch(body, then, then < tail);
            if (IsLineStart || breaks.IsSplit || breaks.MustBreak)
            {
                WriteCondition(body, then, level + 1, true, true, default, default);
                IsLineStart |= then < tail;
                body = then;
            }
            else if (breaks.HasSeparator)
            {
                candidate = new LinePlace(BreakPlaces.Condition, body, 0);
            }
        }

        for (var index = body; index < tail;)
        {
            var node = nodes.Read(index);
            index = node.End;
            Write(node, level, candidate);
        }
    }

    private readonly int FindThen(int start, int end)
    {
        var index = start;
        while (index < end)
        {
            var node = nodes.Read(index);
            if (tokens[node.Main].Keyword == SqlKeyword.Then)
            {
                return index;
            }

            index = node.End;
        }

        return end;
    }
}
