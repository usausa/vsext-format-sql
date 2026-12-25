namespace BeaverKnife.FormatSql.Core.Syntax;

public readonly ref partial struct TokenRoleReader
{
    private static readonly KeywordSet LockHints = new(
        SqlKeyword.HoldLock,
        SqlKeyword.NoExpand,
        SqlKeyword.NoLock,
        SqlKeyword.NoWait,
        SqlKeyword.PagLock,
        SqlKeyword.ReadCommitted,
        SqlKeyword.ReadCommittedLock,
        SqlKeyword.ReadPast,
        SqlKeyword.ReadUncommitted,
        SqlKeyword.RepeatableRead,
        SqlKeyword.RowLock,
        SqlKeyword.Serializable,
        SqlKeyword.TabLock,
        SqlKeyword.TabLockX,
        SqlKeyword.UpdLock,
        SqlKeyword.XLock);

    private static readonly KeywordSet TableHints = new(
        SqlKeyword.FastFirstRow,
        SqlKeyword.ForceAnnOnly,
        SqlKeyword.ForceScan,
        SqlKeyword.ForceSeek,
        SqlKeyword.IgnoreConstraints,
        SqlKeyword.IgnoreTriggers,
        SqlKeyword.Index,
        SqlKeyword.KeepDefaults,
        SqlKeyword.KeepIdentity,
        SqlKeyword.Snapshot,
        SqlKeyword.SpatialWindowMaxCells);

    private bool IsHintedTable(int table, int open, SqlClause clause, KeywordPhrases phrases) =>
        ((phrases == QueryPhrases.Table) || (phrases == QueryPhrases.Period)) &&
        (table >= clause.BodyStart) &&
        (clause.Kind != SqlClauseKind.Insert) &&
        (tokens[table].Kind is SqlTokenKind.Word or SqlTokenKind.Name or SqlTokenKind.Variable) &&
        LockHints.Contains(GetKeyword(SqlTokens.FindCode(tokens, open + 1))) &&
        HasOnlyHints(open);

    private bool HasOnlyHints(int open)
    {
        var end = nesting.GetNext(open) - 1;
        var first = SqlTokens.FindCode(tokens, open + 1);
        if (tokens[first].Kind != SqlTokenKind.Word)
        {
            return false;
        }

        var isValue = false;
        for (var i = first; i < end; i = FindNext(i))
        {
            var isAllowed = tokens[i].Kind switch
            {
                SqlTokenKind.Operator => GetText(i) is "=",
                SqlTokenKind.Word => isValue || LockHints.Contains(tokens[i].Keyword) || TableHints.Contains(tokens[i].Keyword),
                _ => true
            };
            if (!isAllowed)
            {
                return false;
            }

            isValue = tokens[i].Kind == SqlTokenKind.Operator;
        }

        return true;
    }

    private void ReadHints(int open, int start)
    {
        roles[open] = SqlTokenRoles.HintList;
        var end = nesting.GetNext(open) - 1;
        var previous = open;
        var isBehindTable = false;
        for (var i = SqlTokens.FindCode(tokens, open + 1); i < end; i = FindNext(i))
        {
            if (isBehindTable && IsParenthesis(i) && (queries.Find(i) is null))
            {
                ReadHints(i, SqlTokens.FindComma(nesting, tokens[..nesting.GetNext(i)], i + 1));
            }
            else if ((i >= start) && IsHint(i, previous))
            {
                roles[i] = SqlTokenRoles.Keyword;
            }
            else if (tokens[i].Kind is SqlTokenKind.Word or SqlTokenKind.OpenParenthesis)
            {
                ReadRange(i, nesting.GetNext(i), default, QueryPhrases.Hint);
            }

            isBehindTable = tokens[previous].Keyword == SqlKeyword.Table;
            previous = i;
        }
    }

    private bool IsHint(int index, int previous) =>
        (tokens[index].Kind == SqlTokenKind.Word) &&
        (tokens[previous].Kind != SqlTokenKind.Operator) &&
        (nesting.GetPartner(index) is null) &&
        !SqlTokens.IsContinuedValue(tokens, index);

    private ReadOnlySpan<char> GetText(int index) => nesting.Source.AsSpan(tokens[index].Range.Offset, tokens[index].Range.Length);
}
