namespace BeaverKnife.FormatSql.Core.Formatting;

using BeaverKnife.FormatSql.Core.Options;
using BeaverKnife.FormatSql.Core.Syntax;

internal readonly ref struct LineLength
{
    private const int MaxColumn = 1000;

    private readonly string source;

    private readonly FormatterOptions options;

    private readonly ReadOnlySpan<SqlToken> tokens;

    private readonly TokenSpacing spacing;

    public LineLength(string source, FormatterOptions options, ReadOnlySpan<SqlToken> tokens, TokenSpacing spacing)
    {
        this.source = source;
        this.options = options;
        this.tokens = tokens;
        this.spacing = spacing;
    }

    public int? GetLimit(bool isInsert) => isInsert ? options.MaxInsertLineLength ?? options.MaxLineLength : options.MaxLineLength;

    public bool IsExceeded(int start, int end, int indent, int? limit)
    {
        if (limit is not { } maxLength)
        {
            return false;
        }

        var column = indent;
        for (var i = start; (i < end) && (column <= maxLength); i++)
        {
            if ((tokens[i].Kind == SqlTokenKind.LineComment) && (tokens[i].Directive == DirectiveKind.None))
            {
                return false;
            }

            column += (i > start) && spacing.HasSpace(i) ? 1 : 0;
            var range = tokens[i].Range;
            var text = source.AsSpan(range.Offset, Math.Min(range.Length - 1, maxLength - column) + 1);
            var length = text.IndexOfAny('\r', '\n');
            column = TextWidth.Measure(column, length < 0 ? text : text[..length], options.TabWidth);
            if (length >= 0)
            {
                break;
            }
        }

        return column > maxLength;
    }

    public int? FindColumn(int start, int end, int indent)
    {
        var limit = options.MaxLineLength ?? MaxColumn;
        var column = indent;
        for (var i = start; (i < end) && (column <= limit); i++)
        {
            var text = source.AsSpan(tokens[i].Range.Offset, tokens[i].Range.Length);
            if ((tokens[i].Kind == SqlTokenKind.LineComment) || text.ContainsAny('\r', '\n'))
            {
                return null;
            }

            column = TextWidth.MeasureCells(column + ((i > start) && spacing.HasSpace(i) ? 1 : 0), text, options.TabWidth);
        }

        return column <= limit ? column : null;
    }
}
