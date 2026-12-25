namespace BeaverKnife.FormatSql.Core.Syntax;

internal sealed class KeywordPhrases
{
    private readonly KeywordPhrase[]?[] phrases;

    public KeywordPhrases(string text)
        : this(new KeywordPhrase[]?[SqlKeywords.Count], text)
    {
    }

    private KeywordPhrases(KeywordPhrase[]?[] phrases, string text)
    {
        this.phrases = phrases;
        foreach (var line in text.Split('\n', StringSplitOptions.TrimEntries))
        {
            Add(Parse(line));
        }
    }

    public KeywordPhrases With(string text) => new([.. phrases], text);

    public ReadOnlySpan<KeywordPhrase> Get(SqlKeyword keyword) => phrases[(int)keyword];

    private void Add(KeywordPhrase phrase)
    {
        foreach (var keyword in phrase.Words[0])
        {
            var others = phrases[(int)keyword] ?? [];
            var count = others.Count(x => x.Words.Length >= phrase.Words.Length);
            phrases[(int)keyword] = [.. others[..count], phrase, .. others[count..]];
        }
    }

    private static KeywordPhrase Parse(string line)
    {
        var words = line.Split(' ');
        var leader = words[0] switch
        {
            "," => PhraseLeader.Start,
            "x" => PhraseLeader.Operand,
            "=" => PhraseLeader.Comparison,
            "(" => PhraseLeader.OpenParenthesis,
            ")" => PhraseLeader.CloseParenthesis,
            _ => PhraseLeader.None
        };
        var follower = words[^1] switch
        {
            "x" => PhraseFollower.Operand,
            "y" => PhraseFollower.Value,
            "(" => PhraseFollower.Parenthesis,
            "(FOR" => PhraseFollower.Pivot,
            "'x'" => PhraseFollower.Text,
            _ => PhraseFollower.None
        };
        var start = leader == PhraseLeader.None ? 0 : 1;
        var end = follower == PhraseFollower.None ? words.Length : words.Length - 1;
        return new KeywordPhrase(leader, Array.ConvertAll(words[start..end], ParseWord), follower);
    }

    private static SqlKeyword[] ParseWord(string text) => Array.ConvertAll(text.Split('|'), static word => SqlKeywords.Find(word));
}
