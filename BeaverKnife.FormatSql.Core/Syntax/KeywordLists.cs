namespace BeaverKnife.FormatSql.Core.Syntax;

internal sealed class KeywordLists
{
    private readonly HashSet<string>.AlternateLookup<ReadOnlySpan<char>> extra;

    private readonly HashSet<string>.AlternateLookup<ReadOnlySpan<char>> ignored;

    public KeywordLists(IEnumerable<string> extra, IEnumerable<string> ignored)
    {
        this.extra = extra.ToHashSet(StringComparer.OrdinalIgnoreCase).GetAlternateLookup<ReadOnlySpan<char>>();
        this.ignored = ignored.ToHashSet(StringComparer.OrdinalIgnoreCase).GetAlternateLookup<ReadOnlySpan<char>>();
    }

    public bool IsExtra(ReadOnlySpan<char> word) => extra.Contains(word) && !IsIgnored(word);

    public bool IsIgnored(ReadOnlySpan<char> word) => ignored.Contains(word);
}
