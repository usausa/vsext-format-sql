namespace BeaverKnife.FormatSql.Core.Formatting;

using BeaverKnife.FormatSql.Core.Options;
using BeaverKnife.FormatSql.Core.Syntax;

internal readonly ref struct BreakRules
{
    private readonly SqlNesting nesting;

    private readonly FormatterOptions options;

    private readonly ReadOnlySpan<SqlToken> tokens;

    private readonly ReadOnlySpan<SqlTokenRoles> roles;

    private readonly ReadOnlySpan<CommentPlacement> placements;

    private readonly ReadOnlySpan<GroupTraits> groups;

    private readonly ReadOnlySpan<BreakPlaces> places;

    private readonly TokenSpacing spacing;

    private readonly LayoutNodeReader nodes;

    public BreakRules(SqlNesting nesting, FormatterOptions options, ReadOnlySpan<SqlTokenRoles> roles, ReadOnlySpan<CommentPlacement> placements, ReadOnlySpan<GroupTraits> groups, ReadOnlySpan<BreakPlaces> places)
    {
        this.nesting = nesting;
        this.options = options;
        tokens = nesting.Tokens.Span;
        this.roles = roles;
        this.placements = placements;
        this.groups = groups;
        this.places = places;
        spacing = new TokenSpacing(nesting.Source, tokens, roles);
        nodes = new LayoutNodeReader(nesting, placements, places, spacing);
    }

    public bool IsMultiLine(SqlQuery statement, ReadOnlySpan<SqlClause> clauses)
    {
        var start = nodes.FindHead(statement.Start, statement.End);
        var end = nodes.FindTail(start, statement.End);
        return IsStatementSplit(start, end, clauses[^1].Kind) ||
            (!IsRowInsert(clauses, start, end) && new LineLength(nesting.Source, options, tokens, spacing).IsExceeded(SqlTokens.SkipComments(tokens, start), spacing.EndsLine(end - 1) ? end : SkipSemicolon(end), 0));
    }

    public bool IsStatementSplit(int start, int end, SqlClauseKind kind)
    {
        var mode = kind == SqlClauseKind.Definition ? LayoutMode.Preserve : options.BreakStatements;
        var first = nodes.Read(start).Main;
        var hasBreak = (mode == LayoutMode.Always) || places[start].HasFlag(BreakPlaces.Statement);
        for (var i = start; i < end; i++)
        {
            if ((placements[i] == CommentPlacement.OwnLine) || ((i + 1 < end) && spacing.EndsLine(i)))
            {
                return true;
            }

            hasBreak |= ((mode == LayoutMode.Preserve) || (kind == SqlClauseKind.Table)) && (i > first) && (tokens[i].LineBreaks > 0);
        }

        return hasBreak || ((mode == LayoutMode.Never) && HasMultiLineGroup(start, end));
    }

    public bool IsRowInsert(ReadOnlySpan<SqlClause> clauses, int start, int end)
    {
        var first = nodes.Read(start).Main;
        if ((SqlTokens.GetKeyword(tokens, SqlTokens.FindCode(tokens, first)) != SqlKeyword.Insert) || SqlTokens.HasLineBreak(tokens[(first + 1)..end]))
        {
            return false;
        }

        foreach (var clause in clauses)
        {
            if (clause.Kind == SqlClauseKind.Values)
            {
                return true;
            }
        }

        return false;
    }

    public bool HasMultiLineGroup(int start, int end)
    {
        for (var i = start; i < end; i = nesting.GetNext(i))
        {
            if (groups[i].HasFlag(GroupTraits.MultiLine))
            {
                return true;
            }
        }

        return false;
    }

    public int SkipSemicolon(int index) => (index < tokens.Length) && (tokens[index].Kind == SqlTokenKind.Semicolon) ? index + 1 : index;

    public BodyBreaks ReadContent(int open)
    {
        var start = nodes.FindBody(open);
        return ReadBody(start, nodes.FindTail(start, nesting.GetPartner(open)!.Value), true);
    }

    public BodyBreaks ReadBody(int start, int end, bool isCondition) => ReadBody(start, end, isCondition, isCondition ? options.BreakConditions : options.BreakListItems, false, false);

    public BodyBreaks ReadInsertList(int start, int end) => ReadBody(start, end, false, options.BreakInsertLists == LayoutMode.Always ? LayoutMode.Always : options.BreakListItems, false, false);

    public BodyBreaks ReadMatch(int start, int end, bool hasThen) => ReadBody(start, end, true, options.BreakConditions == LayoutMode.Preserve ? LayoutMode.Preserve : LayoutMode.Never, true, hasThen);

    private BodyBreaks ReadBody(int start, int end, bool isCondition, LayoutMode mode, bool isInside, bool isFollowed)
    {
        var operators = default(LogicalOperatorReader);
        var mustBreak = false;
        var hasBreak = false;
        var hasMultiLineGroup = false;
        var hasSeparator = false;
        var hasSeparatorBreak = false;
        var isSeparated = false;
        var isSeparatorBreak = false;
        var hasItem = isInside;
        var isBehindSeparator = false;
        var previous = start;
        for (var index = start; index < end;)
        {
            var node = nodes.Read(index);
            index = node.End;
            mustBreak |= (placements[node.Main] == CommentPlacement.OwnLine) || ((isFollowed || (index < end)) && nodes.EndsLine(node));
            if (tokens[node.Main].IsComment)
            {
                continue;
            }

            var group = groups[node.Main];
            hasMultiLineGroup |= group.HasFlag(GroupTraits.MultiLine);
            hasBreak |= group.HasFlag(GroupTraits.Case | GroupTraits.MultiLine) || ((node.Start > start) && group.HasFlag(GroupTraits.Below));

            var keyword = tokens[node.Main].Keyword;
            var isSeparator = isCondition ? operators.Read(keyword) : IsSeparator(node.Main);
            if ((isInside || (node.Start > start)) && nodes.HasLineBreak(node))
            {
                isSeparatorBreak |= hasItem && (isSeparator || isBehindSeparator);
                hasBreak |= !IsJoined(previous, node.Main, isCondition) && (tokens[previous].Kind != SqlTokenKind.Comma);
            }

            isSeparated |= isSeparator && hasItem;
            isBehindSeparator = isSeparator;
            previous = node.Main;
            if (!isSeparator)
            {
                hasSeparator = isSeparated;
                hasSeparatorBreak = isSeparatorBreak;
                hasItem |= !isCondition || (keyword != SqlKeyword.On);
            }
        }

        var isSplit = hasSeparator && (places[start].HasFlag(isCondition ? BreakPlaces.Condition : BreakPlaces.List) || mode switch
        {
            LayoutMode.Always => true,
            LayoutMode.Preserve => hasSeparatorBreak || (isInside && hasMultiLineGroup),
            _ => hasMultiLineGroup
        });
        return new BodyBreaks(hasSeparator, isSplit, isSplit || mustBreak || hasBreak, mustBreak);
    }

    public bool IsSeparator(int index) => (tokens[index].Kind == SqlTokenKind.Comma) && (roles[index] == SqlTokenRoles.None);

    public bool IsJoined(int previous, int index, bool isCondition)
    {
        var token = tokens[index];
        if ((token.Kind == SqlTokenKind.Comma) || (isCondition && (LogicalOperatorReader.IsLogical(token.Keyword) || IsBeforeCondition(tokens[previous].Keyword))))
        {
            return true;
        }

        return (tokens[previous].Kind != SqlTokenKind.Comma) && ((token.Keyword == SqlKeyword.As) || IsJoinedGroup(previous, index));
    }

    public bool IsBodyBelow(SqlClauseKind kind, int start, BodyBreaks breaks)
    {
        var first = groups[SqlTokens.FindCode(tokens, start)];
        if ((kind == SqlClauseKind.From) && !breaks.IsMultiLine && first.HasFlag(GroupTraits.Subquery))
        {
            return first.HasFlag(GroupTraits.Below);
        }

        return options.BreakClauseBodies switch
        {
            LayoutMode.Always => breaks.IsMultiLine || (kind != SqlClauseKind.From) || !first.HasFlag(GroupTraits.Parenthesis),
            LayoutMode.Preserve => nodes.HasLineBreak(nodes.Read(start)),
            LayoutMode.Multiline => breaks.IsMultiLine,
            _ => false
        };
    }

    public bool IsLimitBroken(int index) => IsBelow(options.BreakLimits, index);

    public bool IsBelow(LayoutMode mode, int index) =>
        (mode == LayoutMode.Always) || ((mode == LayoutMode.Preserve) && nodes.HasLineBreak(nodes.Read(index)));

    public bool IsTableBelow(int start)
    {
        var table = groups[SqlTokens.FindCode(tokens, start)];
        if (table.HasFlag(GroupTraits.Subquery))
        {
            return table.HasFlag(GroupTraits.Below);
        }

        return options.BreakJoinTables switch
        {
            LayoutMode.Always => !table.HasFlag(GroupTraits.Parenthesis),
            LayoutMode.Preserve => nodes.HasLineBreak(nodes.Read(start)),
            _ => false
        };
    }

    public bool IsColumnListBelow(LayoutNode node, bool isBehindTable)
    {
        if (!roles[node.Main].HasFlag(SqlTokenRoles.ColumnList))
        {
            return false;
        }

        var isMultiLine = groups[node.Main].HasFlag(GroupTraits.MultiLine);
        return options.BreakInsertColumns switch
        {
            LayoutMode.Always => isBehindTable && (!isMultiLine || (node.Start < node.Main)),
            LayoutMode.Preserve => !isMultiLine && !places[node.Main].HasFlag(BreakPlaces.ColumnList) && nodes.HasLineBreak(node),
            _ => false
        };
    }

    public LayoutMode GetValuesMode()
    {
        if ((options.BreakInsertTables == LayoutMode.Always) || (options.BreakInsertColumns == LayoutMode.Always))
        {
            return LayoutMode.Always;
        }

        return (options.BreakInsertTables == LayoutMode.Preserve) || (options.BreakInsertColumns == LayoutMode.Preserve) ? LayoutMode.Preserve : LayoutMode.Never;
    }

    public bool IsJoinBroken(int on, int first, BodyBreaks breaks, BodyBreaks content)
    {
        if (places[on].HasFlag(BreakPlaces.Join))
        {
            return true;
        }

        var isTrailing = options.JoinOnPosition == TokenPosition.Trailing;
        var condition = nodes.Read(on).Main;
        var isUsing = tokens[condition].Keyword == SqlKeyword.Using;
        if (isTrailing && isUsing)
        {
            return false;
        }

        var last = isUsing || (!isTrailing && LogicalOperatorReader.IsLogical(tokens[first].Keyword)) ? condition : first;
        return options.BreakJoinConditions switch
        {
            LayoutMode.Always => true,
            LayoutMode.Preserve => nodes.HasLineBreak(on, last + 1) || (isTrailing && groups[first].HasFlag(GroupTraits.JoinCondition) && nodes.HasLineBreak(nodes.Read(nodes.FindContent(first)))),
            LayoutMode.Multiline => breaks.IsMultiLine || (groups[first].HasFlag(GroupTraits.MultiLine) && content.IsMultiLine),
            _ => false
        };
    }

    private static bool IsBeforeCondition(SqlKeyword keyword) => LogicalOperatorReader.IsLogical(keyword) || (keyword is SqlKeyword.Not or SqlKeyword.On);

    private bool IsJoinedGroup(int previous, int index) =>
        (groups[index] != GroupTraits.None) &&
        (groups[previous] == GroupTraits.None) &&
        (((groups[index] & (GroupTraits.Case | GroupTraits.Subquery)) != GroupTraits.None) || ((tokens[previous].Kind != SqlTokenKind.Operator) && (tokens[previous].Keyword != SqlKeyword.From)));
}
