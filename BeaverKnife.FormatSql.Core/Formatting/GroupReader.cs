namespace BeaverKnife.FormatSql.Core.Formatting;

using BeaverKnife.FormatSql.Core.Options;
using BeaverKnife.FormatSql.Core.Syntax;

internal readonly ref struct GroupReader
{
    private readonly SqlNesting nesting;

    private readonly SqlQueries queries;

    private readonly FormatterOptions options;

    private readonly ReadOnlySpan<SqlToken> tokens;

    private readonly ReadOnlySpan<SqlTokenRoles> roles;

    private readonly ReadOnlySpan<CommentPlacement> placements;

    private readonly ReadOnlySpan<BreakPlaces> places;

    private readonly LayoutNodeReader nodes;

    private readonly Span<GroupTraits> groups;

    private GroupReader(SqlNesting nesting, SqlQueries queries, FormatterOptions options, ReadOnlySpan<SqlTokenRoles> roles, ReadOnlySpan<CommentPlacement> placements, ReadOnlySpan<BreakPlaces> places, Span<GroupTraits> groups)
    {
        this.nesting = nesting;
        this.queries = queries;
        this.options = options;
        tokens = nesting.Tokens.Span;
        this.roles = roles;
        this.placements = placements;
        this.places = places;
        nodes = new LayoutNodeReader(nesting, placements, places, new TokenSpacing(nesting.Source, tokens, roles));
        this.groups = groups;
    }

    public static void Read(SqlNesting nesting, SqlQueries queries, FormatterOptions options, ReadOnlySpan<SqlTokenRoles> roles, ReadOnlySpan<CommentPlacement> placements, ReadOnlySpan<BreakPlaces> places, Span<GroupTraits> groups)
    {
        var statement = queries.Statement;
        new GroupReader(nesting, queries, options, roles, placements, places, groups).ReadNodes(statement.Start - 1, statement.Start, statement.End, queries.GetClauses(statement));
    }

    private GroupContent ReadNodes(int previous, int start, int end, ReadOnlySpan<SqlClause> clauses)
    {
        var hasBreak = false;
        var isMultiLine = false;
        var isBreakable = false;
        var isInsert = false;
        var operators = default(LogicalOperatorReader);
        var position = new GroupPosition(default, GroupTraits.None, previous, false);
        for (var index = start; index < end;)
        {
            var node = nodes.Read(index);
            index = node.End;
            var isLineEnd = (placements[node.Main] == CommentPlacement.OwnLine) || nodes.EndsLine(node);
            hasBreak |= isLineEnd || nodes.HasLineBreak(node);
            isMultiLine |= isLineEnd;
            if (tokens[node.Main].IsComment)
            {
                continue;
            }

            while (!clauses.IsEmpty && (clauses[0].Start <= node.Main))
            {
                isInsert = (clauses[0].Kind == SqlClauseKind.Insert) || (isInsert && (clauses[0].Kind is SqlClauseKind.List or SqlClauseKind.Inline or SqlClauseKind.Values));
                position = position with { Clause = clauses[0], RowTraits = isInsert ? GetRowTraits(clauses[0]) : GroupTraits.None };
                clauses = clauses[1..];
                operators = default;
            }

            if (nesting.GetPartner(node.Main) is { } close)
            {
                var content = ReadGroup(node, close, position);
                hasBreak |= content.HasBreak;
                isMultiLine |= content.IsMultiLine;
                isBreakable |= content.IsBreakable;
            }

            var keyword = tokens[node.Main].Keyword;
            var isOperator = operators.Read(keyword);
            isBreakable |= isOperator || (tokens[node.Main].Kind == SqlTokenKind.Comma) || (keyword is SqlKeyword.Select or SqlKeyword.Partition or SqlKeyword.Order);
            position = position with { Previous = node.Main, IsBehindRange = !isOperator && (keyword == SqlKeyword.And) };
        }

        return new GroupContent(hasBreak, isMultiLine, isBreakable);
    }

    private GroupTraits GetRowTraits(SqlClause clause)
    {
        if (clause.Kind != SqlClauseKind.Values)
        {
            return GroupTraits.None;
        }

        return SqlTokens.HasManyItems(nesting, tokens[..clause.End], clause.BodyStart) ? GroupTraits.InsertRow : GroupTraits.InsertList;
    }

    private GroupContent ReadGroup(LayoutNode node, int close, GroupPosition position)
    {
        var open = node.Main;
        var end = nodes.FindStart(close);
        var query = queries.Find(open);
        var content = ReadNodes(open, nodes.FindContent(open), end, query is { } nested ? queries.GetClauses(nested) : []);
        var hasBreak = content.HasBreak || nodes.HasLineBreak(end, close + 1);
        var traits = ReadTraits(open, close, query, position);
        var isMultiLine = ((places[open] & (BreakPlaces.Parenthesis | BreakPlaces.Subquery | BreakPlaces.Case)) != BreakPlaces.None) || GetMode(traits) switch
        {
            LayoutMode.Always => true,
            LayoutMode.Preserve => hasBreak,
            LayoutMode.Multiline => content.IsMultiLine || IsLarge(open, close, traits, query, position),
            _ => content.IsMultiLine
        };
        var isBreakable = ((traits & (GroupTraits.Case | GroupTraits.Subquery)) != GroupTraits.None) || (content.IsBreakable && !roles[open].HasFlag(SqlTokenRoles.TypeSize) && (hasBreak || !IsRowOrColumns(open, position)));
        traits |= isMultiLine ? GroupTraits.MultiLine : GroupTraits.None;
        traits |= isBreakable ? GroupTraits.Breakable : GroupTraits.None;
        groups[open] = traits | GetBelow(node, traits, position);
        return new GroupContent(hasBreak, isMultiLine, isBreakable);
    }

    private GroupTraits ReadTraits(int open, int close, SqlQuery? query, GroupPosition position)
    {
        if (tokens[open].Kind != SqlTokenKind.OpenParenthesis)
        {
            return GroupTraits.Case;
        }

        if (open == queries.Definition?.List)
        {
            return GroupTraits.Parenthesis | GroupTraits.TableColumns;
        }

        if (query is { IsSubquery: true })
        {
            return GroupTraits.Parenthesis | GroupTraits.Subquery | GetTableTraits(position);
        }

        return GroupTraits.Parenthesis | (IsJoinCondition(open, close, position) ? GroupTraits.JoinCondition : GetListTraits(open, close, position));
    }

    private GroupTraits GetTableTraits(GroupPosition position)
    {
        if ((position.Clause.Kind == SqlClauseKind.With) && (tokens[position.Previous].Keyword is SqlKeyword.As or SqlKeyword.Materialized))
        {
            return GroupTraits.CommonTable;
        }

        return IsTable(position) ? GroupTraits.DerivedTable : GroupTraits.None;
    }

    private bool IsTable(GroupPosition position) =>
        position.IsTableClause &&
        (position.IsFirst || (tokens[position.Previous].Kind == SqlTokenKind.Comma) || (tokens[position.Previous].Keyword == SqlKeyword.Lateral));

    private bool IsJoinCondition(int open, int close, GroupPosition position) =>
        (position.Clause.Kind is SqlClauseKind.Join or SqlClauseKind.Using) &&
        (tokens[position.Previous].Keyword == SqlKeyword.On) &&
        (nodes.FindContent(open) < close) &&
        (SqlTokens.FindComma(nesting, tokens[..close], open + 1) == close) &&
        (SqlTokens.FindCode(tokens, close + 1) >= position.Clause.End) &&
        (SqlTokens.FindJoinCondition(nesting, tokens, position.Clause.BodyStart) == position.Previous);

    private GroupTraits GetListTraits(int open, int close, GroupPosition position)
    {
        if (!IsRowOrColumns(open, position) || (SqlTokens.FindCode(tokens, open + 1) == close))
        {
            return GroupTraits.None;
        }

        return position.Clause.Kind == SqlClauseKind.Insert ? GroupTraits.InsertList : position.RowTraits;
    }

    private bool IsRowOrColumns(int open, GroupPosition position) => position.Clause.Kind switch
    {
        SqlClauseKind.Insert => roles[open].HasFlag(SqlTokenRoles.ColumnList),
        SqlClauseKind.Values => position.IsFirst || (tokens[position.Previous].Kind == SqlTokenKind.Comma) || (tokens[position.Previous].Keyword == SqlKeyword.Row),
        _ => false
    };

    private LayoutMode GetMode(GroupTraits traits)
    {
        if (traits.HasFlag(GroupTraits.Case))
        {
            return options.BreakCase;
        }

        if (traits.HasFlag(GroupTraits.Subquery))
        {
            return options.BreakSubqueries;
        }

        if (((traits & (GroupTraits.JoinCondition | GroupTraits.TableColumns)) != GroupTraits.None) || (traits.HasFlag(GroupTraits.InsertRow) && (options.BreakInsertLists == LayoutMode.Always)))
        {
            return LayoutMode.Never;
        }

        return (traits & (GroupTraits.InsertList | GroupTraits.InsertRow)) == GroupTraits.None ? options.BreakParentheses : options.BreakInsertLists;
    }

    private bool IsLarge(int open, int close, GroupTraits traits, SqlQuery? query, GroupPosition position)
    {
        if (traits.HasFlag(GroupTraits.Case))
        {
            return HasManyBranches(open + 1, close);
        }

        return traits.HasFlag(GroupTraits.CommonTable) ||
            (traits.HasFlag(GroupTraits.DerivedTable) && (position.Clause.Kind != SqlClauseKind.Join)) ||
            (position.IsFirst && (position.Clause.Kind is SqlClauseKind.None or SqlClauseKind.SetOperator)) ||
            ((query is { } value) && HasOtherClause(value));
    }

    private bool HasManyBranches(int start, int end)
    {
        var count = 0;
        for (var i = start; i < end; i = nesting.GetNext(i))
        {
            count += tokens[i].Keyword == SqlKeyword.When ? 1 : 0;
        }

        return count > 1;
    }

    private bool HasOtherClause(SqlQuery query)
    {
        foreach (var clause in queries.GetClauses(query))
        {
            var start = SqlTokens.FindCode(tokens, clause.Start);
            if ((start < clause.End) && (tokens[start].Keyword is not (SqlKeyword.Select or SqlKeyword.From or SqlKeyword.Where)))
            {
                return true;
            }
        }

        return false;
    }

    private GroupTraits GetBelow(LayoutNode node, GroupTraits traits, GroupPosition position)
    {
        if ((traits & (GroupTraits.Case | GroupTraits.Subquery)) == GroupTraits.None)
        {
            return GroupTraits.None;
        }

        var below = (traits.HasFlag(GroupTraits.Case) ? options.BreakBeforeCase : options.BreakBeforeSubqueries) switch
        {
            LayoutMode.Always => traits.HasFlag(GroupTraits.MultiLine) ? GroupTraits.Below : GroupTraits.BelowWhenMultiLine,
            LayoutMode.Preserve when nodes.HasLineBreak(node) || places[node.Main].HasFlag(BreakPlaces.Below) => GroupTraits.Below,
            _ => GroupTraits.None
        };
        return (below != GroupTraits.None) && (position.IsBehindRange || (position.IsFirst ? position.IsTableClause : IsBeforeGroup(tokens[position.Previous]))) ? below : GroupTraits.None;
    }

    private static bool IsBeforeGroup(SqlToken token) => (token.Kind == SqlTokenKind.Operator) || (token.Keyword is
        SqlKeyword.All or
        SqlKeyword.Any or
        SqlKeyword.Between or
        SqlKeyword.Else or
        SqlKeyword.Exists or
        SqlKeyword.From or
        SqlKeyword.Glob or
        SqlKeyword.Ilike or
        SqlKeyword.In or
        SqlKeyword.Lateral or
        SqlKeyword.Like or
        SqlKeyword.Regexp or
        SqlKeyword.Rlike or
        SqlKeyword.Some or
        SqlKeyword.Then or
        SqlKeyword.To);
}
