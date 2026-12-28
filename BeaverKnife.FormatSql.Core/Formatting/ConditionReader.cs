namespace BeaverKnife.FormatSql.Core.Formatting;

using BeaverKnife.FormatSql.Core.Syntax;

internal readonly ref struct ConditionReader
{
    private static readonly KeywordSet PredicateKeywords = new(
        SqlKeyword.Between,
        SqlKeyword.Glob,
        SqlKeyword.Ilike,
        SqlKeyword.In,
        SqlKeyword.Is,
        SqlKeyword.Like,
        SqlKeyword.Match,
        SqlKeyword.Member,
        SqlKeyword.Overlaps,
        SqlKeyword.Regexp,
        SqlKeyword.Rlike,
        SqlKeyword.Similar);

    private static readonly KeywordSet JoinedKeywords = new(
        SqlKeyword.And,
        SqlKeyword.At,
        SqlKeyword.Collate,
        SqlKeyword.Div,
        SqlKeyword.Escape,
        SqlKeyword.Mod,
        SqlKeyword.Not,
        SqlKeyword.Of,
        SqlKeyword.Over,
        SqlKeyword.Prior,
        SqlKeyword.Time,
        SqlKeyword.To,
        SqlKeyword.Zone);

    private readonly SqlNesting nesting;

    private readonly ReadOnlySpan<SqlToken> tokens;

    private readonly ReadOnlySpan<SqlTokenRoles> roles;

    public ConditionReader(SqlNesting nesting, ReadOnlySpan<SqlTokenRoles> roles)
    {
        this.nesting = nesting;
        tokens = nesting.Tokens.Span;
        this.roles = roles;
    }

    public TextRange? FindUnclosed(int start, int end)
    {
        var first = SqlTokens.FindCode(tokens[..end], start);
        if ((first == end) || (tokens[first].Keyword == SqlKeyword.Not) || HasOuterParentheses(first, end))
        {
            return null;
        }

        var last = SqlTokens.FindLastCode(tokens[..end]);
        while ((first > start) && IsParameter(first - 1))
        {
            first--;
        }

        if (HasUnknownText(first, last + 1) || HasParameter(last + 1, end) || !IsPredicate(first, last + 1))
        {
            return null;
        }

        var offset = tokens[first].Range.Offset;
        return new TextRange(offset, tokens[last].Range.End - offset);
    }

    private bool HasOuterParentheses(int first, int end) =>
        (tokens[first].Kind == SqlTokenKind.OpenParenthesis) && (SqlTokens.FindCode(tokens[..end], nesting.GetNext(first)) == end);

    private bool HasUnknownText(int start, int end)
    {
        for (var i = start; i < end; i++)
        {
            if ((tokens[i].Directive != DirectiveKind.None) || IsRawParameter(i))
            {
                return true;
            }
        }

        return false;
    }

    private bool HasParameter(int start, int end)
    {
        for (var i = start; i < end; i++)
        {
            if (IsParameter(i))
            {
                return true;
            }
        }

        return false;
    }

    private bool IsPredicate(int start, int end)
    {
        var count = 0;
        var hasPipes = false;
        var needsAnd = false;
        var previous = -1;
        for (var i = SqlTokens.FindCode(tokens, start); i < end; i = SqlTokens.FindNext(nesting, tokens, i))
        {
            var isTest = SqlTokens.IsComparison(nesting.Source, tokens[i]) || IsKeyword(i, PredicateKeywords) || IsMatchOperator(i);
            var isAnd = tokens[i].Keyword == SqlKeyword.And;
            if ((isAnd && !needsAnd) || (tokens[i].Keyword == SqlKeyword.Select) || (previous < 0 ? isTest : !IsJoined(previous, i)))
            {
                return false;
            }

            count += isTest ? 1 : 0;
            needsAnd = (needsAnd && !isAnd) || (tokens[i].Keyword == SqlKeyword.Between);
            hasPipes |= (tokens[i].Kind == SqlTokenKind.Operator) && (GetText(i) is "||");
            previous = nesting.GetNext(i) - 1;
        }

        return !needsAnd && !NeedsValue(previous) && ((count == 1) || ((count > 1) && !hasPipes));
    }

    private bool NeedsValue(int index) => tokens[index].ExpectsOperand || IsKeyword(index, JoinedKeywords) || (tokens[index].Keyword is SqlKeyword.All or SqlKeyword.Any or SqlKeyword.Some);

    private bool IsJoined(int previous, int index)
    {
        var token = tokens[index];
        if ((token.Kind == SqlTokenKind.Operator) || tokens[previous].ExpectsOperand || IsKeyword(index, PredicateKeywords) || IsKeyword(index, JoinedKeywords) || IsKeyword(previous, JoinedKeywords))
        {
            return true;
        }

        return token.IsSampleValue || token.Kind switch
        {
            SqlTokenKind.OpenParenthesis => tokens[previous].Kind is SqlTokenKind.Word or SqlTokenKind.Name,
            SqlTokenKind.StringLiteral => tokens[previous].Kind is SqlTokenKind.Word or SqlTokenKind.StringLiteral,
            _ => false
        };
    }

    private bool IsKeyword(int index, KeywordSet keywords) => roles[index].HasFlag(SqlTokenRoles.Keyword) && keywords.Contains(tokens[index].Keyword);

    private bool IsMatchOperator(int index) => (tokens[index].Kind == SqlTokenKind.Operator) && (GetText(index) is "~" or "~*" or "!~" or "!~*" or "@>" or "<@" or "@@");

    private bool IsParameter(int index) => (tokens[index].Kind == SqlTokenKind.BlockComment) && DirectiveReader.IsParameter(GetText(index));

    private bool IsRawParameter(int index) => IsParameter(index) && GetText(index)[2..].TrimStart().StartsWith('#');

    private ReadOnlySpan<char> GetText(int index) => nesting.Source.AsSpan(tokens[index].Range.Offset, tokens[index].Range.Length);
}
