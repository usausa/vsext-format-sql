namespace BeaverKnife.FormatSql.Core.Formatting;

using BeaverKnife.FormatSql.Core.Options;
using BeaverKnife.FormatSql.Core.Syntax;

internal ref struct TableLayout
{
    private const int ColumnCount = 4;

    private const int ColumnSpace = 2;

    private readonly SqlNesting nesting;

    private readonly LayoutNodeReader nodes;

    private readonly FormatterOptions options;

    private readonly ReadOnlySpan<SqlToken> tokens;

    private readonly ReadOnlySpan<SqlTokenRoles> roles;

    private readonly ReadOnlySpan<TokenGap> gaps;

    private readonly Span<int> paddings;

    private readonly List<TableCell> cells = [];

    private bool hasWideGap;

    private TableLayout(SqlNesting nesting, LayoutNodeReader nodes, FormatterOptions options, ReadOnlySpan<SqlTokenRoles> roles, ReadOnlySpan<TokenGap> gaps, Span<int> paddings)
    {
        this.nesting = nesting;
        this.nodes = nodes;
        this.options = options;
        tokens = nesting.Tokens.Span;
        this.roles = roles;
        this.gaps = gaps;
        this.paddings = paddings;
    }

    public static void Write(SqlNesting nesting, LayoutNodeReader nodes, int list, FormatterOptions options, ReadOnlySpan<SqlTokenRoles> roles, ReadOnlySpan<TokenGap> gaps, Span<int> paddings)
    {
        var layout = new TableLayout(nesting, nodes, options, roles, gaps, paddings);
        for (var i = list + 1; i < nesting.GetPartner(list); i = nesting.GetNext(i))
        {
            if (roles[i].HasFlag(SqlTokenRoles.ColumnName))
            {
                layout.ReadRow(i);
            }
        }

        layout.Write();
    }

    private void ReadRow(int name)
    {
        var start = nodes.FindStart(name);
        var lineOffset = FindLineOffset(start);
        var cell = new TableCell(0, start, null, null);
        while (gaps[start].Kind != TokenGapKind.LineBreak)
        {
            start--;
        }

        var isComputed = false;
        var end = name + 1;
        for (var i = end; tokens[i].Kind is not (SqlTokenKind.Comma or SqlTokenKind.CloseParenthesis); i = nesting.GetNext(i))
        {
            var column = GetColumn(roles[i]);
            if (column > 0)
            {
                var isBelow = gaps[nodes.FindStart(i)].Kind == TokenGapKind.LineBreak;
                cell = cell with { Width = Measure(start, isBelow ? nodes.SkipPrevious(end) : i) };
                cells.Add(cell);
                start = i;
                if ((cell.Width is null) || isBelow || (gaps[start].Kind != TokenGapKind.Space))
                {
                    return;
                }

                cell = new TableCell(column, start, null, lineOffset is { } offset ? MeasureSource(offset, tokens[start].Range.Offset) : null);
                isComputed = roles[i].HasFlag(SqlTokenRoles.ComputedColumn);
                hasWideGap |= HasWideGap(start);
            }

            end = tokens[i].IsComment ? end : nesting.GetNext(i);
        }

        cells.Add(cell with { Width = isComputed ? null : Measure(start, end) });
    }

    private readonly int? FindLineOffset(int index)
    {
        var first = (tokens[index].LineBreaks == 0) && (tokens[index - 1].Kind == SqlTokenKind.Comma) ? index - 1 : index;
        return tokens[first].LineBreaks > 0 ? nesting.Source.AsSpan(0, tokens[first].Range.Offset).LastIndexOfAny('\r', '\n') + 1 : null;
    }

    private static int GetColumn(SqlTokenRoles role) => (role & (SqlTokenRoles.ColumnType | SqlTokenRoles.ComputedColumn | SqlTokenRoles.Nullability | SqlTokenRoles.ColumnOptions)) switch
    {
        SqlTokenRoles.None => 0,
        SqlTokenRoles.Nullability => 2,
        SqlTokenRoles.ColumnOptions => 3,
        _ => 1
    };

    private readonly int? Measure(int start, int end)
    {
        var width = 0;
        for (var i = start; i < end; i++)
        {
            var text = nesting.Source.AsSpan(tokens[i].Range.Offset, tokens[i].Range.Length);
            if (text.ContainsAny('\r', '\n') || ((i > start) && (gaps[i].Kind == TokenGapKind.LineBreak)))
            {
                return null;
            }

            width += (i > start) && (gaps[i].Kind == TokenGapKind.Space) ? 1 : 0;
            width = TextWidth.MeasureCells(width, text, options.TabWidth);
        }

        return width;
    }

    private readonly int? MeasureSource(int lineOffset, int offset)
    {
        var text = nesting.Source.AsSpan(lineOffset, offset - lineOffset);
        var indent = text[..text.IndexOfAnyExcept(' ', '\t')];
        return text.ContainsAny('\r', '\n') ? null : TextWidth.MeasureCells(0, text, options.TabWidth) - TextWidth.MeasureCells(0, indent, options.TabWidth);
    }

    private readonly bool HasWideGap(int index)
    {
        var start = tokens[index - 1].Range.End;
        var gap = nesting.Source.AsSpan(start, tokens[index].Range.Offset - start);
        return ((gap.Length > 1) || gap.Contains('\t')) && !gap.ContainsAny('\r', '\n');
    }

    private readonly void Write()
    {
        var isPreserved = options.AlignColumnDefinitions == LayoutMode.Preserve;
        if (isPreserved && !hasWideGap)
        {
            return;
        }

        Span<int> columns = stackalloc int[ColumnCount];
        if (!isPreserved || !ReadSourceColumns(columns))
        {
            CreateColumns(columns);
        }

        var position = 0;
        foreach (var cell in cells)
        {
            var column = columns[cell.Column];
            if (cell.Column > 0)
            {
                paddings[cell.Start] = column - position - 1;
            }

            position = column + (cell.Width ?? 0);
        }
    }

    private readonly bool ReadSourceColumns(Span<int> columns)
    {
        var position = 0;
        foreach (var cell in cells)
        {
            if (cell.Column > 0)
            {
                if ((cell.SourceColumn is not { } column) || (column <= position) || ((columns[cell.Column] != 0) && (columns[cell.Column] != column)))
                {
                    return false;
                }

                columns[cell.Column] = column;
            }

            position = columns[cell.Column] + (cell.Width ?? 0);
        }

        return true;
    }

    private readonly void CreateColumns(Span<int> columns)
    {
        Span<int> widths = stackalloc int[ColumnCount];
        widths.Fill(-1);
        foreach (var cell in cells)
        {
            widths[cell.Column] = Math.Max(widths[cell.Column], cell.Width ?? 0);
        }

        var position = 0;
        for (var i = 0; i < ColumnCount; i++)
        {
            if (widths[i] >= 0)
            {
                columns[i] = position;
                position += widths[i] + ColumnSpace;
            }
        }
    }
}
