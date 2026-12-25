namespace BeaverKnife.FormatSql.Core.Formatting;

using BeaverKnife.FormatSql.Core.Options;
using BeaverKnife.FormatSql.Core.Syntax;

internal readonly ref struct LineLength
{
    private readonly string source;

    private readonly FormatterOptions options;

    private readonly ReadOnlySpan<SqlToken> tokens;

    private readonly TokenSpacing spacing;

    private readonly int indentWidth;

    public LineLength(string source, FormatterOptions options, ReadOnlySpan<SqlToken> tokens, TokenSpacing spacing)
    {
        this.source = source;
        this.options = options;
        this.tokens = tokens;
        this.spacing = spacing;
        indentWidth = options.IndentStyle == IndentStyle.Tab ? options.TabWidth : options.IndentSize;
    }

    public bool IsExceeded(int start, int end, int level)
    {
        if (options.MaxLineLength is not { } maxLength)
        {
            return false;
        }

        var column = level * indentWidth;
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
}
