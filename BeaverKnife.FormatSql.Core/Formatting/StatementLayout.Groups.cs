namespace BeaverKnife.FormatSql.Core.Formatting;

using BeaverKnife.FormatSql.Core.Options;
using BeaverKnife.FormatSql.Core.Syntax;

internal ref partial struct StatementLayout
{
    private void WriteGroup(int open)
    {
        if (groups[open].HasFlag(GroupTraits.Hanging))
        {
            WriteHanging(open);
            return;
        }

        var indent = groupIndent;
        var end = nodes.FindStart(nesting.GetPartner(open)!.Value);
        var body = WriteGroupHead(open, end, indent);
        if (groups[open].HasFlag(GroupTraits.Function) && !IsFunctionCloseBelow(end, nesting.GetPartner(open)!.Value))
        {
            IsLineStart = true;
            WriteParenthesis(open, body, end, indent + indentWidth);
            WriteStart(end, indent);
            groupIndent = indent;
            return;
        }

        EndLine(body);
        contents.Add(new LayoutContent(open, body, end, IsContentIndented(open) ? indent + indentWidth : indent));
        IsLineStart = true;
        WriteStart(end, IsCloseInside(open) ? indent + indentWidth : indent);
        groupIndent = indent;
    }

    private readonly bool IsFunctionCloseBelow(int end, int close) => options.FunctionArgumentsClosePosition switch
    {
        EndPosition.NextLine => true,
        EndPosition.IfWritten => nodes.HasLineBreak(end, close + 1),
        _ => false
    };

    private void WriteHanging(int open)
    {
        var indent = groupIndent;
        var end = nodes.FindStart(nesting.GetPartner(open)!.Value);
        var breaks = rules.ReadContent(open);
        var body = WriteLead(nodes.FindContent(open), end, indent);
        IsLineStart |= rules.IsContentBelow(open, breaks) || IsOwnLine(nodes.Read(body));
        var canKeepClose = IsLineStart || breaks.HasSeparator;
        var contentIndent = IsLineStart ? indent + indentWidth : GetHangingIndent(open, breaks.HasSeparator);
        groupIndent = contentIndent;
        var conditionPlace = GetPlace(BreakPlaces.Condition, body, breaks);
        WriteCondition(body, end, contentIndent, breaks.IsSplit, false, conditionPlace, conditionPlace);
        IsLineStart |= options.ConditionParenthesisClosePosition switch
        {
            EndPosition.NextLine => true,
            EndPosition.IfWritten => canKeepClose && nodes.HasLineBreak(end, nesting.GetPartner(open)!.Value + 1),
            _ => false
        };
        WriteStart(end, indent);
        groupIndent = indent;
    }

    private readonly int GetHangingIndent(int open, bool hasSeparator)
    {
        if (!hasSeparator)
        {
            return groupIndent;
        }

        return options.AlignConditionParenthesisContent && (lineStart is { } start) && (lineLength.FindColumn(start, open + 1, lineIndent) is { } column) ? column : groupIndent + indentWidth;
    }

    private readonly bool IsContentIndented(int open) => options.IndentCteQueries || !groups[open].HasFlag(GroupTraits.CommonTable);

    private int WriteGroupHead(int open, int end, int indent)
    {
        var body = nodes.FindContent(open);
        if (!groups[open].HasFlag(GroupTraits.Case))
        {
            return WriteLead(body, end, indent);
        }

        var branch = body;
        while ((branch < end) && !IsBranch(nodes.Read(branch).Main))
        {
            branch = nodes.Read(branch).End;
        }

        WriteCase(body, branch, indent + indentWidth);
        return branch;
    }

    private readonly bool IsBranch(int index) => tokens[index].Keyword is SqlKeyword.When or SqlKeyword.Else;

    private void WriteCase(int body, int end, int indent)
    {
        var isLeading = options.LogicalOperatorPosition == TokenPosition.Leading;
        var operators = default(LogicalOperatorReader);
        var conditionPlace = default(LinePlace);
        var isCondition = false;
        var isJoined = true;
        var isBehindOperator = false;
        for (var index = body; index < end;)
        {
            var node = nodes.Read(index);
            index = node.End;
            if (IsOwnLine(node))
            {
                var next = FindNextCode(index);
                WriteOwnLine(node, (next >= end) || IsBranch(next) ? indent : indent + indentWidth);
                continue;
            }

            var keyword = tokens[node.Main].Keyword;
            var isBranch = IsBranch(node.Main);
            if (isBranch || (keyword == SqlKeyword.Then))
            {
                isCondition = keyword == SqlKeyword.When;
                operators = default;
                conditionPlace = isCondition && !places[node.Main].HasFlag(BreakPlaces.When) ? new LinePlace(BreakPlaces.When, node.Main, 0) : default;
            }

            var isOperator = isCondition && operators.Read(keyword);
            var isSplit = isCondition && (conditionPlace.Kind == BreakPlaces.None);
            IsLineStart |= isBranch || (isSplit ? isOperator && isLeading && IsBeforeItem(index, end) : isBehindOperator && nodes.HasLineBreak(node));
            var isFirst = IsLineStart;
            WriteItem(node, isBranch ? indent : indent + indentWidth, isJoined || (isSplit && (isOperator || isBehindOperator)), false, isOperator || isBehindOperator ? conditionPlace : default);
            if (tokens[node.Main].IsComment)
            {
                continue;
            }

            isJoined = false;
            isBehindOperator = isOperator;
            if (isOperator && isSplit && !isFirst)
            {
                index = WriteLead(index, end, indent + indentWidth);
                IsLineStart = true;
            }
        }
    }

    private void WriteParenthesis(int open, int body, int end, int indent)
    {
        if (queries.Find(open) is { } query)
        {
            WriteClauses(queries.GetClauses(query), body, end, indent);
            return;
        }

        if (groups[open].HasFlag(GroupTraits.TableColumns))
        {
            WriteList(body, end, indent, true, KeptBreaks.InsideItems, default);
            return;
        }

        var hasComma = false;
        for (var i = body; i < end; i = nesting.GetNext(i))
        {
            if (IsWindowWord(i))
            {
                WriteWindow(body, end, indent);
                return;
            }

            hasComma |= tokens[i].Kind == SqlTokenKind.Comma;
        }

        var tail = nodes.FindTail(body, end);
        var isList = hasComma && groups[open].HasFlag(GroupTraits.InsertList);
        WriteItems(body, end, indent, isList ? rules.ReadInsertList(body, tail) : rules.ReadBody(body, tail, !hasComma), !hasComma);
    }

    private readonly bool IsWindowWord(int index) => roles[index].HasFlag(SqlTokenRoles.Keyword) && tokens[index].Keyword switch
    {
        SqlKeyword.Order or SqlKeyword.Partition => SqlTokens.GetKeyword(tokens, SqlTokens.FindCode(tokens, index + 1)) == SqlKeyword.By,
        SqlKeyword.Rows or SqlKeyword.Range or SqlKeyword.Groups => tokens[SqlTokens.FindCode(tokens, index + 1)].Kind != SqlTokenKind.CloseParenthesis,
        _ => false
    };

    private void WriteWindow(int body, int end, int indent)
    {
        var isItemStart = true;
        for (var index = body; index < end;)
        {
            var node = nodes.Read(index);
            index = node.End;
            if (IsOwnLine(node))
            {
                isItemStart |= IsDirective(node);
                var next = FindNextCode(index);
                WriteOwnLine(node, isItemStart || (next >= end) || IsWindowWord(next) ? indent : indent + indentWidth);
                continue;
            }

            var isWord = IsWindowWord(node.Main);
            var isBelow = !isWord && !IsLineStart && groups[node.Main].HasFlag(GroupTraits.Below);
            var itemIndent = isItemStart || isWord ? indent : indent + indentWidth;
            IsLineStart |= isWord || isBelow;
            Write(node, isBelow ? groupIndent + indentWidth : itemIndent);
            isItemStart &= tokens[node.Main].IsComment;
        }
    }

    private readonly bool IsCloseInside(int open) => groups[open].HasFlag(GroupTraits.DerivedTable) && (options.DerivedTableClosePosition == ClosePosition.Inner);
}
