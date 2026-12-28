namespace BeaverKnife.FormatSql.Core.Formatting;

using BeaverKnife.FormatSql.Core.Options;
using BeaverKnife.FormatSql.Core.Syntax;

internal ref partial struct StatementLayout
{
    private void WriteList(int body, int end, int indent, bool isSplit, KeptBreaks keptBreaks, LinePlace listPlace)
    {
        var isFirst = true;
        var isItemStart = true;
        var isJoined = true;
        for (var index = body; index < end;)
        {
            var node = nodes.Read(index);
            index = node.End;
            if (IsOwnLine(node))
            {
                isItemStart |= IsDirective(node);
                var next = FindNextCode(index);
                WriteOwnLine(node, isItemStart || (next >= end) || rules.IsSeparator(next) ? indent : indent + indentWidth);
            }
            else if (rules.IsSeparator(node.Main))
            {
                index = WriteComma(node, end, indent, isSplit, isFirst, isFirst ? listPlace : listPlace with { Start = 0 });
                isFirst = false;
                isItemStart = true;
                isJoined = keptBreaks != KeptBreaks.All;
            }
            else
            {
                WriteItem(node, isItemStart ? indent : indent + indentWidth, isJoined, false, isFirst ? listPlace : default);
                isFirst = false;
                isItemStart &= tokens[node.Main].IsComment;
                isJoined = keptBreaks == KeptBreaks.None;
            }
        }
    }

    private readonly bool IsDirective(LayoutNode node) => tokens[node.Main].Directive != DirectiveKind.None;

    private int FindNextCode(int index)
    {
        nextCode = nextCode < index ? SqlTokens.FindCode(tokens, index) : nextCode;
        return nextCode;
    }

    private int WriteComma(LayoutNode comma, int end, int indent, bool isSplit, bool isLead, LinePlace candidate)
    {
        var isLeading = options.CommaPosition == TokenPosition.Leading;
        var next = comma.End < end ? placements[nodes.Read(comma.End).Main] : CommentPlacement.OwnLine;
        IsLineStart |= isSplit && !isLead && ((comma.Start < comma.Main) || (isLeading && (next == CommentPlacement.None)));
        var isFirst = IsLineStart || (isLead && isLeading);
        Write(comma, indent, candidate);
        if (next != CommentPlacement.LineEnd)
        {
            IsLineStart |= isSplit && !isFirst && (comma.End < end);
            return comma.End;
        }

        var comment = nodes.Read(comma.End);
        Write(comment, indent);
        IsLineStart |= isSplit && (comment.End < end);
        return comment.End;
    }

    private void WriteItem(LayoutNode node, int indent, bool isJoined, bool isCondition, LinePlace candidate)
    {
        if (IsLineStart || isJoined)
        {
            Write(node, indent, candidate);
            return;
        }

        var isBelow = groups[node.Main].HasFlag(GroupTraits.Below);
        IsLineStart = isBelow || (nodes.HasLineBreak(node) && !rules.IsJoined(previous, node.Main, isCondition));
        Write(node, isBelow ? groupIndent + indentWidth : indent, candidate);
    }

    private void WriteCondition(int body, int end, int indent, bool isSplit, bool isInside, LinePlace candidate, LinePlace conditionPlace)
    {
        var isLeading = options.LogicalOperatorPosition == TokenPosition.Leading;
        var operators = default(LogicalOperatorReader);
        var isItemStart = true;
        var isJoined = !isInside;
        for (var index = body; index < end;)
        {
            var node = nodes.Read(index);
            index = node.End;
            if (IsOwnLine(node))
            {
                isItemStart |= IsDirective(node);
                var next = FindNextCode(index);
                WriteOwnLine(node, isItemStart || (next >= end) || operators.IsOperator(tokens[next].Keyword) ? indent : indent + indentWidth);
                continue;
            }

            var keyword = tokens[node.Main].Keyword;
            var isOperator = operators.Read(keyword);
            IsLineStart |= isOperator && !isJoined && isSplit && isLeading && IsBeforeItem(index, end);
            var isFirst = IsLineStart || (isOperator && isJoined && isLeading);
            candidate = isOperator && !isJoined ? conditionPlace with { Start = 0 } : candidate;
            WriteItem(node, isItemStart || isOperator ? indent : indent + indentWidth, isJoined, true, candidate);
            candidate = default;
            if (tokens[node.Main].IsComment)
            {
                continue;
            }

            isItemStart = (isOperator || (isJoined && (keyword == SqlKeyword.On))) && !isFirst;
            isJoined = false;
            if (isOperator && !isFirst && isSplit)
            {
                index = WriteLead(index, end, indent);
                IsLineStart |= index < end;
            }
        }
    }

    private readonly bool IsBeforeItem(int start, int end)
    {
        var index = SqlTokens.SkipComments(tokens[..end], start);
        return (index < end) && (placements[index] != CommentPlacement.OwnLine);
    }
}
