namespace BeaverKnife.FormatSql.Core.Formatting;

using BeaverKnife.FormatSql.Core.Options;
using BeaverKnife.FormatSql.Core.Syntax;

internal ref partial struct StatementLayout
{
    private readonly SqlNesting nesting;

    private readonly SqlQueries queries;

    private readonly FormatterOptions options;

    private readonly ReadOnlySpan<SqlToken> tokens;

    private readonly ReadOnlySpan<SqlTokenRoles> roles;

    private readonly ReadOnlySpan<CommentPlacement> placements;

    private readonly Span<GroupTraits> groups;

    private readonly Span<BreakPlaces> places;

    private readonly Span<TokenGap> gaps;

    private readonly TokenSpacing spacing;

    private readonly LayoutNodeReader nodes;

    private readonly BreakRules rules;

    private readonly LineLength lineLength;

    private readonly BreakPlaces keptPlaces;

    private readonly int indentWidth;

    private readonly List<LayoutContent> contents = [];

    private int statementStart;

    private int? lineStart;

    private int lineIndent;

    private int groupIndent;

    private LinePlace place;

    private int previous;

    private int nextCode;

    private bool hasSplits;

    private bool isContentChanged;

    private bool isStatementChanged;

    public StatementLayout(SqlNesting nesting, SqlQueries queries, FormatterOptions options, ReadOnlySpan<SqlTokenRoles> roles, ReadOnlySpan<CommentPlacement> placements, Span<GroupTraits> groups, Span<BreakPlaces> places, Span<TokenGap> gaps)
    {
        this.nesting = nesting;
        this.queries = queries;
        this.options = options;
        tokens = nesting.Tokens.Span;
        this.roles = roles;
        this.placements = placements;
        this.groups = groups;
        this.places = places;
        this.gaps = gaps;
        spacing = new TokenSpacing(nesting.Source, tokens, roles);
        nodes = new LayoutNodeReader(nesting, placements, places, spacing);
        rules = new BreakRules(nesting, options, roles, placements, groups, places);
        lineLength = new LineLength(nesting.Source, options, tokens, spacing);
        keptPlaces = GetKeptPlaces(options);
        indentWidth = options.IndentStyle == IndentStyle.Tab ? options.TabWidth : options.IndentSize;
    }

    public bool IsLineStart { get; private set; }

    public void Write(bool isMultiLine)
    {
        var statement = queries.Statement;
        var head = nodes.FindHead(statement.Start, statement.End);
        statementStart = head;
        WriteGaps(statement.Start + 1);
        for (var index = statement.Start; index < head;)
        {
            index = WriteOwnLine(nodes.Read(index), 0);
        }

        if (isMultiLine)
        {
            WriteContents(head);
            return;
        }

        var tail = nodes.FindTail(head, statement.End);
        IsLineStart = true;
        WriteStart(head, 0);
        IsLineStart = spacing.EndsLine(tail - 1);
        WriteTail(tail, statement.End, SqlTokens.FindCode(tokens, head), null, indentWidth, 0);
    }

    private readonly void WriteGaps(int start)
    {
        for (var i = start; i < queries.Statement.End; i++)
        {
            gaps[i] = spacing.GetGap(i);
        }
    }

    private int WriteOwnLine(LayoutNode node, int indent)
    {
        IsLineStart = true;
        Write(node, indent);
        IsLineStart = true;
        return node.End;
    }

    private void Write(LayoutNode node, int indent, LinePlace candidate = default)
    {
        WriteStart(node.Start, indent);
        place = place.Kind == BreakPlaces.None ? candidate : place;
        if (groups[node.Main].HasFlag(GroupTraits.MultiLine))
        {
            WriteGroup(node.Main);
        }

        IsLineStart = nodes.EndsLine(node);
        previous = tokens[node.Main].IsComment ? previous : node.Main;
    }

    private void WriteStart(int index, int indent)
    {
        if (IsLineStart)
        {
            EndLine(index);
            lineStart = index == statementStart ? SqlTokens.SkipComments(tokens, index) : index;
            lineIndent = indent;
            groupIndent = indent;
            gaps[index] = new TokenGap(TokenGapKind.LineBreak, indent);
        }
        else if (gaps[index].Kind == TokenGapKind.LineBreak)
        {
            gaps[index] = spacing.GetGap(index);
        }

        IsLineStart = false;
    }

    private void WriteTail(int tail, int end, int keyword, int? action, int bodyIndent, int indent)
    {
        int? keywordColumn = null;
        int? actionColumn = null;
        for (var index = tail; index < end;)
        {
            var commentIndent = indent;
            if (tokens[index].Directive == DirectiveKind.None)
            {
                var column = GetLineColumn(index);
                if (column > (keywordColumn ??= GetLineColumn(keyword)))
                {
                    commentIndent = (action is { } first) && (column <= (actionColumn ??= GetLineColumn(first))) ? bodyIndent - indentWidth : bodyIndent;
                }
            }

            index = WriteOwnLine(nodes.Read(index), commentIndent);
        }
    }

    private readonly int GetLineColumn(int index)
    {
        var first = index;
        while ((first > 0) && (tokens[first].LineBreaks == 0))
        {
            first--;
        }

        var prefix = nesting.Source.AsSpan(0, tokens[first].Range.Offset);
        return TextWidth.Measure(0, prefix[(prefix.LastIndexOfAny('\r', '\n') + 1)..], options.TabWidth);
    }

    private void WriteClauses(ReadOnlySpan<SqlClause> clauses, int start, int end, int indent)
    {
        for (var i = 0; i < clauses.Length;)
        {
            var clause = clauses[i];
            var next = i + CountClauses(clauses[i..]);
            var head = Math.Max(nodes.FindStart(clause.Start), start);
            var clauseEnd = Math.Min(nodes.FindStart(clause.End), end);
            var tail = nodes.FindTail(head, clauseEnd);
            var clauseIndent = GetIndent(clause, indent);
            var bodyIndent = clauseIndent + indentWidth;
            int? action = null;
            if (clause.Kind == SqlClauseKind.Insert)
            {
                JoinLists(clauses[i..]);
            }

            if (clause.Kind == SqlClauseKind.Action)
            {
                var first = SqlTokens.FindCode(tokens, head);
                action = first < tail ? first : null;
                bodyIndent = first < tail ? bodyIndent : clauseIndent;
                WriteAction(clauses[(i + 1)..next], head, tail, clauseIndent);
            }
            else if (clause.Kind == SqlClauseKind.Values)
            {
                WriteValues(clauses, i, head, tail, clauseIndent);
            }
            else
            {
                WriteClause(clause, head, tail, clauseIndent);
            }

            if (next < clauses.Length)
            {
                WriteTail(tail, clauseEnd, clauses[next].Start, action, bodyIndent, GetIndent(clauses[next], indent));
            }
            else
            {
                WriteTail(tail, clauseEnd, SqlTokens.FindCode(tokens, start), action, bodyIndent, indent);
            }

            i = next;
        }
    }

    private static int CountClauses(ReadOnlySpan<SqlClause> clauses)
    {
        var count = 1;
        while ((clauses[0].Kind == SqlClauseKind.Action) && (count < clauses.Length) && (clauses[count].Start < clauses[0].End))
        {
            count++;
        }

        return count;
    }

    private readonly int GetIndent(SqlClause clause, int indent) => (options.IndentJoins && (clause.Kind == SqlClauseKind.Join)) || (clause.Kind == SqlClauseKind.Action) ? indent + indentWidth : indent;

    private void WriteAction(ReadOnlySpan<SqlClause> clauses, int head, int tail, int indent)
    {
        var start = nodes.FindHead(head, tail);
        for (var index = head; index < start;)
        {
            index = WriteOwnLine(nodes.Read(index), indent);
        }

        if (start == tail)
        {
            return;
        }

        if (rules.IsStatementSplit(start, tail, SqlClauseKind.Action))
        {
            WriteClauses(clauses, start, tail, indent);
            return;
        }

        IsLineStart = true;
        WriteStart(start, indent);
        IsLineStart = spacing.EndsLine(tail - 1);
        if (rules.IsKeptInsert(clauses, start, tail, indent))
        {
            lineStart = null;
            return;
        }

        place = new LinePlace(BreakPlaces.Statement, start, 0);
    }

    private void WriteClause(SqlClause clause, int head, int tail, int indent)
    {
        var body = Math.Clamp(nodes.FindStart(clause.BodyStart), head, tail);
        IsLineStart |= (clause.Kind != SqlClauseKind.Offset) || (options.LimitValuePosition == LinePosition.NextLine);
        WriteHead(head, body, indent);
        body = WriteLead(body, tail, indent + indentWidth);
        if (body < tail)
        {
            WriteBody(clause.Kind, body, tail, indent);
        }
    }

    private void WriteHead(int head, int body, int indent)
    {
        for (var index = head; index < body;)
        {
            var node = nodes.Read(index);
            index = node.End;
            if (IsOwnLine(node))
            {
                WriteOwnLine(node, indent + indentWidth);
            }
            else
            {
                Write(node, node.Start == head ? indent : indent + indentWidth);
            }
        }
    }

    private readonly bool IsOwnLine(LayoutNode node) => placements[node.Main] == CommentPlacement.OwnLine;

    private int WriteLead(int body, int end, int indent)
    {
        if ((body == end) || !IsLineEndComment(body))
        {
            return body;
        }

        var node = nodes.Read(body);
        Write(node, indent);
        return node.End;
    }

    private readonly bool IsLineEndComment(int index) => placements[nodes.Read(index).Main] == CommentPlacement.LineEnd;

    private void WriteBody(SqlClauseKind kind, int body, int tail, int indent)
    {
        switch (kind)
        {
            case SqlClauseKind.None:
                WriteList(body, tail, indent, false, KeptBreaks.All, default);
                break;
            case SqlClauseKind.SetOperator:
                IsLineStart |= groups[SqlTokens.FindCode(tokens, body)].HasFlag(GroupTraits.Subquery);
                WriteList(body, tail, indent, false, KeptBreaks.All, default);
                break;
            case SqlClauseKind.Inline:
                WriteList(body, tail, indent + indentWidth, false, KeptBreaks.All, default);
                break;
            case SqlClauseKind.Limit or SqlClauseKind.Offset:
                IsLineStart |= options.LimitValuePosition == LinePosition.NextLine;
                WriteList(body, tail, indent + indentWidth, false, KeptBreaks.All, default);
                break;
            case SqlClauseKind.Execute:
                IsLineStart |= nodes.HasLineBreak(nodes.Read(body));
                WriteList(body, tail, indent + indentWidth, false, KeptBreaks.All, default);
                break;
            case SqlClauseKind.Join or SqlClauseKind.Using:
                WriteJoin(body, tail, indent + indentWidth);
                break;
            case SqlClauseKind.With:
                WriteNames(body, tail, indent);
                break;
            case SqlClauseKind.Table:
                WriteTable(body, tail, indent);
                break;
            case SqlClauseKind.Definition:
                WriteDefinition(body, tail, indent + indentWidth);
                break;
            case SqlClauseKind.Insert or SqlClauseKind.Merge:
                WriteTarget(body, tail, indent + indentWidth);
                break;
            case SqlClauseKind.When:
                WriteMatch(body, tail, indent);
                break;
            default:
                var isCondition = kind == SqlClauseKind.Condition;
                var breaks = rules.ReadBody(body, tail, isCondition);
                IsLineStart |= rules.IsBodyBelow(kind, body, breaks);
                WriteItems(body, tail, indent + indentWidth, breaks, isCondition);
                break;
        }
    }

    private void WriteItems(int body, int end, int indent, BodyBreaks breaks, bool isCondition)
    {
        var bodyPlace = GetPlace(isCondition ? BreakPlaces.Condition : BreakPlaces.List, body, breaks);
        if (isCondition)
        {
            WriteCondition(body, end, indent, breaks.IsSplit, false, bodyPlace, bodyPlace);
        }
        else
        {
            WriteList(body, end, indent, breaks.IsSplit, KeptBreaks.InsideItems, bodyPlace);
        }
    }

    private readonly LinePlace GetPlace(BreakPlaces kind, int index, BodyBreaks breaks) => breaks is { HasSeparator: true, IsSplit: false } ? new LinePlace(kind, index, SqlTokens.FindCode(tokens, index)) : default;

    private void WriteJoin(int body, int tail, int indent)
    {
        var condition = SqlTokens.FindJoinCondition(nesting, tokens[..tail], body);
        var on = condition < tail ? nodes.FindStart(condition) : tail;
        IsLineStart |= rules.IsTableBelow(body);
        WriteList(body, on, indent, false, KeptBreaks.All, default);
        if (on < tail)
        {
            WriteJoinCondition(on, tail, indent);
        }
    }

    private void WriteJoinCondition(int on, int tail, int indent)
    {
        var node = nodes.Read(on);
        var next = SqlTokens.FindCode(tokens, node.End);
        var first = next < tail ? next : node.Main;
        var isTrailing = options.JoinOnPosition == TokenPosition.Trailing;
        var breaks = rules.ReadBody(on, tail, true);
        var isBroken = !IsLineStart && rules.IsJoinBroken(on, tail, first, breaks);
        var isMovable = !IsLineStart && !isBroken && (!isTrailing || (tokens[node.Main].Keyword != SqlKeyword.Using));
        var body = on;
        if (!isBroken || !isTrailing || (first == node.Main))
        {
            IsLineStart |= isBroken;
        }
        else
        {
            Write(node, indent);
            body = WriteLead(node.End, tail, indent);
            IsLineStart = true;
        }

        var condition = GetPlace(BreakPlaces.Condition, on, breaks);
        var candidate = condition;
        if (isMovable && ((candidate.Kind == BreakPlaces.None) || (options.BreakConditions == BreakMode.IfLong)))
        {
            candidate = new LinePlace(BreakPlaces.Join, on, node.Main);
        }

        if (isTrailing)
        {
            candidate = candidate with { FrontEnd = node.End };
        }

        WriteCondition(body, tail, indent, breaks.IsSplit, false, candidate, condition);
    }
}
