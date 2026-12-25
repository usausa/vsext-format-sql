namespace BeaverKnife.FormatSql.Core.Syntax;

public readonly ref partial struct TokenRoleReader
{
    private static readonly KeywordSet ConflictKeywords = new(
        SqlKeyword.Conflict,
        SqlKeyword.Constraint,
        SqlKeyword.Do,
        SqlKeyword.Duplicate,
        SqlKeyword.Key,
        SqlKeyword.Nothing,
        SqlKeyword.On,
        SqlKeyword.Set,
        SqlKeyword.Update,
        SqlKeyword.Where);

    private static readonly KeywordSet ReservedKeywords = new(
        SqlKeyword.And,
        SqlKeyword.As,
        SqlKeyword.Between,
        SqlKeyword.Distinct,
        SqlKeyword.Else,
        SqlKeyword.Except,
        SqlKeyword.Exists,
        SqlKeyword.From,
        SqlKeyword.Having,
        SqlKeyword.In,
        SqlKeyword.Intersect,
        SqlKeyword.Into,
        SqlKeyword.Is,
        SqlKeyword.Not,
        SqlKeyword.Null,
        SqlKeyword.On,
        SqlKeyword.Or,
        SqlKeyword.Select,
        SqlKeyword.Then,
        SqlKeyword.Union,
        SqlKeyword.When,
        SqlKeyword.Where);

    private readonly SqlNesting nesting;

    private readonly SqlQueries queries;

    private readonly ReadOnlySpan<SqlToken> tokens;

    private readonly Span<SqlTokenRoles> roles;

    private TokenRoleReader(SqlNesting nesting, SqlQueries queries, Span<SqlTokenRoles> roles)
    {
        this.nesting = nesting;
        this.queries = queries;
        tokens = nesting.Tokens.Span[..queries.Statement.End];
        this.roles = roles;
    }

    public static void Read(SqlNesting nesting, SqlQueries queries, Span<SqlTokenRoles> roles)
    {
        var reader = new TokenRoleReader(nesting, queries, roles);
        if (queries.Definition is { } definition)
        {
            reader.ReadDefinition(definition);
        }

        reader.ReadQuery(queries.Statement);
    }

    private void ReadQuery(SqlQuery query)
    {
        foreach (var clause in queries.GetClauses(query))
        {
            if (clause.Kind is not (SqlClauseKind.Create or SqlClauseKind.Table or SqlClauseKind.Definition or SqlClauseKind.Action))
            {
                ReadClause(clause);
            }
        }
    }

    private void ReadClause(SqlClause clause)
    {
        ReadHead(clause);
        ReadRange(clause.BodyStart, clause.End, clause, GetPhrases(clause));
        if (clause.Kind == SqlClauseKind.With)
        {
            ReadNames(clause);
        }
        else if (clause.Kind == SqlClauseKind.Insert)
        {
            ReadTable(clause);
        }
    }

    private void ReadHead(SqlClause clause)
    {
        for (var i = clause.Start; i < clause.BodyStart;)
        {
            var keyword = tokens[i].Keyword;
            roles[i] = IsHeadKeyword(i, clause) ? SqlTokenRoles.Keyword : SqlTokenRoles.None;
            if (tokens[i].Kind == SqlTokenKind.OpenParenthesis)
            {
                ReadParenthesis(i, default, QueryPhrases.Expression);
            }

            i = nesting.GetNext(i);
            if (keyword == SqlKeyword.Where)
            {
                var start = i;
                i = FindKeyword(start, clause.BodyStart, SqlKeyword.Do);
                ReadRange(start, i, clause, QueryPhrases.Expression);
            }
        }
    }

    private bool IsHeadKeyword(int index, SqlClause clause) => tokens[clause.Start].Keyword switch
    {
        SqlKeyword.On => ConflictKeywords.Contains(tokens[index].Keyword) && !IsMarked(FindPrevious(index), SqlKeyword.Constraint),
        SqlKeyword.Exec or SqlKeyword.Execute => index == clause.Start,
        _ => tokens[index].Keyword != SqlKeyword.None
    };

    private KeywordPhrases GetPhrases(SqlClause clause) => clause.Kind switch
    {
        SqlClauseKind.None or SqlClauseKind.From or SqlClauseKind.Join or SqlClauseKind.Using or SqlClauseKind.Insert or SqlClauseKind.Merge => QueryPhrases.Table,
        SqlClauseKind.List when GetHead(clause) is SqlKeyword.Update or SqlKeyword.Delete => QueryPhrases.Table,
        SqlClauseKind.List when GetHead(clause) == SqlKeyword.Group => QueryPhrases.Grouping,
        SqlClauseKind.Condition when GetHead(clause) == SqlKeyword.Connect => QueryPhrases.Hierarchy,
        SqlClauseKind.Inline when GetKeyword(FindNext(clause.Start)) is SqlKeyword.Xml or SqlKeyword.Json => QueryPhrases.Output,
        _ => QueryPhrases.Expression
    };

    private int FindKeyword(int start, int end, SqlKeyword keyword)
    {
        var index = start;
        while ((index < end) && (tokens[index].Keyword != keyword))
        {
            index = nesting.GetNext(index);
        }

        return index;
    }

    private void ReadParenthesis(int open, SqlClause clause, KeywordPhrases phrases)
    {
        if (queries.Find(open) is { } query)
        {
            ReadQuery(query);
        }
        else if (FindInnerPhrases(open, clause, phrases) is { } inner)
        {
            ReadRange(open + 1, nesting.GetNext(open) - 1, default, inner);
        }
        else
        {
            ReadHints(open, open + 1);
        }
    }

    private void ReadRange(int start, int end, SqlClause clause, KeywordPhrases place)
    {
        var phrases = place;
        var index = start;
        while (index < end)
        {
            var keyword = tokens[index].Keyword;
            var next = nesting.GetNext(index);
            if (tokens[index].Kind == SqlTokenKind.OpenParenthesis)
            {
                ReadParenthesis(index, clause, phrases);
            }
            else if (tokens[index].Kind == SqlTokenKind.Comma)
            {
                phrases = place;
            }
            else if ((keyword == SqlKeyword.Case) && (nesting.GetPartner(index) is { } partner))
            {
                roles[index] = SqlTokenRoles.Keyword;
                roles[partner] = SqlTokenRoles.Keyword;
                ReadRange(index + 1, partner, clause, GetInnerPhrases(phrases));
            }
            else if (keyword != SqlKeyword.None)
            {
                if (FindPhrase(phrases, index, start, end) is { } phrase)
                {
                    next = ReadPhrase(phrase, index);
                }
                else
                {
                    roles[index] = IsReserved(keyword) || IsKeyword(index, clause, phrases) ? SqlTokenRoles.Keyword : SqlTokenRoles.None;
                }

                phrases = GetMarked(index) switch
                {
                    SqlKeyword.For when IsMarked(FindPrevious(next), SqlKeyword.From) => QueryPhrases.Period,
                    SqlKeyword.On => QueryPhrases.Expression,
                    _ => phrases
                };
            }

            index = next;
        }
    }

    private KeywordPhrases? FindInnerPhrases(int open, SqlClause clause, KeywordPhrases phrases)
    {
        var previous = FindPrevious(open);
        return GetMarked(previous) switch
        {
            SqlKeyword.None when IsHintedTable(previous, open, clause, phrases) => null,
            SqlKeyword.Option => null,
            SqlKeyword.With when (previous >= clause.BodyStart) && HasOnlyHints(open) => null,
            SqlKeyword.Over => QueryPhrases.Frame,
            SqlKeyword.As when GetHead(clause) == SqlKeyword.Window => QueryPhrases.Frame,
            SqlKeyword.Sets => QueryPhrases.Grouping,
            SqlKeyword.Against => QueryPhrases.Search,
            SqlKeyword.Tablesample or SqlKeyword.Bernoulli or SqlKeyword.System => QueryPhrases.Sample,
            _ => GetInnerPhrases(phrases)
        };
    }

    private static KeywordPhrases GetInnerPhrases(KeywordPhrases phrases) => (phrases == QueryPhrases.Hierarchy) || (phrases == QueryPhrases.Hint) ? phrases : QueryPhrases.Expression;

    private int FindPrevious(int index) => SqlTokens.FindLastCode(tokens[..index]);

    private int FindNext(int index) => SqlTokens.FindNext(nesting, tokens, index);

    private SqlKeyword GetKeyword(int index) => SqlTokens.GetKeyword(tokens, index);

    private bool IsMarked(int index, SqlKeyword keyword) => GetMarked(index) == keyword;

    private SqlKeyword GetMarked(int index) => (index >= 0) && roles[index].HasFlag(SqlTokenRoles.Keyword) ? tokens[index].Keyword : SqlKeyword.None;

    private SqlKeyword GetHead(SqlClause clause) => clause.Start < clause.BodyStart ? tokens[clause.Start].Keyword : SqlKeyword.None;

    private bool IsKeyword(int index, SqlClause clause, KeywordPhrases phrases)
    {
        var keyword = tokens[index].Keyword;
        var previous = FindPrevious(index);
        var next = FindNext(index);
        var follower = GetKeyword(next);
        var isOperand = ((index > 0) && tokens[index - 1].ExpectsOperand) || IsMarked(previous, SqlKeyword.On) || IsMarked(previous, SqlKeyword.Update);
        return keyword switch
        {
            SqlKeyword.Asc or SqlKeyword.Desc or SqlKeyword.For or SqlKeyword.Using => !isOperand,
            SqlKeyword.Like or SqlKeyword.Ilike or SqlKeyword.Rlike or SqlKeyword.Regexp or SqlKeyword.Glob => IsBetweenOperands(isOperand, previous, next),
            SqlKeyword.Similar => IsBetweenOperands(isOperand, previous, next) && (follower == SqlKeyword.To),
            SqlKeyword.To => IsMarked(previous, SqlKeyword.Similar) || ((clause.Kind == SqlClauseKind.With) && !isOperand),
            SqlKeyword.Escape => !isOperand && (GetKind(next) is SqlTokenKind.StringLiteral or SqlTokenKind.Variable),
            SqlKeyword.Order or SqlKeyword.Partition => follower == SqlKeyword.By,
            SqlKeyword.Group => (follower == SqlKeyword.By) || IsMarked(previous, SqlKeyword.Within),
            SqlKeyword.By => IsMarked(previous, SqlKeyword.Group) || IsMarked(previous, SqlKeyword.Order) || IsMarked(previous, SqlKeyword.Partition) || IsMarked(previous, SqlKeyword.First),
            SqlKeyword.Within => (follower == SqlKeyword.Group) && IsParenthesis(FindNext(next)),
            SqlKeyword.Nulls => !isOperand && (follower is SqlKeyword.First or SqlKeyword.Last),
            SqlKeyword.First or SqlKeyword.Last => IsMarked(previous, SqlKeyword.Nulls) || IsMarked(previous, SqlKeyword.Depth) || IsMarked(previous, SqlKeyword.Breadth),
            SqlKeyword.Filter => IsBehindParenthesis(previous) && IsParenthesis(next),
            SqlKeyword.Over => (IsBehindParenthesis(previous) || (tokens[previous].Keyword == SqlKeyword.Nulls)) && IsWindowName(next),
            SqlKeyword.Lateral => IsFunction(next),
            SqlKeyword.Default => !IsParenthesis(next),
            SqlKeyword.Values => IsMarked(previous, SqlKeyword.Default),
            SqlKeyword.Do => (clause.Kind == SqlClauseKind.None) && (follower == SqlKeyword.Nothing),
            SqlKeyword.Nothing => IsMarked(previous, SqlKeyword.Do),
            SqlKeyword.With => follower is not (SqlKeyword.Time or SqlKeyword.Local),
            SqlKeyword.Collate => !isOperand && IsName(next),
            SqlKeyword.Next => (follower == SqlKeyword.Value) && (GetKeyword(FindNext(next)) == SqlKeyword.For),
            SqlKeyword.Value => IsMarked(previous, SqlKeyword.Next) && (follower == SqlKeyword.For),
            SqlKeyword.Ties => IsMarked(previous, SqlKeyword.With) && (clause.Kind != SqlClauseKind.With),
            SqlKeyword.Top => (tokens[previous].Keyword is SqlKeyword.Update or SqlKeyword.Delete) && (GetKind(next) is SqlTokenKind.Number or SqlTokenKind.Variable or SqlTokenKind.OpenParenthesis),
            SqlKeyword.Percent when IsMarked(FindPrevious(nesting.GetPartner(previous) ?? previous), SqlKeyword.Top) => true,
            SqlKeyword.LowPriority or SqlKeyword.HighPriority or SqlKeyword.Delayed or SqlKeyword.Quick or SqlKeyword.Ignore when IsBehindVerb(previous) => (next < clause.End) && IsName(next),
            SqlKeyword.Replace or SqlKeyword.Ignore or SqlKeyword.Rollback or SqlKeyword.Abort or SqlKeyword.Fail => IsMarked(previous, SqlKeyword.Or) && IsMarked(FindPrevious(previous), SqlKeyword.Update),
            SqlKeyword.All => (previous < clause.BodyStart) && ((clause.Kind == SqlClauseKind.Limit) || (GetHead(clause) == SqlKeyword.Group)),
            SqlKeyword.Both or SqlKeyword.Leading or SqlKeyword.Trailing => IsTrim(previous) && ((follower == SqlKeyword.From) || IsValue(next, tokens.Length)),
            SqlKeyword.Match => IsParenthesis(next) && IsBeforeAgainst(FindNext(next)),
            SqlKeyword.Against => IsParenthesis(next) && IsBehindParenthesis(previous) && IsMarked(FindGroupHead(previous), SqlKeyword.Match),
            SqlKeyword.Repeatable => IsParenthesis(next) && IsBehindParenthesis(previous) && IsSample(previous),
            SqlKeyword.Array => isOperand && IsSubscript(index + 1),
            SqlKeyword.IsNull or SqlKeyword.NotNull => !isOperand && IsConditionEnd(next, clause, phrases),
            _ => clause.Kind switch
            {
                SqlClauseKind.Inline when GetHead(clause) == SqlKeyword.Into => (keyword is SqlKeyword.Temp or SqlKeyword.Temporary or SqlKeyword.Unlogged or SqlKeyword.Table) && (next < clause.End) && IsName(next),
                SqlClauseKind.Limit or SqlClauseKind.Offset => !isOperand && (keyword is SqlKeyword.Row or SqlKeyword.Rows or SqlKeyword.Only or SqlKeyword.Percent),
                SqlClauseKind.Inline when GetHead(clause) == SqlKeyword.For => IsLockWord(keyword, previous),
                SqlClauseKind.Inline when GetHead(clause) == SqlKeyword.With => (keyword is SqlKeyword.Option or SqlKeyword.Constraint) || IsMarked(previous, SqlKeyword.With) || IsMarked(FindPrevious(previous), SqlKeyword.With),
                SqlClauseKind.With => IsNameWord(keyword, previous, next, isOperand),
                _ => (phrases == QueryPhrases.Frame) && IsFrameWord(keyword, follower, isOperand && (tokens[previous].Kind != SqlTokenKind.OpenParenthesis))
            }
        };
    }

    private static bool IsReserved(SqlKeyword keyword) => ReservedKeywords.Contains(keyword);

    private static bool IsOperandStart(SqlKeyword keyword) => keyword is SqlKeyword.Exists or SqlKeyword.Not or SqlKeyword.Null;

    private bool IsBetweenOperands(bool isOperand, int previous, int next)
    {
        var follower = GetKeyword(next);
        return (!isOperand || IsMarked(previous, SqlKeyword.Not)) &&
            (GetKind(next) is not (null or SqlTokenKind.Comma or SqlTokenKind.CloseParenthesis)) &&
            (!IsReserved(follower) || IsOperandStart(follower));
    }

    private SqlTokenKind? GetKind(int index) => index < tokens.Length ? tokens[index].Kind : null;

    private bool IsParenthesis(int index) => GetKind(index) == SqlTokenKind.OpenParenthesis;

    private bool IsName(int index) => (GetKind(index) is SqlTokenKind.Word or SqlTokenKind.Name) && !IsReserved(tokens[index].Keyword);

    private bool IsBehindParenthesis(int previous) => tokens[previous].Kind == SqlTokenKind.CloseParenthesis;

    private bool IsBehindVerb(int previous) => GetMarked(previous) is
        SqlKeyword.Insert or
        SqlKeyword.Update or
        SqlKeyword.Delete or
        SqlKeyword.LowPriority or
        SqlKeyword.HighPriority or
        SqlKeyword.Delayed or
        SqlKeyword.Quick;

    private bool IsTrim(int open) => IsParenthesis(open) && (GetKeyword(FindPrevious(open)) == SqlKeyword.Trim);

    private bool IsBeforeAgainst(int index) => (GetKeyword(index) == SqlKeyword.Against) && IsParenthesis(FindNext(index));

    private int FindGroupHead(int close) => nesting.GetPartner(close) is { } open ? FindPrevious(open) : -1;

    private bool IsSample(int close)
    {
        var head = FindGroupHead(close);
        return (head >= 0) && (IsMarked(head, SqlKeyword.Tablesample) || IsMarked(FindPrevious(head), SqlKeyword.Tablesample));
    }

    private bool IsSubscript(int index) =>
        (GetKind(index) == SqlTokenKind.Name) && (tokens[index].Range.Offset == tokens[index - 1].Range.End) && (nesting.Source[tokens[index].Range.Offset] == '[');

    private bool IsConditionEnd(int index, SqlClause clause, KeywordPhrases phrases) =>
        (GetKeyword(index) is SqlKeyword.And or SqlKeyword.Or or SqlKeyword.Then) ||
        (clause == default ? GetKind(index) is null or SqlTokenKind.CloseParenthesis : (index >= clause.End) && (clause.Kind is SqlClauseKind.Condition or SqlClauseKind.Join) && (phrases == QueryPhrases.Expression));

    private bool IsFunction(int start)
    {
        var index = start;
        while (IsName(index))
        {
            index = FindNext(index);
            if ((index == tokens.Length) || !SqlTokens.IsPeriod(nesting.Source, tokens[index]))
            {
                break;
            }

            index = FindNext(index);
        }

        return IsParenthesis(index);
    }

    private bool IsWindowName(int index) => IsParenthesis(index) || IsName(index);

    private bool IsLockWord(SqlKeyword keyword, int previous) => keyword switch
    {
        SqlKeyword.Update or SqlKeyword.Share => IsMarked(previous, SqlKeyword.For) || IsMarked(previous, SqlKeyword.Key),
        SqlKeyword.No or SqlKeyword.Key => IsMarked(previous, SqlKeyword.For) || IsMarked(previous, SqlKeyword.No),
        SqlKeyword.Xml or SqlKeyword.Json or SqlKeyword.Browse => IsMarked(previous, SqlKeyword.For),
        SqlKeyword.Auto or SqlKeyword.Explicit or SqlKeyword.Path or SqlKeyword.Raw => IsMarked(previous, SqlKeyword.Xml) || IsMarked(previous, SqlKeyword.Json),
        SqlKeyword.Of or SqlKeyword.NoWait or SqlKeyword.Wait or SqlKeyword.Skip => !IsMarked(previous, SqlKeyword.Of) && (tokens[previous].Kind != SqlTokenKind.Comma),
        SqlKeyword.Locked => IsMarked(previous, SqlKeyword.Skip),
        _ => false
    };

    private bool IsNameWord(SqlKeyword keyword, int previous, int next, bool isOperand) => keyword switch
    {
        SqlKeyword.XmlNamespaces => IsParenthesis(next) && IsMarked(previous, SqlKeyword.With),
        SqlKeyword.Materialized => IsParenthesis(next) && (IsMarked(previous, SqlKeyword.As) || IsMarked(previous, SqlKeyword.Not)),
        SqlKeyword.Search => GetKeyword(next) is SqlKeyword.Depth or SqlKeyword.Breadth,
        SqlKeyword.Depth or SqlKeyword.Breadth => IsMarked(previous, SqlKeyword.Search),
        SqlKeyword.Cycle or SqlKeyword.Set => !isOperand && !roles[previous].HasFlag(SqlTokenRoles.Keyword),
        _ => false
    };

    private static bool IsFrameWord(SqlKeyword keyword, SqlKeyword follower, bool isOperand) => keyword switch
    {
        SqlKeyword.Rows or SqlKeyword.Range or SqlKeyword.Groups or SqlKeyword.Row or SqlKeyword.Preceding or SqlKeyword.Following => !isOperand,
        SqlKeyword.Unbounded => !isOperand || (follower is SqlKeyword.Preceding or SqlKeyword.Following),
        SqlKeyword.Current => !isOperand || (follower == SqlKeyword.Row),
        _ => false
    };

    private void ReadNames(SqlClause clause)
    {
        var isColumn = false;
        for (var i = clause.BodyStart; i < clause.End; i = nesting.GetNext(i))
        {
            if (roles[i].HasFlag(SqlTokenRoles.Keyword))
            {
                isColumn = (tokens[i].Keyword is SqlKeyword.Search or SqlKeyword.Cycle) || (isColumn && (tokens[i].Keyword != SqlKeyword.Set));
            }
            else if (IsParenthesis(i) && (GetKeyword(FindNext(i)) == SqlKeyword.As))
            {
                roles[i] = SqlTokenRoles.ColumnList;
            }
            else if (isColumn && (tokens[i].Kind == SqlTokenKind.Comma))
            {
                roles[i] = SqlTokenRoles.ColumnSeparator;
            }
        }
    }

    private void ReadTable(SqlClause clause)
    {
        for (var i = clause.BodyStart; i < clause.End; i = nesting.GetNext(i))
        {
            if (IsParenthesis(i) && (queries.Find(i) is not { IsSubquery: true }) && (tokens[FindPrevious(i)].Keyword is not (SqlKeyword.With or SqlKeyword.Partition)))
            {
                roles[i] = SqlTokenRoles.ColumnList;
                return;
            }
        }
    }
}
