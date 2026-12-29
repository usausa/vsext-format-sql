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

    private readonly int indentWidth;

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
        indentWidth = options.IndentStyle == IndentStyle.Tab ? options.TabWidth : options.IndentSize;
    }

    public bool IsMultiLine(SqlQuery statement, ReadOnlySpan<SqlClause> clauses)
    {
        var start = nodes.FindHead(statement.Start, statement.End);
        var end = nodes.FindTail(start, statement.End);
        if (IsStatementSplit(start, end, clauses[^1].Kind))
        {
            return true;
        }

        if (IsKeptInsert(clauses, SqlTokens.SkipComments(tokens, start), end, 0))
        {
            return false;
        }

        var lineLength = new LineLength(nesting.Source, options, tokens, spacing);
        return lineLength.IsExceeded(SqlTokens.SkipComments(tokens, start), spacing.EndsLine(end - 1) ? end : SkipSemicolon(end), 0, lineLength.GetLimit(IsInsertValues(clauses)));
    }

    public bool IsKeptInsert(ReadOnlySpan<SqlClause> clauses, int start, int end, int indent) =>
        (options.BreakStatements == BreakMode.IfWritten) &&
        (options.BreakInsertStatements != BreakMode.IfLong) &&
        IsInsertValues(clauses) &&
        ((options.BreakInsertStatements == BreakMode.IfWritten) || !HasVerticalList(clauses, start, end, indent));

    private bool HasVerticalList(ReadOnlySpan<SqlClause> clauses, int start, int end, int indent)
    {
        foreach (var clause in clauses)
        {
            if (clause.Kind is not (SqlClauseKind.Insert or SqlClauseKind.Values))
            {
                continue;
            }

            var head = Math.Max(nodes.FindStart(clause.Start), start);
            var tail = nodes.FindTail(head, Math.Min(nodes.FindStart(clause.End), end));
            var position = clause.Kind == SqlClauseKind.Insert ? options.InsertColumnsPosition : options.InsertValuesPosition;
            for (var i = head; i < tail; i = nesting.GetNext(i))
            {
                if (groups[i].HasFlag(GroupTraits.InsertList) && IsVertical(i, position == LinePosition.NextLine ? null : head, tail, indent))
                {
                    return true;
                }
            }
        }

        return false;
    }

    private bool IsVertical(int open, int? head, int tail, int indent)
    {
        if (groups[open].HasFlag(GroupTraits.MultiLine))
        {
            return true;
        }

        if (!groups[open].HasFlag(GroupTraits.Breakable))
        {
            return false;
        }

        var lineLength = new LineLength(nesting.Source, options, tokens, spacing);
        return lineLength.IsExceeded(head ?? nodes.FindStart(open), SkipSemicolon(tail), head is null ? indent + indentWidth : indent, lineLength.GetLimit(true));
    }

    private static bool IsInsertValues(ReadOnlySpan<SqlClause> clauses)
    {
        var index = clauses[0].Kind == SqlClauseKind.None ? 1 : 0;
        if ((index == clauses.Length) || (clauses[index].Kind != SqlClauseKind.Insert))
        {
            return false;
        }

        index++;
        while ((index < clauses.Length) && (clauses[index].Kind is SqlClauseKind.List or SqlClauseKind.Inline))
        {
            index++;
        }

        return (index < clauses.Length) && (clauses[index].Kind == SqlClauseKind.Values);
    }

    public bool IsStatementSplit(int start, int end, SqlClauseKind kind)
    {
        var mode = kind == SqlClauseKind.Definition ? BreakMode.IfWritten : options.BreakStatements;
        var first = nodes.Read(start).Main;
        var hasBreak = (mode == BreakMode.Always) || places[start].HasFlag(BreakPlaces.Statement);
        for (var i = start; i < end; i++)
        {
            if ((placements[i] == CommentPlacement.OwnLine) || ((i + 1 < end) && spacing.EndsLine(i)))
            {
                return true;
            }

            hasBreak |= ((mode == BreakMode.IfWritten) || (kind == SqlClauseKind.Table)) && (i > first) && (tokens[i].LineBreaks > 0);
        }

        return hasBreak || ((mode == BreakMode.IfLong) && HasMultiLineGroup(start, end));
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
        return ReadBody(start, nodes.FindTail(start, nodes.FindStart(nesting.GetPartner(open)!.Value)), true, options.BreakConditions, false, true);
    }

    public BodyBreaks ReadBody(int start, int end, bool isCondition) => ReadBody(start, end, isCondition, isCondition ? options.BreakConditions : options.BreakListItems, false, false);

    public BodyBreaks ReadInsertList(int start, int end) => ReadBody(start, end, false, BreakMode.Always, false, false);

    public BodyBreaks ReadMatch(int start, int end, bool hasThen) => ReadBody(start, end, true, options.BreakConditions == BreakMode.IfWritten ? BreakMode.IfWritten : BreakMode.IfLong, true, hasThen);

    private BodyBreaks ReadBody(int start, int end, bool isCondition, BreakMode mode, bool isInside, bool isFollowed)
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
            BreakMode.Always => true,
            BreakMode.IfWritten => hasSeparatorBreak || (isInside && hasMultiLineGroup),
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

        return options.ClauseBodyPosition switch
        {
            BodyPosition.NextLine => breaks.IsMultiLine || (kind != SqlClauseKind.From) || !first.HasFlag(GroupTraits.Parenthesis),
            BodyPosition.IfMultiline => breaks.IsMultiLine,
            _ => false
        };
    }

    public bool IsTableBelow(int start) => groups[SqlTokens.FindCode(tokens, start)].HasFlag(GroupTraits.Below);

    public bool IsJoinBroken(int on, int end, int first, BodyBreaks breaks)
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
            BreakMode.Always => true,
            BreakMode.IfWritten => nodes.HasLineBreak(on, last + 1),
            BreakMode.IfMultiline => breaks.IsMultiLine || HasMultiLineGroup(on, end),
            _ => false
        };
    }

    private static bool IsBeforeCondition(SqlKeyword keyword) => LogicalOperatorReader.IsLogical(keyword) || (keyword is SqlKeyword.Not or SqlKeyword.On);

    private bool IsJoinedGroup(int previous, int index) =>
        (groups[index] != GroupTraits.None) &&
        (groups[previous] == GroupTraits.None) &&
        (((groups[index] & (GroupTraits.Case | GroupTraits.Subquery)) != GroupTraits.None) || ((tokens[previous].Kind != SqlTokenKind.Operator) && (tokens[previous].Keyword != SqlKeyword.From)));
}
