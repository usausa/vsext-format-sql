namespace BeaverKnife.FormatSql.Core.Formatting;

using BeaverKnife.FormatSql.Core.Options;
using BeaverKnife.FormatSql.Core.Syntax;

internal static class WordCase
{
    private const SqlTokenRoles WordRoles = SqlTokenRoles.Keyword | SqlTokenRoles.ExtraKeyword | SqlTokenRoles.Function | SqlTokenRoles.DataType | SqlTokenRoles.Identifier;

    public static bool NeedsRoles(FormatterOptions options) =>
        (options.FunctionCase != LetterCase.Preserve) ||
        (options.DataTypeCase != LetterCase.Preserve) ||
        (options.IdentifierCase != LetterCase.Preserve) ||
        (options.ExtraKeywords.Count > 0) ||
        (options.IgnoredKeywords.Count > 0);

    public static LetterCase Get(SqlTokenRoles role, FormatterOptions options) => (role & WordRoles) switch
    {
        SqlTokenRoles.None => LetterCase.Preserve,
        SqlTokenRoles.Keyword or SqlTokenRoles.ExtraKeyword => options.KeywordCase,
        SqlTokenRoles.Function => options.FunctionCase,
        SqlTokenRoles.DataType => options.DataTypeCase,
        _ => options.IdentifierCase
    };

    public static string? Convert(ReadOnlySpan<char> text, SqlKeyword keyword, LetterCase letterCase)
    {
        if (keyword != SqlKeyword.None)
        {
            var word = letterCase == LetterCase.Upper ? SqlKeywords.GetUpperText(keyword) : SqlKeywords.GetLowerText(keyword);
            return text.SequenceEqual(word) ? null : word;
        }

        if (letterCase == LetterCase.Upper)
        {
            return text.ContainsAnyInRange('a', 'z') ? String.Create(text.Length, text, static (span, state) => Convert(state, span, 'a', 'z')) : null;
        }

        return text.ContainsAnyInRange('A', 'Z') ? String.Create(text.Length, text, static (span, state) => Convert(state, span, 'A', 'Z')) : null;
    }

    private static void Convert(ReadOnlySpan<char> text, Span<char> output, char first, char last)
    {
        for (var i = 0; i < text.Length; i++)
        {
            output[i] = Char.IsBetween(text[i], first, last) ? (char)(text[i] ^ ' ') : text[i];
        }
    }
}
