namespace BeaverKnife.FormatSql.Core.Syntax;

public readonly ref struct StatementReader
{
    private static readonly KeywordSet CreateModifiers = new(
        SqlKeyword.Or,
        SqlKeyword.Replace,
        SqlKeyword.Alter,
        SqlKeyword.Global,
        SqlKeyword.Local,
        SqlKeyword.Temp,
        SqlKeyword.Temporary,
        SqlKeyword.Unlogged,
        SqlKeyword.Recursive,
        SqlKeyword.Materialized,
        SqlKeyword.Unique,
        SqlKeyword.Clustered,
        SqlKeyword.Nonclustered,
        SqlKeyword.Columnstore,
        SqlKeyword.Fulltext,
        SqlKeyword.Spatial,
        SqlKeyword.Bitmap);

    private readonly SqlNesting nesting;

    private readonly ReadOnlySpan<SqlToken> tokens;

    private readonly List<int> innerStarts;

    private StatementReader(SqlNesting nesting)
    {
        this.nesting = nesting;
        tokens = nesting.Tokens.Span;
        innerStarts = [];
    }

    public static IReadOnlyList<SqlStatement> Read(SqlNesting nesting, CancellationToken cancellationToken)
    {
        var reader = new StatementReader(nesting);
        var statements = new List<SqlStatement>();
        var index = 0;
        while (index < reader.tokens.Length)
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (reader.tokens[index].Kind == SqlTokenKind.Semicolon)
            {
                index++;
                continue;
            }

            var statement = reader.ReadStatement(index);
            statements.Add(statement);
            index = statement.End;
        }

        return statements;
    }

    private SqlStatement ReadStatement(int start)
    {
        if (tokens[start].Kind == SqlTokenKind.ToolLine)
        {
            return new SqlStatement(SqlStatementKind.ToolLine, start, start, start + 1);
        }

        var first = SqlTokens.FindCode(tokens, start);
        if ((first == tokens.Length) || (tokens[first].Kind is SqlTokenKind.Semicolon or SqlTokenKind.ToolLine))
        {
            return new SqlStatement(SqlStatementKind.Other, start, first, first);
        }

        var kind = SqlStatementKind.Other;
        int end;
        innerStarts.Clear();
        switch (tokens[first].Keyword)
        {
            case SqlKeyword.Create or SqlKeyword.Alter when FindObject(first) is { } target:
                if (IsProcedure(target))
                {
                    end = FindProcedureEnd(first, tokens[target].Keyword == SqlKeyword.Trigger);
                    break;
                }

                kind = GetCreateKind(first, target);
                end = kind == SqlStatementKind.Other ? FindOtherEnd(first) : FindEnd(first);
                if (end <= target)
                {
                    kind = SqlStatementKind.Other;
                    end = FindOtherEnd(first);
                }

                break;
            default:
                if (IsDml(first))
                {
                    kind = SqlStatementKind.Dml;
                    end = FindEnd(first);
                }
                else
                {
                    end = IsShort(first) ? FindShortEnd(first) : FindOtherEnd(first);
                }

                break;
        }

        return new SqlStatement(kind, start, FindBody(start, first), end) { InnerStarts = innerStarts.Count == 0 ? [] : innerStarts.ToArray() };
    }

    private int FindBody(int start, int first)
    {
        var isBehindSeparator = (start > 0) && (tokens[start - 1].Kind == SqlTokenKind.Semicolon);
        for (var i = start; i < first; i++)
        {
            isBehindSeparator &= tokens[i].LineBreaks == 0;
            if ((tokens[i].Directive != DirectiveKind.None) && (!isBehindSeparator || (tokens[i].Directive != DirectiveKind.Close)))
            {
                return i;
            }
        }

        return first;
    }

    private int? FindObject(int first)
    {
        for (var i = first + 1; i < tokens.Length; i++)
        {
            switch (tokens[i].Keyword)
            {
                case SqlKeyword.Table or SqlKeyword.View or SqlKeyword.Index or SqlKeyword.Type:
                case SqlKeyword.Proc or SqlKeyword.Procedure or SqlKeyword.Function or SqlKeyword.Trigger or SqlKeyword.Package:
                    return i;
                case SqlKeyword.As:
                    return null;
                default:
                    if (tokens[i].Kind is SqlTokenKind.Semicolon or SqlTokenKind.ToolLine or SqlTokenKind.OpenParenthesis)
                    {
                        return null;
                    }

                    break;
            }
        }

        return null;
    }

    private bool IsProcedure(int target) => tokens[target].Keyword switch
    {
        SqlKeyword.Proc or SqlKeyword.Procedure or SqlKeyword.Function or SqlKeyword.Trigger or SqlKeyword.Package => true,
        SqlKeyword.Type => SqlTokens.GetKeyword(tokens, SqlTokens.FindCode(tokens, target + 1)) == SqlKeyword.Body,
        _ => false
    };

    private SqlStatementKind GetCreateKind(int first, int target)
    {
        if (tokens[first].Keyword != SqlKeyword.Create)
        {
            return SqlStatementKind.Other;
        }

        for (var i = first + 1; i < target; i++)
        {
            if (!tokens[i].IsComment && !CreateModifiers.Contains(tokens[i].Keyword))
            {
                return SqlStatementKind.Other;
            }
        }

        return tokens[target].Keyword switch
        {
            SqlKeyword.Table => SqlStatementKind.CreateTable,
            SqlKeyword.View => SqlStatementKind.CreateView,
            SqlKeyword.Index => SqlStatementKind.CreateIndex,
            _ => SqlStatementKind.Other
        };
    }

    private bool IsDml(int first)
    {
        if (tokens[first].Kind == SqlTokenKind.OpenParenthesis)
        {
            return SqlTokens.IsQuery(tokens, first);
        }

        return tokens[first].Keyword switch
        {
            SqlKeyword.Select or SqlKeyword.Delete or SqlKeyword.Merge or SqlKeyword.Values or SqlKeyword.With => true,
            SqlKeyword.Insert => !HasTables(first),
            SqlKeyword.Update => SqlTokens.GetKeyword(tokens, SqlTokens.FindCode(tokens, first + 1)) != SqlKeyword.Statistics,
            _ => false
        };
    }

    private bool HasTables(int insert)
    {
        var next = SqlTokens.FindCode(tokens, insert + 1);
        return (SqlTokens.GetKeyword(tokens, next) is SqlKeyword.All or SqlKeyword.First) &&
            (SqlTokens.GetKeyword(tokens, SqlTokens.FindCode(tokens, next + 1)) is SqlKeyword.Into or SqlKeyword.When);
    }

    private int FindProcedureEnd(int first, bool isTrigger)
    {
        var index = first;
        while (index < tokens.Length)
        {
            var token = tokens[index];
            if ((token.Kind is SqlTokenKind.Semicolon or SqlTokenKind.ToolLine) || ((token.Keyword == SqlKeyword.Begin) && (nesting.GetBlockEnd(index) is not null)))
            {
                return FindOtherEnd(index);
            }

            if (IsBodyStart(index, isTrigger))
            {
                var body = SqlTokens.FindCode(tokens, index + 1);
                return (body < tokens.Length) && (tokens[body].Kind == SqlTokenKind.StringLiteral) ? FindOtherEnd(body) : FindBatchEnd(body);
            }

            index = nesting.GetNext(index);
        }

        return tokens.Length;
    }

    private bool IsBodyStart(int index, bool isTrigger) => tokens[index].Keyword switch
    {
        SqlKeyword.As => !isTrigger || (SqlTokens.GetKeyword(tokens, SqlTokens.FindLastCode(tokens[..index])) != SqlKeyword.Table),
        SqlKeyword.Is => !isTrigger,
        _ => false
    };

    private int FindBatchEnd(int start)
    {
        var index = start;
        while ((index < tokens.Length) && !ToolLineReader.IsBatchEnd(nesting.Source, tokens[index]))
        {
            index++;
        }

        return index;
    }

    private int FindOtherEnd(int start)
    {
        var index = start;
        while (index < tokens.Length)
        {
            var token = tokens[index];
            if (token.Kind is SqlTokenKind.Semicolon or SqlTokenKind.ToolLine)
            {
                return index;
            }

            if (SqlTokens.EndsStatement(nesting.Source, token))
            {
                return index + 1;
            }

            index = (token.Keyword == SqlKeyword.Begin) && (nesting.GetBlockEnd(index) is { } end) ? end + 1 : nesting.GetNext(index);
        }

        return tokens.Length;
    }

    private bool IsShort(int first)
    {
        var next = SqlTokens.FindCode(tokens, first + 1);
        return tokens[first].Keyword switch
        {
            SqlKeyword.Set or SqlKeyword.Use or SqlKeyword.Print or SqlKeyword.Truncate or SqlKeyword.Drop or
            SqlKeyword.Commit or SqlKeyword.Rollback or SqlKeyword.Exec or SqlKeyword.Execute => true,
            SqlKeyword.Begin => SqlTokens.GetKeyword(tokens, next) is SqlKeyword.Tran or SqlKeyword.Transaction,
            SqlKeyword.Declare => (next < tokens.Length) && (tokens[next].Kind == SqlTokenKind.Variable),
            _ => false
        };
    }

    private int FindShortEnd(int first)
    {
        var previous = first;
        var index = nesting.GetNext(first);
        while (index < tokens.Length)
        {
            var token = tokens[index];
            if (token.Kind is SqlTokenKind.Semicolon or SqlTokenKind.ToolLine)
            {
                return index;
            }

            if (SqlTokens.EndsStatement(nesting.Source, token))
            {
                return index + 1;
            }

            if (!token.IsComment)
            {
                if (IsStatementWord(index) && IsNextStart(previous, index))
                {
                    return FindNextStart(first, previous + 1, index);
                }

                previous = nesting.GetNext(index) - 1;
            }

            index = nesting.GetNext(index);
        }

        return tokens.Length;
    }

    private bool IsNextStart(int previous, int index) =>
        SqlTokens.HasLineBreak(tokens[(previous + 1)..(index + 1)]) &&
        !OperandPosition.IsExpected(tokens[..index]) &&
        (tokens[previous].Keyword != SqlKeyword.For);

    private int FindEnd(int first)
    {
        var verb = tokens[first].Keyword;
        var isComplete = false;
        var previous = first;
        var index = first;
        while (index < tokens.Length)
        {
            var token = tokens[index];
            if (token.Kind is SqlTokenKind.Semicolon or SqlTokenKind.ToolLine)
            {
                return index;
            }

            if (SqlTokens.EndsStatement(nesting.Source, token))
            {
                return index + 1;
            }

            if (!token.IsComment)
            {
                if ((index > first) && IsStatementWord(index) && !IsExpected(verb, isComplete, previous, index))
                {
                    if (SqlTokens.HasLineBreak(tokens[(previous + 1)..(index + 1)]))
                    {
                        return FindNextStart(first, previous + 1, index);
                    }

                    innerStarts.Add(index);
                }

                (verb, isComplete) = Advance(verb, isComplete, previous, index);
                previous = nesting.GetNext(index) - 1;
            }

            index = nesting.GetNext(index);
        }

        return tokens.Length;
    }

    private bool IsStatementWord(int index) => tokens[index].Keyword switch
    {
        SqlKeyword.Select or SqlKeyword.Insert or SqlKeyword.Update or SqlKeyword.Delete or SqlKeyword.Merge or
        SqlKeyword.Create or SqlKeyword.Alter or SqlKeyword.Drop or SqlKeyword.Truncate or
        SqlKeyword.Grant or SqlKeyword.Revoke or SqlKeyword.Deny or
        SqlKeyword.Declare or SqlKeyword.Set or SqlKeyword.Exec or SqlKeyword.Execute or
        SqlKeyword.If or SqlKeyword.While or SqlKeyword.Begin or SqlKeyword.Return or
        SqlKeyword.Print or SqlKeyword.RaisError or SqlKeyword.Throw or
        SqlKeyword.Commit or SqlKeyword.Rollback => true,
        SqlKeyword.Use => SqlTokens.GetKeyword(tokens, SqlTokens.FindCode(tokens, index + 1)) is not (SqlKeyword.Index or SqlKeyword.Key),
        _ => false
    };

    private bool IsExpected(SqlKeyword verb, bool isComplete, int previous, int index)
    {
        var keyword = tokens[index].Keyword;
        return IsContinued(tokens[previous].Keyword, keyword) || OperandPosition.IsExpected(tokens[..index]) || verb switch
        {
            SqlKeyword.Create => IsDefinitionWord(tokens[previous].Keyword, keyword),
            SqlKeyword.With => keyword is SqlKeyword.Select or SqlKeyword.Insert or SqlKeyword.Update or SqlKeyword.Delete or SqlKeyword.Merge,
            SqlKeyword.Insert => !isComplete && (keyword is SqlKeyword.Select or SqlKeyword.Exec or SqlKeyword.Execute or SqlKeyword.Set),
            SqlKeyword.Update => (keyword == SqlKeyword.Set) && (!isComplete || SqlTokens.HasDirective(tokens[(previous + 1)..index])),
            SqlKeyword.Merge => (keyword == SqlKeyword.Delete) && (SqlTokens.GetKeyword(tokens, SqlTokens.FindCode(tokens, index + 1)) == SqlKeyword.Where),
            _ => false
        };
    }

    private static bool IsContinued(SqlKeyword previous, SqlKeyword keyword) => previous switch
    {
        SqlKeyword.Union or SqlKeyword.Except or SqlKeyword.Intersect or SqlKeyword.Minus or SqlKeyword.All => true,
        SqlKeyword.On or SqlKeyword.Xor or SqlKeyword.Div or SqlKeyword.Mod or SqlKeyword.Regexp or SqlKeyword.Rlike or SqlKeyword.Ilike => true,
        SqlKeyword.Do or SqlKeyword.For or SqlKeyword.Key => keyword == SqlKeyword.Update,
        SqlKeyword.Update => keyword == SqlKeyword.Set,
        _ => false
    };

    private static bool IsDefinitionWord(SqlKeyword previous, SqlKeyword keyword) => keyword switch
    {
        SqlKeyword.If => previous is SqlKeyword.Table or SqlKeyword.View or SqlKeyword.Index or SqlKeyword.Concurrently,
        SqlKeyword.Delete or SqlKeyword.Drop => previous == SqlKeyword.Commit,
        _ => false
    };

    private int FindNextStart(int first, int start, int end)
    {
        var (branchEnd, open) = SqlTokens.HasDirective(tokens[start..end]) ? ReadBranches(first, start, end) : (start, null);
        for (var i = branchEnd; i <= end; i++)
        {
            if ((tokens[i].LineBreaks > 0) || (i == open))
            {
                return i;
            }
        }

        return branchEnd;
    }

    private (int BranchEnd, int? Open) ReadBranches(int first, int start, int end)
    {
        var branchEnd = start;
        var outerCount = 0;
        var innerCount = 0;
        int? open = null;
        for (var i = first; i < end; i++)
        {
            switch (tokens[i].Directive)
            {
                case DirectiveKind.Open when i < start:
                    outerCount++;
                    break;
                case DirectiveKind.Open:
                    open ??= i;
                    innerCount++;
                    break;
                case DirectiveKind.Close when innerCount > 0:
                    innerCount--;
                    open = innerCount > 0 ? open : null;
                    break;
                case DirectiveKind.Middle or DirectiveKind.Close when (innerCount == 0) && (outerCount > 0):
                    branchEnd = Math.Max(start, i + 1);
                    outerCount -= tokens[i].Directive == DirectiveKind.Close ? 1 : 0;
                    break;
            }
        }

        return (branchEnd, open);
    }

    private (SqlKeyword Verb, bool IsComplete) Advance(SqlKeyword verb, bool isComplete, int previous, int index)
    {
        var keyword = tokens[index].Keyword;
        switch (verb)
        {
            case SqlKeyword.With when keyword is SqlKeyword.Select or SqlKeyword.Insert or SqlKeyword.Update or SqlKeyword.Delete or SqlKeyword.Merge or SqlKeyword.Values:
                return (keyword, false);
            case SqlKeyword.Create when (keyword == SqlKeyword.With) && (tokens[previous].Keyword == SqlKeyword.As):
            case SqlKeyword.Insert when (keyword == SqlKeyword.With) && !isComplete && !IsBeforeParenthesis(index):
                return (SqlKeyword.With, false);
            case SqlKeyword.Insert when keyword is SqlKeyword.Select or SqlKeyword.Values or SqlKeyword.Exec or SqlKeyword.Execute or SqlKeyword.Set:
            case SqlKeyword.Insert when (tokens[index].Kind == SqlTokenKind.OpenParenthesis) && SqlTokens.IsQuery(tokens, index):
            case SqlKeyword.Update when keyword == SqlKeyword.Set:
                return (verb, true);
            default:
                return (verb, isComplete);
        }
    }

    private bool IsBeforeParenthesis(int index)
    {
        var next = SqlTokens.FindCode(tokens, index + 1);
        return (next < tokens.Length) && (tokens[next].Kind == SqlTokenKind.OpenParenthesis);
    }
}
