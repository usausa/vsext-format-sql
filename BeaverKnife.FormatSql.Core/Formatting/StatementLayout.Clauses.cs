namespace BeaverKnife.FormatSql.Core.Formatting;

using BeaverKnife.FormatSql.Core.Options;
using BeaverKnife.FormatSql.Core.Syntax;

internal ref partial struct StatementLayout
{
    private void WriteNames(int body, int tail, int indent)
    {
        var isBelow = options.WithNamePosition == LinePosition.NextLine;
        IsLineStart |= isBelow;
        var breaks = rules.ReadBody(body, tail, false);
        WriteList(body, tail, isBelow && options.IndentWithNames ? indent + indentWidth : indent, breaks.IsSplit, KeptBreaks.None, GetPlace(BreakPlaces.List, body, breaks));
    }

    private void WriteTarget(int body, int tail, int indent)
    {
        for (var index = body; index < tail;)
        {
            var node = nodes.Read(index);
            index = node.End;
            if (IsOwnLine(node))
            {
                WriteOwnLine(node, indent);
                continue;
            }

            IsLineStart |= roles[node.Main].HasFlag(SqlTokenRoles.ColumnList) && (GetColumnsPosition(groups[node.Main]) == LinePosition.NextLine);
            Write(node, indent);
        }
    }

    private readonly LinePosition GetColumnsPosition(GroupTraits traits) =>
        traits.HasFlag(GroupTraits.MultiRowColumns) ? options.InsertMultiRowColumnsPosition : options.InsertColumnsPosition;

    private readonly void JoinLists(ReadOnlySpan<SqlClause> clauses)
    {
        var count = 1;
        while ((count < clauses.Length) && (clauses[count].Kind is SqlClauseKind.List or SqlClauseKind.Inline or SqlClauseKind.Values))
        {
            count++;
        }

        var start = clauses[0].Start;
        var end = clauses[count - 1].End;
        var isMultiLine = false;
        for (var i = start; i < end; i = nesting.GetNext(i))
        {
            isMultiLine |= groups[i].HasFlag(GroupTraits.InsertList | GroupTraits.MultiLine);
        }

        for (var i = start; isMultiLine && (i < end); i = nesting.GetNext(i))
        {
            groups[i] |= groups[i].HasFlag(GroupTraits.InsertList) ? GroupTraits.MultiLine : GroupTraits.None;
        }
    }

    private void WriteValues(ReadOnlySpan<SqlClause> clauses, int index, int head, int tail, int indent)
    {
        var body = Math.Clamp(nodes.FindStart(clauses[index].BodyStart), head, tail);
        var isSingle = !SqlTokens.HasManyItems(nesting, tokens[..tail], body);
        var isJoined = isSingle && !IsLineStart && (index > 0) && IsJoined(clauses[index - 1], head, body, tail);
        IsLineStart = !isJoined;
        place = isJoined ? new LinePlace(BreakPlaces.Values, head, head) : place;
        WriteHead(head, body, indent);
        body = WriteLead(body, tail, indent + indentWidth);
        if (body < tail)
        {
            IsLineStart |= !isSingle || ((options.InsertValuesPosition == LinePosition.NextLine) && IsInsert(clauses[..index]));
            WriteItems(body, tail, indent + indentWidth, rules.ReadBody(body, tail, false), false);
        }
    }

    private static bool IsInsert(ReadOnlySpan<SqlClause> clauses)
    {
        var index = clauses.Length - 1;
        while ((index >= 0) && (clauses[index].Kind is SqlClauseKind.List or SqlClauseKind.Inline))
        {
            index--;
        }

        return (index >= 0) && (clauses[index].Kind == SqlClauseKind.Insert);
    }

    private readonly bool IsJoined(SqlClause insert, int values, int body, int tail) =>
        (insert.Kind == SqlClauseKind.Insert) &&
        (options.InsertColumnsPosition == LinePosition.SameLine) &&
        (options.InsertValuesPosition == LinePosition.SameLine) &&
        !tokens[values].IsComment &&
        !places[values].HasFlag(BreakPlaces.Values) &&
        rules.HasMultiLineGroup(body, tail) &&
        !tokens[values + 1].IsComment &&
        IsColumnListVertical(insert);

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

    private void WriteMatch(int body, int tail, int indent)
    {
        var then = FindThen(body, tail);
        var candidate = default(LinePlace);
        if (body < then)
        {
            var breaks = rules.ReadMatch(body, then, then < tail);
            if (IsLineStart || breaks.IsSplit || breaks.MustBreak)
            {
                WriteCondition(body, then, indent + indentWidth, true, true, default, default);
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
            Write(node, indent, candidate);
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
