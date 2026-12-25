namespace BeaverKnife.FormatSql.Core.Syntax;

using BeaverKnife.FormatSql.Core.Options;

public static class DirectiveReader
{
    private const int DelimiterLength = 2;

    private const string Spaces = " \t\r\n";

    public static DirectiveKind Read(ReadOnlySpan<char> comment, DirectiveSyntax syntax)
    {
        var body = comment[DelimiterLength..^DelimiterLength];
        return syntax switch
        {
            DirectiveSyntax.Doma => ReadDoma(body),
            DirectiveSyntax.S2Dao => ReadS2Dao(body),
            _ => ReadAccessor(body.Trim())
        };
    }

    public static bool IsHint(ReadOnlySpan<char> comment) => comment.StartsWith("/*+", StringComparison.Ordinal);

    public static bool IsParameter(ReadOnlySpan<char> comment, DirectiveSyntax syntax) =>
        (syntax == DirectiveSyntax.Accessor) && (comment[DelimiterLength..].TrimStart() is ['@' or '#', ..]);

    private static DirectiveKind ReadAccessor(ReadOnlySpan<char> body)
    {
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

    private static DirectiveKind ReadDoma(ReadOnlySpan<char> body)
    {
        if (!body.StartsWith('%'))
        {
            return DirectiveKind.None;
        }

        var text = body[1..].TrimStart();
        if (StartsWithWord(text, "if") || StartsWithWord(text, "for"))
        {
            return DirectiveKind.Open;
        }

        if (StartsWithWord(text, "elseif") || StartsWithWord(text, "else"))
        {
            return DirectiveKind.Middle;
        }

        return StartsWithWord(text, "end") ? DirectiveKind.Close : DirectiveKind.None;
    }

    private static bool StartsWithWord(ReadOnlySpan<char> text, string word) =>
        text.StartsWith(word, StringComparison.Ordinal) && ((text.Length == word.Length) || !IsWordPart(text[word.Length]));

    private static bool IsWordPart(char c) => Char.IsLetterOrDigit(c) || (c == '_');

    private static DirectiveKind ReadS2Dao(ReadOnlySpan<char> body)
    {
        var length = body.IndexOfAny(Spaces);
        return length < 0
            ? body switch
            {
                "BEGIN" or "FIRST" or "NEXT" or "LAST" => DirectiveKind.Open,
                "ELSE" => DirectiveKind.Middle,
                "END" => DirectiveKind.Close,
                _ => DirectiveKind.None
            }
            : body[..length] switch
            {
                "IF" or "FOR" => DirectiveKind.Open,
                "ELIF" => DirectiveKind.Middle,
                _ => DirectiveKind.None
            };
    }
}
