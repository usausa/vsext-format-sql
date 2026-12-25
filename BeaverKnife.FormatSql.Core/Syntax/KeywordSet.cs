namespace BeaverKnife.FormatSql.Core.Syntax;

internal sealed class KeywordSet
{
    private readonly bool[] contained = new bool[SqlKeywords.Count];

    public KeywordSet(params ReadOnlySpan<SqlKeyword> keywords)
    {
        foreach (var keyword in keywords)
        {
            contained[(int)keyword] = true;
        }
    }

    public bool Contains(SqlKeyword keyword) => contained[(int)keyword];
}
