namespace BeaverKnife.FormatSql.Core.Syntax;

public static class DirectiveReader
{
    private const int DelimiterLength = 2;

    public static DirectiveKind Read(ReadOnlySpan<char> comment)
    {
        var body = comment[DelimiterLength..^DelimiterLength].Trim();
        if (StartsWithWord(body, "!using") || StartsWithWord(body, "!helper"))
        {
            return DirectiveKind.Other;
        }

        if (!body.StartsWith('%'))
        {
            return DirectiveKind.None;
        }

        var code = body[1..].TrimStart();
        var opens = code.EndsWith('{');
        if (code.StartsWith('}'))
        {
            return opens ? DirectiveKind.Middle : DirectiveKind.Close;
        }

        return opens ? DirectiveKind.Open : DirectiveKind.Other;
    }

    public static bool IsHint(ReadOnlySpan<char> comment) => comment.StartsWith("/*+", StringComparison.Ordinal);

    public static bool IsParameter(ReadOnlySpan<char> comment) => comment[DelimiterLength..].TrimStart() is ['@' or '#', ..];

    private static bool StartsWithWord(ReadOnlySpan<char> text, string word) =>
        text.StartsWith(word, StringComparison.Ordinal) && ((text.Length == word.Length) || !IsWordPart(text[word.Length]));

    private static bool IsWordPart(char c) => Char.IsLetterOrDigit(c) || (c == '_');
}
