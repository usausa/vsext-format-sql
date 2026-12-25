namespace BeaverKnife.FormatSql.Core.Formatting;

using System.Text;

using BeaverKnife.FormatSql.Core.Syntax;

internal readonly ref struct OutputLines
{
    private const int BatchSeparatorLength = 2;

    private readonly string source;

    private readonly ReadOnlySpan<SqlToken> tokens;

    private readonly ReadOnlySpan<TokenGap> gaps;

    public OutputLines(string source, ReadOnlySpan<SqlToken> tokens, ReadOnlySpan<TokenGap> gaps)
    {
        this.source = source;
        this.tokens = tokens;
        this.gaps = gaps;
    }

    public bool HasSplitValue(int start, int end)
    {
        for (var i = start + 1; i < end; i++)
        {
            if (tokens[i].IsSampleValue && (gaps[i].Kind == TokenGapKind.LineBreak))
            {
                return true;
            }
        }

        return false;
    }

    public bool HasStatementStart(IReadOnlyList<int> innerStarts)
    {
        foreach (var start in innerStarts)
        {
            var index = start;
            while ((gaps[index].Kind != TokenGapKind.LineBreak) && tokens[index - 1].IsComment)
            {
                index--;
            }

            if (gaps[index].Kind == TokenGapKind.LineBreak)
            {
                return true;
            }
        }

        return false;
    }

    public bool HasToolLine(int start, int end)
    {
        for (var i = start + 1; i < end; i++)
        {
            if ((gaps[i].Kind == TokenGapKind.LineBreak) && IsToolCharacter(tokens[i]) && IsToolLine(GetLine(i, end), 0, i) && !IsToolLineInSource(i))
            {
                return true;
            }
        }

        return false;
    }

    private bool IsToolCharacter(SqlToken token) => !token.IsComment && source[token.Range.Offset] switch
    {
        'G' or 'g' => token.Range.Length == BatchSeparatorLength,
        '/' or ':' => true,
        _ => false
    };

    private bool IsToolLine(string text, int offset, int index) => ToolLineReader.Read(text, offset, tokens[..index]) > offset;

    private bool IsToolLineInSource(int index) => (tokens[index].LineBreaks > 0) && IsToolLine(source, tokens[index].Range.Offset, index);

    private string GetLine(int start, int end)
    {
        var line = new StringBuilder();
        for (var i = start; (i < end) && ((i == start) || (gaps[i].Kind != TokenGapKind.LineBreak)); i++)
        {
            line.Append(gaps[i].Kind == TokenGapKind.Space ? " " : string.Empty).Append(source, tokens[i].Range.Offset, tokens[i].Range.Length);
        }

        return line.ToString();
    }
}
