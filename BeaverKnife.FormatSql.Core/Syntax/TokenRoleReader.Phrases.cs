namespace BeaverKnife.FormatSql.Core.Syntax;

public readonly ref partial struct TokenRoleReader
{
    private KeywordPhrase? FindPhrase(KeywordPhrases phrases, int index, int start, int end)
    {
        var candidates = phrases.Get(GetKeyword(index));
        if (candidates.IsEmpty)
        {
            return null;
        }

        var second = FindNext(index);
        var isBeforeKeyword = GetKeyword(second) != SqlKeyword.None;
        foreach (var phrase in candidates)
        {
            if ((isBeforeKeyword || (phrase.Words.Length == 1)) && IsMatch(phrase, index, second, start, end))
            {
                return phrase;
            }
        }

        return null;
    }

    private bool IsMatch(KeywordPhrase phrase, int index, int second, int start, int end)
    {
        var next = second;
        for (var i = 1; i < phrase.Words.Length; i++)
        {
            if ((next >= end) || !phrase.Words[i].Contains(tokens[next].Keyword))
            {
                return false;
            }

            next = FindNext(next);
        }

        return IsBehind(phrase.Leader, FindPrevious(index), start) && IsBefore(phrase, next, end);
    }

    private bool IsBehind(PhraseLeader leader, int previous, int start) => leader switch
    {
        PhraseLeader.Start => (previous < start) || (tokens[previous].Kind == SqlTokenKind.Comma),
        PhraseLeader.Operand => (previous >= start) && IsOperandEnd(previous),
        PhraseLeader.Comparison => IsComparison(previous),
        PhraseLeader.OpenParenthesis => IsParenthesis(previous),
        PhraseLeader.CloseParenthesis => IsBehindParenthesis(previous),
        _ => !SqlTokens.IsPeriod(nesting.Source, tokens[previous])
    };

    private bool IsOperandEnd(int index) => tokens[index].Kind switch
    {
        SqlTokenKind.Word => !roles[index].HasFlag(SqlTokenRoles.Keyword) || (tokens[index].Keyword is SqlKeyword.Asc or SqlKeyword.Desc or SqlKeyword.End or SqlKeyword.Null),
        SqlTokenKind.Name or SqlTokenKind.Variable or SqlTokenKind.Number or SqlTokenKind.StringLiteral or SqlTokenKind.CloseParenthesis => true,
        _ => false
    };

    private bool IsComparison(int index) => tokens[index].Kind == SqlTokenKind.Operator
        ? SqlTokens.IsComparison(nesting.Source, tokens[index]) || IsPatternOperator(tokens[index].Range)
        : GetMarked(index) is SqlKeyword.Glob or SqlKeyword.Ilike or SqlKeyword.Like or SqlKeyword.Regexp or SqlKeyword.Rlike;

    private bool IsPatternOperator(TextRange range) =>
        nesting.Source.AsSpan(range.Offset, range.Length) is "~" or "~*" or "!~" or "!~*" or "~~" or "~~*" or "!~~" or "!~~*" or "@>" or "<@";

    private bool IsBefore(KeywordPhrase phrase, int index, int end) => phrase.Follower switch
    {
        PhraseFollower.Value => IsValue(index, end) || ((phrase.Leader == PhraseLeader.Operand) && IsSign(index, end)),
        PhraseFollower.Parenthesis => IsParenthesis(index),
        PhraseFollower.Pivot => IsParenthesis(index) && HasFor(index),
        PhraseFollower.Text => GetKind(index) is SqlTokenKind.StringLiteral or SqlTokenKind.Operator,
        _ => true
    };

    private bool IsValue(int index, int end) => (index < end) && tokens[index].Kind switch
    {
        SqlTokenKind.Word => !IsReserved(tokens[index].Keyword) || IsOperandStart(tokens[index].Keyword),
        SqlTokenKind.Name or SqlTokenKind.Variable or SqlTokenKind.Number or SqlTokenKind.StringLiteral => true,
        SqlTokenKind.OpenParenthesis => !SqlTokens.HasManyItems(nesting, tokens[..(nesting.GetNext(index) - 1)], index + 1),
        _ => false
    };

    private bool IsSign(int index, int end) =>
        (index < end) && (tokens[index].Kind == SqlTokenKind.Operator) && (nesting.Source.AsSpan(tokens[index].Range.Offset, tokens[index].Range.Length) is "-" or "+" or "~");

    private bool HasFor(int open)
    {
        var end = nesting.GetNext(open) - 1;
        return FindKeyword(open + 1, end, SqlKeyword.For) < end;
    }
}
