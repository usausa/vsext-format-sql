namespace BeaverKnife.FormatSql.Core.Syntax;

public sealed class SqlNesting
{
    private readonly int[] distances;

    private readonly Dictionary<int, int> blocks;

    internal SqlNesting(string source, ReadOnlyMemory<SqlToken> tokens, int[] distances, Dictionary<int, int> blocks)
    {
        Source = source;
        Tokens = tokens;
        this.distances = distances;
        this.blocks = blocks;
    }

    public string Source { get; }

    public ReadOnlyMemory<SqlToken> Tokens { get; }

    public int? GetPartner(int index) => distances[index] == 0 ? null : index + distances[index];

    public int? GetBlockEnd(int index) => blocks.TryGetValue(index, out var end) ? end : null;

    public int GetNext(int index) => index + Math.Max(distances[index], 0) + 1;
}
