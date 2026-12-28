namespace BeaverKnife.FormatSql.Core.Syntax;

public ref struct ClauseReader
{
    private static readonly KeywordSet NameFollowers = new(
        SqlKeyword.And,
        SqlKeyword.As,
        SqlKeyword.Between,
        SqlKeyword.Cross,
        SqlKeyword.Except,
        SqlKeyword.From,
        SqlKeyword.Full,
        SqlKeyword.Group,
        SqlKeyword.Having,
        SqlKeyword.In,
        SqlKeyword.Inner,
        SqlKeyword.Intersect,
        SqlKeyword.Into,
        SqlKeyword.Is,
        SqlKeyword.Join,
        SqlKeyword.Left,
        SqlKeyword.Like,
        SqlKeyword.Natural,
        SqlKeyword.On,
        SqlKeyword.Or,
        SqlKeyword.Order,
        SqlKeyword.Right,
        SqlKeyword.Union,
        SqlKeyword.Where);

    private readonly SqlNesting nesting;

    private readonly ReadOnlySpan<SqlToken> tokens;

    private readonly ICollection<SqlClause> clauses;

    private int start;

    private SqlClause? current;

    private SqlKeyword verb;

    private bool isDefinition;

    private ClauseReader(SqlNesting nesting, int start, int end, ICollection<SqlClause> clauses)
    {
        this.nesting = nesting;
        tokens = nesting.Tokens.Span[..end];
        this.start = start;
        this.clauses = clauses;
    }

    public static void Read(SqlNesting nesting, int start, int end, ICollection<SqlClause> clauses) =>
        new ClauseReader(nesting, start, end, clauses).Read();

    private void Read()
    {
        var index = start;
        while (index < tokens.Length)
        {
            index = tokens[index].IsComment ? ReadComment(index) : ReadCode(index);
        }

        if (current is { } last)
        {
            clauses.Add(last with { End = tokens.Length });
        }
    }

    private int ReadComment(int index)
    {
        if (current is null)
        {
            Begin(SqlClauseKind.None, index, index);
        }

        return index + 1;
    }

    private void Begin(SqlClauseKind kind, int index, int bodyStart)
    {
        if (current is { } previous)
        {
            clauses.Add(previous with { End = index });
        }

        current = new SqlClause(kind, index, bodyStart, tokens.Length);
    }

    private int ReadCode(int index)
    {
        var keyword = tokens[index].Keyword;
        if ((verb == SqlKeyword.None) && (keyword is SqlKeyword.Select or SqlKeyword.Insert or SqlKeyword.Update or SqlKeyword.Delete or SqlKeyword.Merge or SqlKeyword.Values))
        {
            verb = keyword;
        }

        if ((current?.Kind == SqlClauseKind.When) && (keyword == SqlKeyword.Then))
        {
            return ReadAction(index + 1);
        }

        var head = keyword == SqlKeyword.None ? default : ReadHead(index);
        if (head.End > index)
        {
            if (head.Kind == SqlClauseKind.Create)
            {
                start = head.BodyStart;
                isDefinition = true;
            }

            Begin(head.Kind, index, head.BodyStart);
            return head.End;
        }

        if (IsText(index))
        {
            Begin(SqlClauseKind.None, index, index);
        }

        return nesting.GetNext(index);
    }

    private int ReadAction(int index)
    {
        var body = index;
        while ((body < tokens.Length) && tokens[body].IsComment && (tokens[body].LineBreaks == 0))
        {
            body++;
        }

        start = body;
        var end = body;
        while ((end < tokens.Length) && !IsActionEnd(end))
        {
            end = nesting.GetNext(end);
        }

        if (SqlTokens.FindCode(tokens, body) < end)
        {
            Begin(SqlClauseKind.Action, body, body);
            clauses.Add(new SqlClause(SqlClauseKind.Action, body, body, end));
            current = null;
            Read(nesting, body, end, clauses);
        }

        return end;
    }

    private readonly bool IsActionEnd(int index) =>
        (tokens[index].Keyword is SqlKeyword.When or SqlKeyword.Output or SqlKeyword.Returning or SqlKeyword.Option) && (ReadHead(index).End > index);

    private readonly bool IsText(int index) => current switch
    {
        null or { Kind: SqlClauseKind.Create or SqlClauseKind.With } => true,
        _ => IsQuery(index) && IsBehindTable(index)
    };

    private readonly bool IsBehindTable(int index) =>
        (current is { Kind: SqlClauseKind.Insert, BodyStart: var body }) && (SqlTokens.FindCode(tokens, body) < index);

    private readonly SqlClause ReadHead(int index)
    {
        var next = FindNext(index);
        var follower = GetKeyword(next);
        switch (tokens[index].Keyword)
        {
            case SqlKeyword.Create when IsFirst(index) && (DefinitionReader.Read(nesting, tokens, index) is { } definition):
                return CreateDefinition(definition);
            case SqlKeyword.With when (IsFirst(index) || (current?.Kind == SqlClauseKind.Insert)) && (FindCommonTableEnd(index) is { } end):
                return new SqlClause(SqlClauseKind.With, index, follower == SqlKeyword.Recursive ? next + 1 : index + 1, end);
            case SqlKeyword.With when isDefinition && IsDefinitionOption(next):
                return Create(SqlClauseKind.Inline, index, index + 1);
            case SqlKeyword.Select:
                return Create(SqlClauseKind.List, index, FindSelectBody(index));
            case SqlKeyword.From when !IsJoinedFrom(index):
                return Create(SqlClauseKind.From, index, index + 1);
            case SqlKeyword.Where or SqlKeyword.Having:
                return Create(SqlClauseKind.Condition, index, index + 1);
            case SqlKeyword.Start when (follower == SqlKeyword.With) && !IsName(index) && (IsConnected() || IsBeforeConnect(next)):
                return Create(SqlClauseKind.Condition, index, next + 1);
            case SqlKeyword.Connect when follower == SqlKeyword.By:
                return Create(SqlClauseKind.Condition, index, FindBody(next, FindNext(next), SqlKeyword.NoCycle));
            case SqlKeyword.Group or SqlKeyword.Order or SqlKeyword.Join when IsBehindIndexFor(index):
                return default;
            case SqlKeyword.Group or SqlKeyword.Order when follower == SqlKeyword.By:
                return Create(SqlClauseKind.List, index, next + 1);
            case SqlKeyword.Order when (follower == SqlKeyword.Siblings) && (GetKeyword(FindNext(next)) == SqlKeyword.By):
                return Create(SqlClauseKind.List, index, FindNext(next) + 1);
            case SqlKeyword.Window when (GetKeyword(FindNext(next)) == SqlKeyword.As) && !IsName(index):
            case SqlKeyword.Returning when IsClause(index, next):
            case SqlKeyword.Output when (verb != SqlKeyword.Select) && IsClause(index, next):
            case SqlKeyword.Set when !IsName(index):
            case SqlKeyword.Update when (verb == SqlKeyword.Update) && !IsName(index):
                return Create(SqlClauseKind.List, index, index + 1);
            case SqlKeyword.Limit or SqlKeyword.Offset or SqlKeyword.Fetch when IsClause(index, next):
                return ReadLimit(index);
            case SqlKeyword.Into:
            case SqlKeyword.Option when IsParenthesis(next) && !IsName(index):
            case SqlKeyword.For when follower is SqlKeyword.Update or SqlKeyword.Share or SqlKeyword.No or SqlKeyword.Key or SqlKeyword.Xml or SqlKeyword.Json or SqlKeyword.Browse:
                return Create(SqlClauseKind.Inline, index, index + 1);
            case SqlKeyword.Lock when follower == SqlKeyword.In:
                return Create(SqlClauseKind.Inline, index, FindLockEnd(index, FindNext(next)));
            case SqlKeyword.Insert when (verb == SqlKeyword.Insert) && !IsName(index):
                return Create(SqlClauseKind.Insert, index, FindInsertBody(index));
            case SqlKeyword.Values when (GetPreviousKeyword(index) != SqlKeyword.Default) && (IsClause(index, next) || ((next == tokens.Length) && IsBehindTable(index))):
                return Create(SqlClauseKind.Values, index, index + 1);
            case SqlKeyword.Exec or SqlKeyword.Execute when IsBehindTable(index):
                return Create(SqlClauseKind.Execute, index, FindExecuteBody(index));
            case SqlKeyword.Delete when ((verb == SqlKeyword.Delete) || (follower == SqlKeyword.Where)) && !IsName(index):
                return Create(SqlClauseKind.List, index, FindBody(index, SkipTop(SkipOptions(next)), SqlKeyword.From));
            case SqlKeyword.Merge when (verb == SqlKeyword.Merge) && !IsName(index):
                return Create(SqlClauseKind.Merge, index, FindBody(index, SkipTop(next), SqlKeyword.Into));
            case SqlKeyword.Using when verb == SqlKeyword.Merge:
                return Create(SqlClauseKind.Using, index, index + 1);
            case SqlKeyword.Using when (verb == SqlKeyword.Delete) && (current?.Kind != SqlClauseKind.Join):
                return Create(SqlClauseKind.From, index, index + 1);
            case SqlKeyword.When:
                return Create(SqlClauseKind.When, index, FindWhenBody(index));
            case SqlKeyword.On when verb == SqlKeyword.Insert:
                return Create(SqlClauseKind.List, index, FindConflictBody(index));
            case SqlKeyword.Union or SqlKeyword.Intersect:
            case SqlKeyword.Except when !IsParenthesis(next) || IsQuery(next):
            case SqlKeyword.Minus when IsQuery(next) || (follower is SqlKeyword.Select or SqlKeyword.Values or SqlKeyword.All or SqlKeyword.Distinct):
                return Create(SqlClauseKind.SetOperator, index, follower is SqlKeyword.All or SqlKeyword.Distinct ? next + 1 : index + 1);
            case SqlKeyword.StraightJoin:
                return Create(SqlClauseKind.Join, index, index + 1);
            default:
                return Create(SqlClauseKind.Join, index, FindJoinBody(index));
        }
    }

    private static SqlClause Create(SqlClauseKind kind, int index, int bodyStart) => new(kind, index, bodyStart, bodyStart);

    private readonly SqlClause CreateDefinition(SqlDefinition definition)
    {
        if (definition.Query is { } query)
        {
            return Create(SqlClauseKind.Create, definition.Start, query);
        }

        return definition.List is { } list
            ? new SqlClause(SqlClauseKind.Table, definition.Start, list, tokens.Length)
            : new SqlClause(SqlClauseKind.Definition, definition.Start, definition.Start + 1, tokens.Length);
    }

    private readonly bool IsFirst(int index) => index == SqlTokens.FindCode(tokens, start);

    private readonly bool IsDefinitionOption(int index)
    {
        var next = FindNext(index);
        return GetKeyword(index) switch
        {
            SqlKeyword.Check => GetKeyword(next) == SqlKeyword.Option,
            SqlKeyword.Cascaded or SqlKeyword.Local => (GetKeyword(next) == SqlKeyword.Check) && (GetKeyword(FindNext(next)) == SqlKeyword.Option),
            SqlKeyword.Read => GetKeyword(next) == SqlKeyword.Only,
            SqlKeyword.No => (GetKeyword(next) == SqlKeyword.Data) && (FindNext(next) == tokens.Length),
            SqlKeyword.Data => next == tokens.Length,
            _ => false
        };
    }

    private readonly bool IsJoinedFrom(int index)
    {
        var previous = FindPrevious(index);
        return GetKeyword(previous) switch
        {
            SqlKeyword.Distinct => true,
            SqlKeyword.SystemTime => GetKeyword(FindPrevious(previous)) == SqlKeyword.For,
            _ => false
        };
    }

    private readonly bool IsConnected() => (current is { Kind: SqlClauseKind.Condition, Start: var head }) && (tokens[head].Keyword == SqlKeyword.Connect);

    private readonly bool IsBeforeConnect(int index)
    {
        for (var i = index; (i < tokens.Length) && (tokens[i].Kind != SqlTokenKind.Comma); i = nesting.GetNext(i))
        {
            switch (tokens[i].Keyword)
            {
                case SqlKeyword.Connect when GetKeyword(FindNext(i)) == SqlKeyword.By:
                    return true;
                case SqlKeyword.Start when GetKeyword(FindNext(i)) == SqlKeyword.With:
                    return false;
            }
        }

        return false;
    }

    private readonly bool IsBehindIndexFor(int index)
    {
        var previous = FindPrevious(index);
        return (GetKeyword(previous) == SqlKeyword.For) && (GetKeyword(FindPrevious(previous)) is SqlKeyword.Index or SqlKeyword.Key);
    }

    private readonly int? FindCommonTableEnd(int index)
    {
        var name = FindNext(index);
        if (GetKeyword(name) == SqlKeyword.Recursive)
        {
            name = FindNext(name);
        }

        while (true)
        {
            if ((name >= tokens.Length) || (tokens[name].Kind is not (SqlTokenKind.Word or SqlTokenKind.Name)))
            {
                return null;
            }

            var next = FindNext(name);
            var hasColumns = IsParenthesis(next);
            if (hasColumns)
            {
                next = FindNext(next);
            }

            if (GetKeyword(next) == SqlKeyword.As)
            {
                next = SkipKeyword(SkipKeyword(FindNext(next), SqlKeyword.Not), SqlKeyword.Materialized);
                if (!IsParenthesis(next))
                {
                    return null;
                }

                next = SkipCycle(SkipSearch(FindNext(next)));
            }
            else if (!hasColumns || (GetKeyword(name) != SqlKeyword.XmlNamespaces))
            {
                return null;
            }

            if ((next == tokens.Length) || (tokens[next].Kind != SqlTokenKind.Comma))
            {
                return next;
            }

            name = FindNext(next);
        }
    }

    private readonly int SkipSearch(int index) =>
        (GetKeyword(index) == SqlKeyword.Search) && (GetKeyword(FindNext(index)) is SqlKeyword.Depth or SqlKeyword.Breadth) ? SkipOperand(FindKeyword(index, SqlKeyword.Set)) : index;

    private readonly int SkipCycle(int index)
    {
        if (GetKeyword(index) != SqlKeyword.Cycle)
        {
            return index;
        }

        var next = SkipOperand(FindKeyword(index, SqlKeyword.Set));
        if (GetKeyword(next) == SqlKeyword.To)
        {
            next = SkipOperand(FindKeyword(next, SqlKeyword.Default));
        }

        return GetKeyword(next) == SqlKeyword.Using ? SkipOperand(next) : next;
    }

    private readonly int FindKeyword(int index, SqlKeyword keyword)
    {
        var found = index;
        while ((found < tokens.Length) && (tokens[found].Keyword != keyword))
        {
            found = FindNext(found);
        }

        return found;
    }

    private readonly int SkipOperand(int index) => FindNext(FindNext(index));

    private readonly int SkipKeyword(int index, SqlKeyword keyword) => GetKeyword(index) == keyword ? FindNext(index) : index;

    private readonly int FindSelectBody(int index)
    {
        var body = index + 1;
        while ((body < tokens.Length) && IsHint(tokens[body]))
        {
            body++;
        }

        var next = SqlTokens.FindCode(tokens, body);
        while (IsSelectOption(next))
        {
            var on = FindNext(next);
            var columns = FindNext(on);
            body = (GetKeyword(next) == SqlKeyword.Distinct) && (GetKeyword(on) == SqlKeyword.On) && IsParenthesis(columns) ? nesting.GetNext(columns) : next + 1;
            next = SqlTokens.FindCode(tokens, body);
        }

        var count = FindNext(next);
        if ((GetKeyword(next) != SqlKeyword.Top) || (count >= tokens.Length) || (tokens[count].Kind is not (SqlTokenKind.Number or SqlTokenKind.Variable or SqlTokenKind.OpenParenthesis)))
        {
            return body;
        }

        body = nesting.GetNext(count);
        next = SqlTokens.FindCode(tokens, body);
        if (GetKeyword(next) == SqlKeyword.Percent)
        {
            body = next + 1;
            next = SqlTokens.FindCode(tokens, body);
        }

        var ties = FindNext(next);
        return (GetKeyword(next) == SqlKeyword.With) && (GetKeyword(ties) == SqlKeyword.Ties) ? ties + 1 : body;
    }

    private readonly bool IsSelectOption(int index) => GetKeyword(index) switch
    {
        SqlKeyword.Distinct or SqlKeyword.All or SqlKeyword.StraightJoin => true,
        SqlKeyword.Unique or
        SqlKeyword.DistinctRow or
        SqlKeyword.HighPriority or
        SqlKeyword.SqlBigResult or
        SqlKeyword.SqlBufferResult or
        SqlKeyword.SqlCache or
        SqlKeyword.SqlCalcFoundRows or
        SqlKeyword.SqlNoCache or
        SqlKeyword.SqlSmallResult => IsItem(FindNext(index)),
        _ => false
    };

    private readonly bool IsItem(int index) =>
        IsOperand(index) && ((tokens[index].Kind != SqlTokenKind.Operator) || ((nesting.Source[tokens[index].Range.Offset] == '*') && !IsOperand(FindNext(index))));

    private readonly bool IsHint(SqlToken token) =>
        (token.Kind == SqlTokenKind.BlockComment) && DirectiveReader.IsHint(nesting.Source.AsSpan(token.Range.Offset, token.Range.Length));

    private readonly SqlClause ReadLimit(int index)
    {
        var next = FindNext(index);
        var keyword = tokens[index].Keyword;
        var isBehind = (keyword != SqlKeyword.Limit) && (current?.Kind is SqlClauseKind.Limit or SqlClauseKind.Offset);
        var hasDirection = (keyword == SqlKeyword.Fetch) && (GetKeyword(next) is SqlKeyword.Next or SqlKeyword.First);
        return Create(isBehind ? SqlClauseKind.Offset : SqlClauseKind.Limit, index, hasDirection ? next + 1 : index + 1);
    }

    private readonly int FindLockEnd(int index, int next)
    {
        var mode = FindNext(next);
        return (GetKeyword(next) == SqlKeyword.Share) && (GetKeyword(mode) == SqlKeyword.Mode) ? mode + 1 : index;
    }

    private readonly int FindInsertBody(int index)
    {
        var next = SkipOptions(FindNext(index));
        while (GetKeyword(next) is SqlKeyword.Or or SqlKeyword.Replace or SqlKeyword.Ignore or SqlKeyword.Rollback or SqlKeyword.Abort or SqlKeyword.Fail or SqlKeyword.Overwrite)
        {
            next = FindNext(next);
        }

        return FindBody(index, SkipTop(next), SqlKeyword.Into);
    }

    private readonly int SkipOptions(int index)
    {
        var next = index;
        while (GetKeyword(next) is SqlKeyword.LowPriority or SqlKeyword.HighPriority or SqlKeyword.Delayed or SqlKeyword.Quick or SqlKeyword.Ignore)
        {
            next = FindNext(next);
        }

        return next;
    }

    private readonly int SkipTop(int index) => GetKeyword(index) == SqlKeyword.Top ? SkipKeyword(SkipOperand(index), SqlKeyword.Percent) : index;

    private readonly int FindBody(int index, int next, SqlKeyword keyword) => GetKeyword(next) == keyword ? next + 1 : index + 1;

    private readonly int FindExecuteBody(int index)
    {
        var name = FindNext(index);
        if (IsOperator(FindNext(name), '='))
        {
            name = SkipOperand(name);
        }

        if (IsParenthesis(name))
        {
            return index + 1;
        }

        while (IsOperator(name, '.') || IsOperator(FindNext(name), '.'))
        {
            name = FindNext(name);
        }

        return Math.Min(name + 1, tokens.Length);
    }

    private readonly bool IsOperator(int index, char value) =>
        (index < tokens.Length) && (tokens[index].Kind == SqlTokenKind.Operator) && (tokens[index].Range.Length == 1) && (nesting.Source[tokens[index].Range.Offset] == value);

    private readonly int FindWhenBody(int index)
    {
        var matched = SkipKeyword(FindNext(index), SqlKeyword.Not);
        if (GetKeyword(matched) != SqlKeyword.Matched)
        {
            return index;
        }

        var target = FindNext(FindNext(matched));
        return (GetKeyword(FindNext(matched)) == SqlKeyword.By) && (GetKeyword(target) is SqlKeyword.Target or SqlKeyword.Source) ? target + 1 : matched + 1;
    }

    private readonly int FindConflictBody(int index)
    {
        var next = FindNext(index);
        if (GetKeyword(next) == SqlKeyword.Duplicate)
        {
            var update = FindNext(FindNext(next));
            return GetKeyword(update) == SqlKeyword.Update ? update + 1 : index;
        }

        if (GetKeyword(next) != SqlKeyword.Conflict)
        {
            return index;
        }

        var body = tokens.Length;
        while ((next < tokens.Length) && (tokens[next].Keyword is not (SqlKeyword.Nothing or SqlKeyword.Set)))
        {
            body = tokens[next].Keyword == SqlKeyword.Update ? Math.Min(body, next + 1) : body;
            next = FindNext(next);
        }

        return next < tokens.Length ? next + 1 : body;
    }

    private readonly int FindJoinBody(int index)
    {
        var next = SkipKeyword(index, SqlKeyword.Natural);
        if ((GetKeyword(next) is SqlKeyword.Cross or SqlKeyword.Outer) && (GetKeyword(FindNext(next)) == SqlKeyword.Apply))
        {
            return FindNext(next) + 1;
        }

        if (GetKeyword(next) is SqlKeyword.Inner or SqlKeyword.Left or SqlKeyword.Right or SqlKeyword.Full or SqlKeyword.Cross)
        {
            next = SkipKeyword(FindNext(next), SqlKeyword.Outer);
        }

        if (GetKeyword(next) is SqlKeyword.Hash or SqlKeyword.Loop or SqlKeyword.Merge or SqlKeyword.Remote)
        {
            next = FindNext(next);
        }

        return GetKeyword(next) == SqlKeyword.Join ? next + 1 : index;
    }

    private readonly bool IsClause(int index, int next) => !IsName(index) && (IsBind(index + 1) || IsOperand(next));

    private readonly bool IsName(int index) => OperandPosition.IsName(tokens[start..index], tokens[index].Keyword);

    private readonly bool IsBind(int index) =>
        (index < tokens.Length) && (tokens[index].Kind == SqlTokenKind.BlockComment) && (tokens[index].Directive == DirectiveKind.None);

    private readonly bool IsOperand(int index) => (index < tokens.Length) && tokens[index].Kind switch
    {
        SqlTokenKind.Comma => false,
        SqlTokenKind.Operator => (tokens[index].Range.Length == 1) && (nesting.Source[tokens[index].Range.Offset] is '*' or '+' or '-' or '~'),
        SqlTokenKind.Word => !NameFollowers.Contains(tokens[index].Keyword),
        _ => true
    };

    private readonly int FindNext(int index) => SqlTokens.FindNext(nesting, tokens, index);

    private readonly SqlKeyword GetKeyword(int index) => SqlTokens.GetKeyword(tokens, index);

    private readonly SqlKeyword GetPreviousKeyword(int index) => GetKeyword(FindPrevious(index));

    private readonly int FindPrevious(int index)
    {
        var previous = SqlTokens.FindLastCode(tokens[start..index]);
        return previous < 0 ? -1 : start + previous;
    }

    private readonly bool IsParenthesis(int index) => (index < tokens.Length) && (tokens[index].Kind == SqlTokenKind.OpenParenthesis);

    private readonly bool IsQuery(int index) => IsParenthesis(index) && SqlTokens.IsQuery(tokens, index);
}
