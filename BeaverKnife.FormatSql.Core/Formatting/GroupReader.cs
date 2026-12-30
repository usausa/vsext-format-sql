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

    private readonly BreakRules rules;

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
        rules = new BreakRules(nesting, options, roles, placements, groups, places);
        this.groups = groups;
    }

    public static void Read(SqlNesting nesting, SqlQueries queries, FormatterOptions options, ReadOnlySpan<SqlTokenRoles> roles, ReadOnlySpan<CommentPlacement> placements, ReadOnlySpan<BreakPlaces> places, Span<GroupTraits> groups)
    {
        var statement = queries.Statement;
        new GroupReader(nesting, queries, options, roles, placements, places, groups).ReadNodes(statement.Start - 1, statement.Start, statement.End, queries.GetClauses(statement), false);
    }

    private GroupContent ReadNodes(int previous, int start, int end, ReadOnlySpan<SqlClause> clauses, bool isCondition)
    {
        var hasBreak = false;
        var isMultiLine = false;
        var isBreakable = false;
        var isInsert = false;
        var operators = default(LogicalOperatorReader);
        var position = new GroupPosition(default, GroupTraits.None, previous, false, isCondition, end);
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
                position = position with { Clause = clauses[0], RowTraits = isInsert ? GetRowTraits(clauses) : GroupTraits.None };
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

    private GroupTraits GetRowTraits(ReadOnlySpan<SqlClause> clauses)
    {
        var index = 0;
        while ((index < clauses.Length) && (clauses[index].Kind is SqlClauseKind.Insert or SqlClauseKind.List or SqlClauseKind.Inline))
        {
            index++;
        }

        var hasManyRows = (index < clauses.Length) && (clauses[index].Kind == SqlClauseKind.Values) && SqlTokens.HasManyItems(nesting, tokens[..clauses[index].End], clauses[index].BodyStart);
        return clauses[0].Kind switch
        {
            SqlClauseKind.Insert => hasManyRows ? GroupTraits.InsertList | GroupTraits.MultiRowColumns : GroupTraits.InsertList,
            SqlClauseKind.Values => hasManyRows ? GroupTraits.InsertRow : GroupTraits.InsertList,
            _ => GroupTraits.None
        };
    }

    private GroupContent ReadGroup(LayoutNode node, int close, GroupPosition position)
    {
        var open = node.Main;
        var end = nodes.FindStart(close);
        var query = queries.Find(open);
        var traits = ReadTraits(open, close, query, position);
        var content = ReadNodes(open, nodes.FindContent(open), end, query is { } nested ? queries.GetClauses(nested) : [], traits.HasFlag(GroupTraits.Condition));
        var hasBreak = content.HasBreak || nodes.HasLineBreak(end, close + 1);
        if (traits.HasFlag(GroupTraits.Condition) && IsHanging(open, end))
        {
            traits = ReadHanging(open, traits, content, hasBreak);
        }
        else
        {
            traits |= content.IsMultiLine || IsMultiLine(open, close, traits, hasBreak) ? GroupTraits.MultiLine : GroupTraits.None;
            traits |= IsBreakable(open, traits, content, position) ? GroupTraits.Breakable : GroupTraits.None;
            traits |= GetBelow(traits, position);
        }

        groups[open] = traits;
        return new GroupContent(hasBreak, traits.HasFlag(GroupTraits.MultiLine), (traits & (GroupTraits.Breakable | GroupTraits.Container)) != GroupTraits.None);
    }

    private bool IsMultiLine(int open, int close, GroupTraits traits, bool hasBreak)
    {
        if ((places[open] & (BreakPlaces.Parenthesis | BreakPlaces.Subquery | BreakPlaces.Case | BreakPlaces.Insert)) != BreakPlaces.None)
        {
            return true;
        }

        return GetMode(traits) switch
        {
            BreakMode.Always => true,
            BreakMode.IfWritten => hasBreak,
            BreakMode.IfMultipleWhen => HasManyBranches(open + 1, close),
            _ => false
        };
    }

    private bool IsBreakable(int open, GroupTraits traits, GroupContent content, GroupPosition position)
    {
        if ((traits & (GroupTraits.Case | GroupTraits.Subquery)) != GroupTraits.None)
        {
            return true;
        }

        return IsRowOrColumns(open, position)
            ? traits.HasFlag(GroupTraits.InsertList) && (GetMode(traits) != BreakMode.Never)
            : content.IsBreakable && !roles[open].HasFlag(SqlTokenRoles.TypeSize);
    }

    private bool IsHanging(int open, int end)
    {
        if ((options.ConditionParenthesisContentPosition == ContentPosition.NextLine) && (options.ConditionParenthesisClosePosition == EndPosition.NextLine))
        {
            return false;
        }

        var start = nodes.FindContent(open);
        return !HasOwnDirective(start, nodes.FindHead(start, end)) && !HasOwnDirective(nodes.FindTail(start, end), end);
    }

    private bool HasOwnDirective(int start, int end)
    {
        for (var i = start; i < end; i++)
        {
            if ((tokens[i].Directive != DirectiveKind.None) && (placements[i] == CommentPlacement.OwnLine))
            {
                return true;
            }
        }

        return false;
    }

    private GroupTraits ReadHanging(int open, GroupTraits traits, GroupContent content, bool hasBreak)
    {
        var breaks = rules.ReadContent(open);
        var isBelow = rules.IsContentBelow(open, breaks);
        var isWritten = places[open].HasFlag(BreakPlaces.Parenthesis) || (hasBreak && (options.BreakParentheses == BreakMode.IfWritten));
        traits |= GroupTraits.Hanging;
        traits |= content.IsMultiLine || (isWritten && (isBelow || breaks.IsMultiLine)) ? GroupTraits.MultiLine : GroupTraits.None;
        if (!content.IsBreakable)
        {
            return traits;
        }

        return traits | (isBelow || breaks.HasSeparator ? GroupTraits.Breakable : GroupTraits.Container);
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

        if (IsRowOrColumns(open, position))
        {
            return GroupTraits.Parenthesis | GetListTraits(open, close, position);
        }

        if (roles[open].HasFlag(SqlTokenRoles.ArgumentList))
        {
            return GroupTraits.Parenthesis | GroupTraits.Function;
        }

        return GroupTraits.Parenthesis | (IsCondition(open, close, position) ? GroupTraits.Condition : GroupTraits.None);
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

    private bool IsCondition(int open, int close, GroupPosition position)
    {
        var first = SqlTokens.FindCode(tokens, open + 1);
        if ((first == close) || IsCall(position))
        {
            return false;
        }

        if ((tokens[first].Keyword == SqlKeyword.Case) && (SqlTokens.FindNext(nesting, tokens, first) == close))
        {
            return true;
        }

        var operators = default(LogicalOperatorReader);
        var hasOperator = false;
        for (var i = first; i < close; i = nesting.GetNext(i))
        {
            if (tokens[i].Kind == SqlTokenKind.Comma)
            {
                return false;
            }

            hasOperator |= operators.Read(tokens[i].Keyword);
        }

        return hasOperator || (IsConditionStart(position) && IsConditionEnd(close, position));
    }

    private bool IsCall(GroupPosition position)
    {
        if (position.IsFirst || (tokens[position.Previous].Kind is SqlTokenKind.Operator or SqlTokenKind.Comma or SqlTokenKind.OpenParenthesis))
        {
            return false;
        }

        return !roles[position.Previous].HasFlag(SqlTokenRoles.Keyword) || !IsBeforeExpression(tokens[position.Previous].Keyword);
    }

    private static bool IsBeforeExpression(SqlKeyword keyword) => LogicalOperatorReader.IsLogical(keyword) || (keyword is
        SqlKeyword.All or
        SqlKeyword.As or
        SqlKeyword.Between or
        SqlKeyword.By or
        SqlKeyword.Case or
        SqlKeyword.Distinct or
        SqlKeyword.Else or
        SqlKeyword.Having or
        SqlKeyword.Is or
        SqlKeyword.Like or
        SqlKeyword.Not or
        SqlKeyword.On or
        SqlKeyword.Returning or
        SqlKeyword.Select or
        SqlKeyword.Set or
        SqlKeyword.Then or
        SqlKeyword.When or
        SqlKeyword.Where);

    private bool IsConditionStart(GroupPosition position)
    {
        if (position.IsFirst)
        {
            return position.Clause.Kind == SqlClauseKind.Condition;
        }

        var previous = tokens[position.Previous];
        return (position.IsCondition && (previous.Kind == SqlTokenKind.OpenParenthesis)) ||
            (LogicalOperatorReader.IsLogical(previous.Keyword) && !position.IsBehindRange) ||
            (previous.Keyword is SqlKeyword.Having or SqlKeyword.Not or SqlKeyword.On or SqlKeyword.When or SqlKeyword.Where);
    }

    private bool IsConditionEnd(int close, GroupPosition position)
    {
        var next = SqlTokens.FindCode(tokens, close + 1);
        return (next >= position.End) ||
            ((position.Clause.End > 0) && (next >= position.Clause.End)) ||
            LogicalOperatorReader.IsLogical(tokens[next].Keyword) ||
            (tokens[next].Keyword == SqlKeyword.Then);
    }

    private GroupTraits GetListTraits(int open, int close, GroupPosition position) =>
        SqlTokens.FindCode(tokens, open + 1) == close ? position.RowTraits & GroupTraits.MultiRowColumns : position.RowTraits;

    private bool IsRowOrColumns(int open, GroupPosition position) => position.Clause.Kind switch
    {
        SqlClauseKind.Insert => roles[open].HasFlag(SqlTokenRoles.ColumnList),
        SqlClauseKind.Values => position.IsFirst || (tokens[position.Previous].Kind is SqlTokenKind.Comma or SqlTokenKind.OpenParenthesis) || (tokens[position.Previous].Keyword == SqlKeyword.Row),
        _ => false
    };

    private BreakMode GetMode(GroupTraits traits)
    {
        if (traits.HasFlag(GroupTraits.Case))
        {
            return options.BreakCaseExpressions;
        }

        if (traits.HasFlag(GroupTraits.Subquery))
        {
            return options.BreakSubqueries;
        }

        if ((traits & (GroupTraits.InsertRow | GroupTraits.TableColumns)) != GroupTraits.None)
        {
            return BreakMode.Never;
        }

        if (traits.HasFlag(GroupTraits.InsertList | GroupTraits.MultiRowColumns))
        {
            return options.BreakInsertMultiRowColumns;
        }

        return traits.HasFlag(GroupTraits.InsertList) ? options.BreakInsertLists : options.BreakParentheses;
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

    private GroupTraits GetBelow(GroupTraits traits, GroupPosition position)
    {
        if ((traits & (GroupTraits.Case | GroupTraits.Subquery)) == GroupTraits.None)
        {
            return GroupTraits.None;
        }

        var openPosition = traits.HasFlag(GroupTraits.Case) ? options.CaseExpressionPosition : options.SubqueryOpenPosition;
        if ((openPosition == LinePosition.SameLine) || !(position.IsBehindRange || (position.IsFirst ? position.IsTableClause : IsBeforeGroup(tokens[position.Previous]))))
        {
            return GroupTraits.None;
        }

        return traits.HasFlag(GroupTraits.MultiLine) ? GroupTraits.Below : GroupTraits.BelowWhenMultiLine;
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
