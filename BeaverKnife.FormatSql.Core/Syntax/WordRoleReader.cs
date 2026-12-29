namespace BeaverKnife.FormatSql.Core.Syntax;

internal ref struct WordRoleReader
{
    private static readonly KeywordSet NameKeywords = new(
        SqlKeyword.Columns,
        SqlKeyword.Exists,
        SqlKeyword.For,
        SqlKeyword.Fulltext,
        SqlKeyword.Hash,
        SqlKeyword.Include,
        SqlKeyword.Index,
        SqlKeyword.Inherits,
        SqlKeyword.Key,
        SqlKeyword.List,
        SqlKeyword.On,
        SqlKeyword.Only,
        SqlKeyword.Partition,
        SqlKeyword.Range,
        SqlKeyword.References,
        SqlKeyword.Spatial,
        SqlKeyword.Table,
        SqlKeyword.Unique,
        SqlKeyword.Using,
        SqlKeyword.View);

    private readonly SqlNesting nesting;

    private readonly SqlQueries queries;

    private readonly KeywordLists keywordLists;

    private readonly Stack<(WordPosition Previous, WordPosition Name)> branches;

    private readonly ReadOnlySpan<SqlToken> tokens;

    private readonly Span<SqlTokenRoles> roles;

    private readonly int definitionEnd;

    private readonly WordGroup group;

    private ReadOnlySpan<SqlClause> clauses;

    private WordPosition previous;

    private WordPosition name;

    private int typeStart = -1;

    private int typeEnd;

    private WordRoleReader(SqlNesting nesting, SqlQueries queries, KeywordLists keywordLists, Span<SqlTokenRoles> roles)
    {
        this.nesting = nesting;
        this.queries = queries;
        this.keywordLists = keywordLists;
        this.roles = roles;
        branches = new Stack<(WordPosition Previous, WordPosition Name)>();
        tokens = nesting.Tokens.Span[..queries.Statement.End];
        clauses = queries.GetClauses(queries.Statement);
        definitionEnd = queries.Definition is { } definition ? definition.Query ?? tokens.Length : 0;
        previous = new WordPosition(-1, WordPlace.Value);
    }

    private WordRoleReader(WordRoleReader parent, int open)
    {
        this = parent;
        tokens = parent.tokens[..(nesting.GetNext(open) - 1)];
        clauses = queries.Find(open) is { } query ? queries.GetClauses(query) : default;
        group = parent.GetGroup(open);
        previous = new WordPosition(open, parent.previous.Place == WordPlace.Table ? WordPlace.Table : WordPlace.Value);
        typeStart = -1;
        typeEnd = 0;
    }

    public static void Read(SqlNesting nesting, SqlQueries queries, KeywordLists keywordLists, Span<SqlTokenRoles> roles) =>
        new WordRoleReader(nesting, queries, keywordLists, roles).Read(queries.Statement.Start);

    private void Read(int start)
    {
        ReadGroupType(start);
        var index = start;
        while (index < tokens.Length)
        {
            if (tokens[index].IsComment)
            {
                ReadDirective(tokens[index].Directive);
                index++;
            }
            else
            {
                index = ReadToken(index);
            }
        }
    }

    private void ReadGroupType(int start)
    {
        switch (group)
        {
            case WordGroup.DataType:
                typeEnd = tokens.Length;
                break;
            case WordGroup.Cast:
                typeStart = FindAs(start);
                break;
            case WordGroup.Convert:
                ReadConvert(SqlTokens.FindCode(tokens, start), SqlTokens.FindComma(nesting, tokens, start));
                break;
        }
    }

    private readonly int FindAs(int start)
    {
        var index = SqlTokens.FindCode(tokens, start);
        while ((index < tokens.Length) && !IsMarked(index, SqlKeyword.As))
        {
            index = FindNext(index);
        }

        return index;
    }

    private void ReadConvert(int first, int comma)
    {
        var second = FindNext(comma);
        if (second == tokens.Length)
        {
            return;
        }

        if (IsDataType(first) && (SkipType(first) == comma))
        {
            typeEnd = comma;
        }
        else if (IsDataType(second) && (SqlTokens.FindComma(nesting, tokens, second) == tokens.Length))
        {
            typeStart = comma;
        }
    }

    private void ReadDirective(DirectiveKind directive)
    {
        switch (directive)
        {
            case DirectiveKind.Open:
                branches.Push((previous, name));
                break;
            case DirectiveKind.Middle when branches.TryPeek(out var start):
                (previous, name) = start;
                break;
            case DirectiveKind.Close:
                branches.TryPop(out _);
                break;
        }
    }

    private int ReadToken(int index)
    {
        while ((clauses.Length > 1) && (clauses[1].Start <= index))
        {
            clauses = clauses[1..];
        }

        if (!IsInName(index))
        {
            name = previous with { Index = index };
        }

        if (roles[index].HasFlag(SqlTokenRoles.ColumnType))
        {
            typeEnd = FindTypeEnd(index, SqlTokenRoles.Nullability | SqlTokenRoles.ColumnOptions | SqlTokenRoles.Keyword);
        }
        else if (index == typeStart)
        {
            typeEnd = FindTypeEnd(index, SqlTokenRoles.Keyword);
        }

        var next = index + 1;
        switch (tokens[index].Kind)
        {
            case SqlTokenKind.Word:
                ReadWord(index);
                break;
            case SqlTokenKind.Name when nesting.Source[tokens[index].Range.Offset] == '#':
                roles[index] |= GetRole(index);
                break;
            case SqlTokenKind.Operator when IsCast(index):
                typeEnd = Math.Max(typeEnd, SkipCastType(FindNext(index)));
                break;
            case SqlTokenKind.OpenParenthesis:
                next = nesting.GetNext(index);
                roles[index] |= IsArgumentList(index) ? SqlTokenRoles.ArgumentList : SqlTokenRoles.None;
                new WordRoleReader(this, index).Read(index + 1);
                break;
        }

        previous = new WordPosition(next - 1, GetFollower(index));
        return next;
    }

    private readonly bool IsInName(int index) =>
        IsPeriod(index) ||
        IsPeriod(previous.Index) ||
        (IsParenthesis(index) && ((GetKind(previous.Index) == SqlTokenKind.Name) || IsPlainWord(previous.Index)));

    private readonly int FindTypeEnd(int start, SqlTokenRoles end)
    {
        var index = FindNext(start);
        while ((index < tokens.Length) && (tokens[index].Kind != SqlTokenKind.Comma) && ((roles[index] & end) == SqlTokenRoles.None))
        {
            index = FindNext(index);
        }

        return index;
    }

    private void ReadWord(int index)
    {
        if (IsTypedLiteral(index))
        {
            typeEnd = Math.Max(typeEnd, SkipType(index));
        }

        roles[index] |= GetRole(index);
    }

    private readonly bool IsTypedLiteral(int index)
    {
        if ((name != new WordPosition(index, WordPlace.Value)) || !SqlWords.IsLiteralType(GetText(index)))
        {
            return false;
        }

        var next = FindNext(index);
        return (!IsParenthesis(next) || IsLength(next)) && (GetKind(SkipType(index)) == SqlTokenKind.StringLiteral);
    }

    private readonly SqlTokenRoles GetRole(int index)
    {
        var token = tokens[index];
        if (roles[index].HasFlag(SqlTokenRoles.Keyword))
        {
            return keywordLists.IsIgnored(GetText(index)) ? SqlTokenRoles.Identifier : SqlTokenRoles.None;
        }

        if (IsConversion(token.Range) || SqlTokens.IsContinuedValue(tokens, index))
        {
            return SqlTokenRoles.None;
        }

        var next = FindNext(index);
        var isQualified = IsPeriod(previous.Index) || IsPeriod(next);
        if (!isQualified && keywordLists.IsExtra(GetText(index)))
        {
            return SqlTokenRoles.ExtraKeyword;
        }

        if (token.IsSampleValue || (group == WordGroup.Fixed))
        {
            return SqlTokenRoles.None;
        }

        if (isQualified)
        {
            return IsFixedName(next) ? SqlTokenRoles.None : SqlTokenRoles.Identifier;
        }

        if (roles[index].HasFlag(SqlTokenRoles.ColumnName))
        {
            return SqlTokenRoles.Identifier;
        }

        if (index < typeEnd)
        {
            return IsBehindCharacterSet() ? SqlTokenRoles.Identifier : SqlTokenRoles.DataType;
        }

        if (IsCast(previous.Index))
        {
            return SqlTokenRoles.None;
        }

        return IsFunction(index, next) ? SqlTokenRoles.Function : SqlTokenRoles.Identifier;
    }

    private readonly bool IsConversion(TextRange range) => (range.Length == 1) && (range.Offset > 0) && (nesting.Source[range.Offset - 1] == '%');

    private readonly bool IsFixedName(int next) =>
        (tokens[name.Index].Kind == SqlTokenKind.Variable) ||
        (IsParenthesis(next) && !IsNameList(next) && (name.Place != WordPlace.Name) && (group != WordGroup.Names));

    private readonly bool IsBehindCharacterSet() => SqlTokens.GetKeyword(tokens, previous.Index) is SqlKeyword.Set or SqlKeyword.Charset or SqlKeyword.Collate;

    private readonly bool IsFunction(int index, int next)
    {
        if ((name.Place == WordPlace.Name) || (group == WordGroup.Names) || (tokens[index].Kind != SqlTokenKind.Word))
        {
            return false;
        }

        return IsParenthesis(next)
            ? !IsNameList(next) && !(IsIndexColumn() && IsLength(next))
            : (name.Place == WordPlace.Value) && !IsIndexColumn() && SqlWords.IsFunction(GetText(index));
    }

    private readonly bool IsArgumentList(int open)
    {
        if ((name.Index == open) || (name.Place == WordPlace.Name) || (group == WordGroup.Names) || (open < typeEnd))
        {
            return false;
        }

        return !IsNameList(open) && !((group == WordGroup.IndexColumns) && IsLength(open));
    }

    private readonly bool IsNameList(int open) => (roles[open] & (SqlTokenRoles.ColumnList | SqlTokenRoles.HintList)) != SqlTokenRoles.None;

    private readonly bool IsIndexColumn() =>
        (group == WordGroup.IndexColumns) && (tokens[previous.Index].Kind is SqlTokenKind.OpenParenthesis or SqlTokenKind.Comma);

    private readonly WordGroup GetGroup(int open)
    {
        if ((queries.Find(open) is not null) || (open == queries.Definition?.List))
        {
            return WordGroup.None;
        }

        if (group is WordGroup.Names or WordGroup.Fixed)
        {
            return group;
        }

        if (open < typeEnd)
        {
            return WordGroup.DataType;
        }

        if (IsMarked(previous.Index, SqlKeyword.XmlNamespaces))
        {
            return WordGroup.Fixed;
        }

        if (IsNameList(open) || IsOption(previous.Index))
        {
            return WordGroup.Names;
        }

        if (IsPlainWord(previous.Index) && (SqlWords.GetGroup(GetText(previous.Index)) is not WordGroup.None and var found))
        {
            return found;
        }

        return (open < definitionEnd) && (name.Place == WordPlace.Name) ? WordGroup.IndexColumns : WordGroup.None;
    }

    private readonly bool IsOption(int index) => IsMarked(index, SqlKeyword.With) && !IsMarked(SqlTokens.FindLastCode(tokens[..index]), SqlKeyword.Start);

    private readonly WordPlace GetFollower(int index) => tokens[index].Kind switch
    {
        SqlTokenKind.Operator => WordPlace.Value,
        SqlTokenKind.Comma => GetClausePlace(),
        SqlTokenKind.Word when roles[index].HasFlag(SqlTokenRoles.Keyword) => GetKeywordFollower(index),
        SqlTokenKind.Word when roles[index].HasFlag(SqlTokenRoles.ExtraKeyword) || SqlWords.IsInterval(GetText(index)) => WordPlace.Value,
        SqlTokenKind.Word => name.Place == WordPlace.Table ? WordPlace.Name : WordPlace.Word,
        _ => previous.Place == WordPlace.Count ? GetClausePlace() : WordPlace.Name
    };

    private readonly WordPlace GetClausePlace() => !clauses.IsEmpty && IsTableClause(clauses[0]) ? WordPlace.Table : WordPlace.Value;

    private readonly bool IsTableClause(SqlClause clause) =>
        (clause.Kind is SqlClauseKind.With or SqlClauseKind.From or SqlClauseKind.Join or SqlClauseKind.Using or SqlClauseKind.Insert or SqlClauseKind.Merge) ||
        (SqlTokens.GetKeyword(tokens, clause.Start) is SqlKeyword.Update or SqlKeyword.Delete);

    private readonly WordPlace GetKeywordFollower(int index) => tokens[index].Keyword switch
    {
        SqlKeyword.Top => WordPlace.Count,
        SqlKeyword.On when IsMarked(previous.Index, SqlKeyword.Distinct) => WordPlace.Count,
        SqlKeyword.Into or SqlKeyword.End or SqlKeyword.Null or SqlKeyword.Ordinality => WordPlace.Name,
        SqlKeyword.All when IsMarked(previous.Index, SqlKeyword.SystemTime) => WordPlace.Name,
        SqlKeyword.Local when IsMarked(previous.Index, SqlKeyword.At) => WordPlace.Name,
        SqlKeyword.As => index < definitionEnd ? WordPlace.Value : WordPlace.Name,
        var keyword when index < definitionEnd => NameKeywords.Contains(keyword) ? WordPlace.Name : WordPlace.Value,
        SqlKeyword.Only => GetClausePlace(),
        _ when !clauses.IsEmpty && (index < clauses[0].BodyStart) => GetClausePlace(),
        _ => previous.Place == WordPlace.Table ? WordPlace.Table : WordPlace.Value
    };

    private readonly int SkipCastType(int start) =>
        IsPlainWord(start) && (!IsParenthesis(FindNext(start)) || SqlWords.IsDataType(GetText(start))) ? SkipType(start) : start;

    private readonly int SkipType(int start)
    {
        var last = start;
        var index = SkipSize(FindNext(start));
        while (IsPlainWord(index) && SqlWords.IsTypePhrase(GetText(last), GetText(index)))
        {
            last = index;
            index = SkipSize(FindNext(index));
        }

        return index;
    }

    private readonly int SkipSize(int index) => IsParenthesis(index) ? FindNext(index) : index;

    private readonly bool IsLength(int open)
    {
        var first = SqlTokens.FindCode(tokens, open + 1);
        return (GetKind(first) == SqlTokenKind.Number) && (FindNext(first) == nesting.GetNext(open) - 1);
    }

    private readonly bool IsDataType(int index) => IsPlainWord(index) && SqlWords.IsDataType(GetText(index));

    private readonly bool IsPlainWord(int index) => (GetKind(index) == SqlTokenKind.Word) && !roles[index].HasFlag(SqlTokenRoles.Keyword);

    private readonly bool IsMarked(int index, SqlKeyword keyword) => (SqlTokens.GetKeyword(tokens, index) == keyword) && roles[index].HasFlag(SqlTokenRoles.Keyword);

    private readonly bool IsParenthesis(int index) => GetKind(index) == SqlTokenKind.OpenParenthesis;

    private readonly bool IsPeriod(int index) => (GetKind(index) == SqlTokenKind.Operator) && SqlTokens.IsPeriod(nesting.Source, tokens[index]);

    private readonly bool IsCast(int index) => (GetKind(index) == SqlTokenKind.Operator) && (GetText(index) is "::");

    private readonly SqlTokenKind? GetKind(int index) => (uint)index < (uint)tokens.Length ? tokens[index].Kind : null;

    private readonly int FindNext(int index) => SqlTokens.FindNext(nesting, tokens, index);

    private readonly ReadOnlySpan<char> GetText(int index) => nesting.Source.AsSpan(tokens[index].Range.Offset, tokens[index].Range.Length);
}
