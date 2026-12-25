namespace BeaverKnife.FormatSql.Core.Syntax;

public readonly ref partial struct TokenRoleReader
{
    private static readonly KeywordSet TypeOptions = new(
        SqlKeyword.AutoIncrementOption,
        SqlKeyword.Character,
        SqlKeyword.Charset,
        SqlKeyword.Collate,
        SqlKeyword.ColumnFormat,
        SqlKeyword.ColumnSet,
        SqlKeyword.Compression,
        SqlKeyword.Encrypted,
        SqlKeyword.FileStream,
        SqlKeyword.Identity,
        SqlKeyword.Invisible,
        SqlKeyword.Masked,
        SqlKeyword.RowGuidCol,
        SqlKeyword.Sparse,
        SqlKeyword.Srid,
        SqlKeyword.Storage,
        SqlKeyword.Visible);

    private void ReadDefinition(SqlDefinition definition)
    {
        var index = definition.Start;
        while (index <= definition.Target)
        {
            roles[index] = SqlTokenRoles.Keyword;
            index = FindNext(index);
        }

        var end = definition.Query ?? tokens.Length;
        var tail = definition.List ?? FindFilter(index, end);
        ReadPhrases(ReadPhrase(DefinitionPhrases.Name, index), tail, DefinitionPhrases.Definition, true, false);
        if (definition.List is { } list)
        {
            ReadColumns(list);
            ReadPhrases(nesting.GetNext(list), end, DefinitionPhrases.Definition, false, false);
        }
        else
        {
            ReadPhrases(tail, end, DefinitionPhrases.Filter, false, false);
        }
    }

    private int FindFilter(int start, int end)
    {
        var index = start;
        while ((index < end) && (tokens[index].Keyword != SqlKeyword.Where))
        {
            index = FindNext(index);
        }

        return index;
    }

    private int ReadPhrase(KeywordPhrases phrases, int start) => FindPhrase(phrases, start, 0, tokens.Length) is { } phrase ? ReadPhrase(phrase, start) : start;

    private int ReadPhrase(KeywordPhrase phrase, int start)
    {
        var index = start;
        for (var i = 0; i < phrase.Words.Length; i++)
        {
            roles[index] = SqlTokenRoles.Keyword;
            index = FindNext(index);
        }

        return index;
    }

    private int ReadPhrases(int start, int end, KeywordPhrases phrases, bool isName, bool isType)
    {
        var isOperand = isName;
        var index = SqlTokens.FindCode(tokens, start);
        while (index < end)
        {
            var phrase = !isOperand || IsReserved(tokens[index].Keyword) ? FindPhrase(phrases, index, start, end) : null;
            if (isType && (phrase is not null) && ((index == start) || !TypeOptions.Contains(tokens[index].Keyword)))
            {
                break;
            }

            phrase ??= phrases == DefinitionPhrases.Definition ? null : FindPhrase(QueryPhrases.Expression, index, start, end);
            var next = phrase is null ? FindNext(index) : ReadPhrase(phrase, index);
            if (phrase is null)
            {
                ReadToken(index, phrases, isOperand);
            }

            if (((phrases == DefinitionPhrases.Definition) || (phrases == DefinitionPhrases.Filter)) && IsJoinedWord(index))
            {
                roles[index] |= SqlTokenRoles.Separate;
            }

            isOperand = phrase is null ? tokens[index].Kind == SqlTokenKind.Operator : phrase.Follower == PhraseFollower.Operand;
            index = next;
        }

        return index;
    }

    private void ReadToken(int index, KeywordPhrases phrases, bool isOperand)
    {
        var keyword = tokens[index].Keyword;
        if (IsParenthesis(index))
        {
            ReadGroup(index);
        }
        else if (keyword == SqlKeyword.Case)
        {
            ReadRange(index, nesting.GetNext(index), default, QueryPhrases.Expression);
        }
        else if (IsReserved(keyword) || (!isOperand && ((keyword != SqlKeyword.For) || (phrases != DefinitionPhrases.Definition)) && IsKeyword(index, default, QueryPhrases.Expression)))
        {
            roles[index] = SqlTokenRoles.Keyword;
        }
    }

    private void ReadGroup(int open)
    {
        var previous = FindPrevious(open);
        if ((queries.Find(open) is not null) || IsMarked(previous, SqlKeyword.Over))
        {
            ReadParenthesis(open, default, QueryPhrases.Frame);
            return;
        }

        var first = SqlTokens.FindCode(tokens, open + 1);
        var end = nesting.GetNext(open) - 1;
        if (IsMarked(previous, SqlKeyword.Identity))
        {
            roles[open] = SqlTokenRoles.TypeSize;
            ReadPhrases(first, end, DefinitionPhrases.Identity, false, false);
        }
        else
        {
            ReadPhrases(first, end, GetPhrases(previous, first), false, false);
        }

        if (IsMarked(previous, SqlKeyword.With))
        {
            ReadSwitches(first, end);
        }
    }

    private KeywordPhrases GetPhrases(int previous, int first)
    {
        if (IsPartition(previous, first))
        {
            return DefinitionPhrases.Definition;
        }

        return IsMarked(previous, SqlKeyword.Than) || IsMarked(previous, SqlKeyword.From) || IsMarked(previous, SqlKeyword.To) ? DefinitionPhrases.Bound : DefinitionPhrases.Group;
    }

    private bool IsPartition(int previous, int first) =>
        ((tokens[previous].Kind is SqlTokenKind.CloseParenthesis or SqlTokenKind.Number) || (tokens[previous].Keyword == SqlKeyword.Local) || IsMarked(previous, SqlKeyword.MaxValue)) &&
        (GetKeyword(first) is SqlKeyword.Partition or SqlKeyword.Subpartition) && IsName(FindNext(first));

    private void ReadSwitches(int start, int end)
    {
        for (var i = start; i < end; i = nesting.GetNext(i))
        {
            if ((tokens[i].Keyword == SqlKeyword.Off) && (tokens[FindPrevious(i)].Kind == SqlTokenKind.Operator))
            {
                roles[i] = SqlTokenRoles.Keyword;
            }
        }
    }

    private bool IsJoinedWord(int index) =>
        (tokens[index].Kind == SqlTokenKind.Word) &&
        (tokens[index - 1].Kind is SqlTokenKind.CloseParenthesis or SqlTokenKind.Name or SqlTokenKind.StringLiteral);

    private void ReadColumns(int open)
    {
        roles[open] = SqlTokenRoles.ColumnList;
        var close = nesting.GetNext(open) - 1;
        var start = open + 1;
        for (var i = start; i <= close; i = nesting.GetNext(i))
        {
            if ((i == close) || (tokens[i].Kind == SqlTokenKind.Comma))
            {
                ReadItem(SqlTokens.FindCode(tokens, start), i);
                start = i + 1;
            }
        }
    }

    private void ReadItem(int start, int end)
    {
        if (IsConstraint(start, end))
        {
            var index = ReadPhrase(DefinitionPhrases.Constraint, start);
            ReadPhrases((index > start) && !IsParenthesis(index) ? FindNext(index) : index, end, DefinitionPhrases.Definition, false, false);
        }
        else
        {
            var index = tokens[start].Kind is SqlTokenKind.Word or SqlTokenKind.Name ? SqlTokens.SkipSampleValues(nesting, tokens, FindNext(start)) : start;
            if ((index > start) && !IsParenthesis(index))
            {
                ReadColumn(start, index, end);
            }
            else
            {
                ReadPhrases(index, end, DefinitionPhrases.Definition, false, false);
            }
        }
    }

    private bool IsConstraint(int start, int end)
    {
        var next = FindNext(start);
        return GetKeyword(start) switch
        {
            SqlKeyword.Constraint or SqlKeyword.Unique or SqlKeyword.Like => next < end,
            SqlKeyword.Primary or SqlKeyword.Foreign => GetKeyword(next) == SqlKeyword.Key,
            SqlKeyword.Check => IsParenthesis(next) || (GetKeyword(next) == SqlKeyword.Not),
            SqlKeyword.Exclude => IsParenthesis(next) || (GetKeyword(next) == SqlKeyword.Using),
            SqlKeyword.Period => GetKeyword(next) == SqlKeyword.For,
            SqlKeyword.Not => GetKeyword(next) == SqlKeyword.Null,
            SqlKeyword.Index or SqlKeyword.Key => IsIndex(next, end),
            SqlKeyword.Fulltext or SqlKeyword.Spatial => IsIndex(GetKeyword(next) is SqlKeyword.Index or SqlKeyword.Key ? FindNext(next) : next, end),
            _ => false
        };
    }

    private bool IsIndex(int start, int end)
    {
        var index = IsName(start) ? FindNext(start) : start;
        while ((index < end) && (tokens[index].Keyword is SqlKeyword.Unique or SqlKeyword.Clustered or SqlKeyword.Nonclustered or SqlKeyword.Hash or SqlKeyword.Columnstore or SqlKeyword.Using))
        {
            index = tokens[index].Keyword == SqlKeyword.Using ? FindNext(FindNext(index)) : FindNext(index);
        }

        if (tokens[FindPrevious(index)].Keyword == SqlKeyword.Columnstore)
        {
            return true;
        }

        var first = (index < end) && IsParenthesis(index) ? SqlTokens.FindCode(tokens, index + 1) : end;
        return IsParenthesis(first) || (IsName(first) && (tokens[first].Keyword != SqlKeyword.Max));
    }

    private void ReadColumn(int name, int type, int end)
    {
        var option = ReadPhrases(type, end, DefinitionPhrases.Definition, false, true);
        ReadPhrases(option, end, DefinitionPhrases.Definition, false, false);
        roles[name] = SqlTokenRoles.ColumnName;
        if (type < option)
        {
            roles[type] |= SqlTokenRoles.ColumnType | SqlTokenRoles.Separate;
            ReadSizes(type, option);
        }
        else if (GetKeyword(option) == SqlKeyword.As)
        {
            roles[option] |= SqlTokenRoles.ComputedColumn | SqlTokenRoles.Separate;
            return;
        }

        var last = GetKeyword(option) == SqlKeyword.Not ? FindNext(option) : option;
        if (GetKeyword(last) == SqlKeyword.Null)
        {
            roles[option] |= SqlTokenRoles.Nullability | SqlTokenRoles.Separate;
            option = FindNext(last);
        }

        if (option < end)
        {
            roles[option] |= SqlTokenRoles.ColumnOptions | SqlTokenRoles.Separate;
        }
    }

    private void ReadSizes(int start, int end)
    {
        for (var i = start; i < end; i = FindNext(i))
        {
            if (IsParenthesis(i) && !HasText(i))
            {
                roles[i] = SqlTokenRoles.TypeSize;
            }
        }
    }

    private bool HasText(int open)
    {
        for (var i = open + 1; tokens[i].Kind != SqlTokenKind.CloseParenthesis; i = nesting.GetNext(i))
        {
            if (tokens[i].Kind == SqlTokenKind.StringLiteral)
            {
                return true;
            }
        }

        return false;
    }
}
