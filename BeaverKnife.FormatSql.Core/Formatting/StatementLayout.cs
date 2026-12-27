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

    private readonly List<LayoutContent> contents = [];

    private int statementStart;

    private int? lineStart;

    private int lineLevel;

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
        WriteTail(tail, statement.End, SqlTokens.FindCode(tokens, head), null, 1, 0);
    }

    private readonly void WriteGaps(int start)
    {
        for (var i = start; i < queries.Statement.End; i++)
        {
            gaps[i] = spacing.GetGap(i);
        }
    }

    private int WriteOwnLine(LayoutNode node, int level)
    {
        IsLineStart = true;
        Write(node, level);
        IsLineStart = true;
        return node.End;
    }

    private void Write(LayoutNode node, int level, LinePlace candidate = default)
    {
        WriteStart(node.Start, level);
        place = place.Kind == BreakPlaces.None ? candidate : place;
        if (groups[node.Main].HasFlag(GroupTraits.MultiLine))
        {
            WriteGroup(node.Main);
        }

        IsLineStart = nodes.EndsLine(node);
        previous = tokens[node.Main].IsComment ? previous : node.Main;
    }

    private void WriteStart(int index, int level)
    {
        if (IsLineStart)
        {
            EndLine(index);
            lineStart = index == statementStart ? SqlTokens.SkipComments(tokens, index) : index;
            lineLevel = level;
            gaps[index] = new TokenGap(TokenGapKind.LineBreak, level);
        }
        else if (gaps[index].Kind == TokenGapKind.LineBreak)
        {
            gaps[index] = spacing.GetGap(index);
        }

        IsLineStart = false;
    }

    private void WriteTail(int tail, int end, int keyword, int? action, int bodyLevel, int level)
    {
        int? keywordColumn = null;
        int? actionColumn = null;
        for (var index = tail; index < end;)
        {
            var commentLevel = level;
            if (tokens[index].Directive == DirectiveKind.None)
            {
                var column = GetLineColumn(index);
                if (column > (keywordColumn ??= GetLineColumn(keyword)))
                {
                    commentLevel = (action is { } first) && (column <= (actionColumn ??= GetLineColumn(first))) ? bodyLevel - 1 : bodyLevel;
                }
            }

            index = WriteOwnLine(nodes.Read(index), commentLevel);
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

    private void WriteClauses(ReadOnlySpan<SqlClause> clauses, int start, int end, int level)
    {
        for (var i = 0; i < clauses.Length;)
        {
            var clause = clauses[i];
            var next = i + CountClauses(clauses[i..]);
            var head = Math.Max(nodes.FindStart(clause.Start), start);
            var clauseEnd = Math.Min(nodes.FindStart(clause.End), end);
            var tail = nodes.FindTail(head, clauseEnd);
            var clauseLevel = GetLevel(clause, level);
            var bodyLevel = clauseLevel + 1;
            int? action = null;
            if (clause.Kind == SqlClauseKind.Action)
            {
                var first = SqlTokens.FindCode(tokens, head);
                action = first < tail ? first : null;
                bodyLevel = first < tail ? bodyLevel : clauseLevel;
                WriteAction(clauses[(i + 1)..next], head, tail, clauseLevel);
            }
            else if (clause.Kind == SqlClauseKind.Values)
            {
                WriteValues(clauses, i, head, tail, start, end, clauseLevel);
            }
            else
            {
                WriteClause(clause, head, tail, clauseLevel);
            }

            if (next < clauses.Length)
            {
                WriteTail(tail, clauseEnd, clauses[next].Start, action, bodyLevel, GetLevel(clauses[next], level));
            }
            else
            {
                WriteTail(tail, clauseEnd, SqlTokens.FindCode(tokens, start), action, bodyLevel, level);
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

    private readonly int GetLevel(SqlClause clause, int level) => (options.IndentJoins && (clause.Kind == SqlClauseKind.Join)) || (clause.Kind == SqlClauseKind.Action) ? level + 1 : level;

    private void WriteAction(ReadOnlySpan<SqlClause> clauses, int head, int tail, int level)
    {
        var start = nodes.FindHead(head, tail);
        for (var index = head; index < start;)
        {
            index = WriteOwnLine(nodes.Read(index), level);
        }

        if (start == tail)
        {
            return;
        }

        if (rules.IsStatementSplit(start, tail, SqlClauseKind.Action))
        {
            WriteClauses(clauses, start, tail, level);
            return;
        }

        IsLineStart = true;
        WriteStart(start, level);
        IsLineStart = spacing.EndsLine(tail - 1);
        if (rules.IsRowInsert(clauses, start, tail))
        {
            lineStart = null;
        }
        else
        {
            place = new LinePlace(BreakPlaces.Statement, start, 0);
        }
    }

    private void WriteClause(SqlClause clause, int head, int tail, int level)
    {
        var body = Math.Clamp(nodes.FindStart(clause.BodyStart), head, tail);
        IsLineStart |= (clause.Kind != SqlClauseKind.Offset) || rules.IsLimitBroken(head);
        WriteHead(head, body, level);
        body = WriteLead(body, tail, level + 1);
        if (body < tail)
        {
            WriteBody(clause.Kind, body, tail, level);
        }
    }

    private void WriteHead(int head, int body, int level)
    {
        for (var index = head; index < body;)
        {
            var node = nodes.Read(index);
            index = node.End;
            if (IsOwnLine(node))
            {
                WriteOwnLine(node, level + 1);
            }
            else
            {
                Write(node, node.Start == head ? level : level + 1);
            }
        }
    }

    private readonly bool IsOwnLine(LayoutNode node) => placements[node.Main] == CommentPlacement.OwnLine;

    private int WriteLead(int body, int end, int level)
    {
        if ((body == end) || !IsLineEndComment(body))
        {
            return body;
        }

        var node = nodes.Read(body);
        Write(node, level);
        return node.End;
    }

    private readonly bool IsLineEndComment(int index) => placements[nodes.Read(index).Main] == CommentPlacement.LineEnd;

    private void WriteBody(SqlClauseKind kind, int body, int tail, int level)
    {
        switch (kind)
        {
            case SqlClauseKind.None:
                WriteList(body, tail, level, false, KeptBreaks.All, default);
                break;
            case SqlClauseKind.SetOperator:
                IsLineStart |= groups[SqlTokens.FindCode(tokens, body)].HasFlag(GroupTraits.Subquery);
                WriteList(body, tail, level, false, KeptBreaks.All, default);
                break;
            case SqlClauseKind.Inline:
                WriteList(body, tail, level + 1, false, KeptBreaks.All, default);
                break;
            case SqlClauseKind.Limit or SqlClauseKind.Offset:
                IsLineStart |= rules.IsLimitBroken(body);
                WriteList(body, tail, level + 1, false, KeptBreaks.All, default);
                break;
            case SqlClauseKind.Execute:
                IsLineStart |= nodes.HasLineBreak(nodes.Read(body));
                WriteList(body, tail, level + 1, false, KeptBreaks.All, default);
                break;
            case SqlClauseKind.Join or SqlClauseKind.Using:
                WriteJoin(body, tail, level + 1);
                break;
            case SqlClauseKind.With:
                WriteNames(body, tail, level);
                break;
            case SqlClauseKind.Table:
                WriteTable(body, tail, level);
                break;
            case SqlClauseKind.Definition:
                WriteDefinition(body, tail, level + 1);
                break;
            case SqlClauseKind.Insert or SqlClauseKind.Merge:
                WriteTarget(body, tail, level + 1);
                break;
            case SqlClauseKind.When:
                WriteMatch(body, tail, level);
                break;
            default:
                var isCondition = kind == SqlClauseKind.Condition;
                var breaks = rules.ReadBody(body, tail, isCondition);
                IsLineStart |= rules.IsBodyBelow(kind, body, breaks);
                KeepBelow(kind, body);
                WriteItems(body, tail, level + 1, breaks, isCondition);
                break;
        }
    }

    private void KeepBelow(SqlClauseKind kind, int body)
    {
        var first = SqlTokens.FindCode(tokens, body);
        if (IsLineStart &&
            (kind == SqlClauseKind.From) &&
            (options.BreakBeforeSubqueries == LayoutMode.Preserve) &&
            places[body].HasFlag(BreakPlaces.List) &&
            ((groups[first] & (GroupTraits.Subquery | GroupTraits.Below)) == GroupTraits.Subquery))
        {
            places[first] |= BreakPlaces.Below;
            isStatementChanged = true;
        }
    }

    private void WriteItems(int body, int end, int level, BodyBreaks breaks, bool isCondition)
    {
        var bodyPlace = GetPlace(isCondition ? BreakPlaces.Condition : BreakPlaces.List, body, breaks);
        if (isCondition)
        {
            WriteCondition(body, end, level, breaks.IsSplit, false, bodyPlace, bodyPlace);
        }
        else
        {
            WriteList(body, end, level, breaks.IsSplit, KeptBreaks.InsideItems, bodyPlace);
        }
    }

    private readonly LinePlace GetPlace(BreakPlaces kind, int index, BodyBreaks breaks) => breaks is { HasSeparator: true, IsSplit: false } ? new LinePlace(kind, index, SqlTokens.FindCode(tokens, index)) : default;

    private void WriteJoin(int body, int tail, int level)
    {
        var condition = SqlTokens.FindJoinCondition(nesting, tokens[..tail], body);
        var on = condition < tail ? nodes.FindStart(condition) : tail;
        IsLineStart |= rules.IsTableBelow(body);
        WriteList(body, on, level, false, KeptBreaks.All, default);
        if (on < tail)
        {
            WriteJoinCondition(on, tail, level);
        }
    }

    private void WriteJoinCondition(int on, int tail, int level)
    {
        var node = nodes.Read(on);
        var next = SqlTokens.FindCode(tokens, node.End);
        var first = next < tail ? next : node.Main;
        var hasGroup = groups[first].HasFlag(GroupTraits.JoinCondition);
        var isTrailing = options.JoinOnPosition == TokenPosition.Trailing;
        var content = hasGroup ? rules.ReadContent(first) : default;
        groups[first] |= content.IsSplit ? GroupTraits.MultiLine : GroupTraits.None;
        var breaks = rules.ReadBody(on, tail, true);
        var isBroken = !IsLineStart && rules.IsJoinBroken(on, first, breaks, content);
        var isMovable = !IsLineStart && !isBroken && (!isTrailing || (tokens[node.Main].Keyword != SqlKeyword.Using));
        var isBeforeGroup = hasGroup && (nodes.Read(node.End).Main == first);
        var body = on;
        if (!isBroken || !isTrailing || (first == node.Main))
        {
            IsLineStart |= isBroken;
        }
        else if (isBeforeGroup)
        {
            groups[first] |= GroupTraits.MultiLine;
        }
        else
        {
            Write(node, level);
            body = WriteLead(node.End, tail, level);
            IsLineStart = true;
        }

        var condition = GetPlace(BreakPlaces.Condition, on, breaks);
        var candidate = condition;
        if (content.HasSeparator && (body == on) && !groups[first].HasFlag(GroupTraits.MultiLine))
        {
            candidate = new LinePlace(BreakPlaces.Condition, nodes.FindBody(first), node.Main);
        }

        if (isMovable && ((candidate.Kind == BreakPlaces.None) || (options.BreakConditions == LayoutMode.Never)))
        {
            candidate = new LinePlace(BreakPlaces.Join, on, node.Main);
        }

        if (isTrailing)
        {
            candidate = candidate with { FrontEnd = isBeforeGroup ? first + 1 : node.End };
        }

        WriteCondition(body, tail, level, breaks.IsSplit, false, candidate, condition);
    }
}
