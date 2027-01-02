namespace BeaverKnife.FormatSql.Core.Formatting;

using BeaverKnife.FormatSql.Core.Options;
using BeaverKnife.FormatSql.Core.Syntax;

internal sealed class ScriptLayout
{
    private readonly SqlNesting nesting;

    private readonly FormatterOptions options;

    private readonly TokenGap[] gaps;

    private readonly SqlTokenRoles[] roles;

    private readonly CommentPlacement[] placements;

    private readonly GroupTraits[] groups;

    private readonly BreakPlaces[] places;

    private readonly SqlQueries queries;

    private readonly KeywordLists? keywordLists;

    private readonly IReadOnlySet<int>? keptOffsets;

    private readonly List<SqlStatement> keptStatements = [];

    private int[]? paddings;

    private bool isBehindFormatted;

    private bool isBehindSeparator;

    private bool isSeparatorMoved;

    private bool isBehindCopy;

    private ScriptLayout(SqlNesting nesting, FormatterOptions options, IReadOnlySet<int>? keptOffsets)
    {
        this.nesting = nesting;
        this.options = options;
        this.keptOffsets = keptOffsets;
        gaps = new TokenGap[nesting.Tokens.Length];
        roles = new SqlTokenRoles[nesting.Tokens.Length];
        placements = new CommentPlacement[nesting.Tokens.Length];
        groups = new GroupTraits[nesting.Tokens.Length];
        places = new BreakPlaces[nesting.Tokens.Length];
        queries = new SqlQueries(nesting);
        keywordLists = WordCase.NeedsRoles(options) || (options.FunctionArgumentsClosePosition != EndPosition.NextLine) ? new KeywordLists(options.ExtraKeywords, options.IgnoredKeywords) : null;
    }

    public ReadOnlySpan<TokenGap> Gaps => gaps;

    public ReadOnlySpan<SqlTokenRoles> Roles => roles;

    public ReadOnlySpan<GroupTraits> Groups => groups;

    public IReadOnlyList<SqlStatement> KeptStatements => keptStatements;

    public static ScriptLayout Create(SqlNesting nesting, FormatterOptions options, CancellationToken cancellationToken) => Create(nesting, options, null, cancellationToken);

    public static ScriptLayout Create(SqlNesting nesting, FormatterOptions options, IReadOnlySet<int>? keptOffsets, CancellationToken cancellationToken)
    {
        var layout = new ScriptLayout(nesting, options, keptOffsets);
        var index = 0;
        foreach (var statement in StatementReader.Read(nesting, cancellationToken))
        {
            cancellationToken.ThrowIfCancellationRequested();

            layout.WriteSeparators(index, statement.Start);
            index = layout.WriteStatement(statement);
        }

        layout.WriteSeparators(index, layout.gaps.Length);
        return layout;
    }

    public int GetPadding(int index) => paddings?[index] ?? 0;

    private void WriteSeparators(int start, int end)
    {
        for (var i = start; i < end; i++)
        {
            gaps[i] = new TokenGap(TokenGapKind.Limited, 0);
            isBehindSeparator = (i == 0) || (nesting.Tokens.Span[i].LineBreaks > 0);
            isBehindFormatted = false;
            isSeparatorMoved &= !isBehindSeparator;
            isBehindCopy = nesting.Tokens.Span[i].IsBeforeData;
        }
    }

    private int WriteStatement(SqlStatement statement)
    {
        var tokens = nesting.Tokens.Span;
        var isFormatted = WriteBody(statement, out var isLineStart);
        WriteStart(statement, isFormatted);
        isBehindFormatted = isFormatted;
        isBehindSeparator = false;
        isSeparatorMoved = false;
        isBehindCopy = false;
        var end = statement.End;
        if ((end == tokens.Length) || (tokens[end].Kind != SqlTokenKind.Semicolon))
        {
            return end;
        }

        if (isFormatted)
        {
            var isSeparate = tokens[end].LineBreaks > 0;
            gaps[end] = isLineStart && (isSeparate || (tokens[end - 1].Directive != DirectiveKind.None)) ? new TokenGap(TokenGapKind.LineBreak, 0) : CreateSpacing().GetGap(end);
            isSeparatorMoved = isSeparate && !isLineStart;
        }
        else
        {
            WriteSeparators(end, end + 1);
        }

        return end + 1;
    }

    private bool WriteBody(SqlStatement statement, out bool isLineStart)
    {
        isLineStart = false;
        if (statement.BodyStart == statement.End)
        {
            return false;
        }

        if ((statement.Kind is not (SqlStatementKind.Other or SqlStatementKind.ToolLine)) && !isBehindCopy && !IsKept(statement) && WriteLines(statement, out isLineStart))
        {
            return true;
        }

        gaps.AsSpan(statement.BodyStart, statement.End - statement.BodyStart).Clear();
        roles.AsSpan(statement.BodyStart, statement.End - statement.BodyStart).Clear();
        keptStatements.Add(statement);
        return false;
    }

    private bool IsKept(SqlStatement statement) => (keptOffsets is not null) && keptOffsets.Contains(nesting.Tokens.Span[statement.BodyStart].Range.Offset);

    private bool WriteLines(SqlStatement statement, out bool isLineStart)
    {
        isLineStart = false;
        var tokens = nesting.Tokens.Span;
        queries.Read(statement);
        TokenRoleReader.Read(nesting, queries, roles);
        if (keywordLists is not null)
        {
            WordRoleReader.Read(nesting, queries, keywordLists, roles);
        }

        var hasDirective = SqlTokens.HasDirective(tokens[statement.BodyStart..statement.End]);
        var isMultiLine = PlaceComments(statement, hasDirective);
        var layout = new StatementLayout(nesting, queries, options, roles, placements, groups, places, gaps);
        layout.Write(isMultiLine);
        isLineStart = layout.IsLineStart;
        if (isMultiLine && (queries.Definition?.List is { } list) && options.AlignColumnDefinitions)
        {
            paddings ??= new int[tokens.Length];
            TableLayout.Write(nesting, new LayoutNodeReader(nesting, placements, places, CreateSpacing()), list, options, roles, gaps, paddings);
        }

        if (hasDirective)
        {
            var range = statement.BodyStart..statement.End;
            DirectiveIndents.Write(tokens[range], placements.AsSpan(range), options.IndentDirectives, gaps.AsSpan(range));
        }

        var lines = new OutputLines(nesting.Source, tokens, gaps);
        return !lines.HasSplitValue(statement.BodyStart, statement.End) &&
            !lines.HasStatementStart(statement.InnerStarts) &&
            !lines.HasToolLine(statement.BodyStart, statement.End);
    }

    private bool PlaceComments(SqlStatement statement, bool hasDirective)
    {
        var tokens = nesting.Tokens.Span;
        if (hasDirective)
        {
            DirectivePlacer.PlaceSeparate(tokens, statement, placements);
        }

        var isMultiLine = ReadGroups(statement);
        if (!isMultiLine || !hasDirective)
        {
            return isMultiLine;
        }

        DirectivePlacer.PlaceAll(tokens, statement, options, placements);
        return ReadGroups(statement);
    }

    private bool ReadGroups(SqlStatement statement)
    {
        CommentPlacer.Place(nesting.Tokens.Span[..statement.End], statement.BodyStart, CreateSpacing(), placements);
        GroupReader.Read(nesting, queries, options, roles, placements, places, groups);
        return new BreakRules(nesting, options, roles, placements, groups, places).IsMultiLine(queries.Statement, queries.GetClauses(queries.Statement));
    }

    private TokenSpacing CreateSpacing() => new(nesting.Source, nesting.Tokens.Span, roles);

    private void WriteStart(SqlStatement statement, bool isFormatted)
    {
        var tokens = nesting.Tokens.Span;
        var body = statement.BodyStart;
        if ((isFormatted ? isBehindSeparator : IsMoved(statement)) && (FindLineStart(statement.Start, body) is null))
        {
            gaps[body] = default;
            gaps[isFormatted ? statement.Start - 1 : statement.Start] = new TokenGap(TokenGapKind.LineBreak, 0);
            return;
        }

        var spacing = CreateSpacing();
        var first = isFormatted ? FindFirst(statement.Start, body, spacing) : body;
        var isPlaced = body < statement.End ? isFormatted : isBehindFormatted;
        var isLinePlaced = isBehindFormatted;
        for (var i = statement.Start; i < Math.Min(body + 1, statement.End); i++)
        {
            if ((i == 0) || (tokens[i].LineBreaks > 0) || (isFormatted && ((i == first) || ((i == body) && (placements[i] == CommentPlacement.OwnLine)))))
            {
                gaps[i] = new TokenGap(isPlaced ? TokenGapKind.LineBreak : TokenGapKind.Limited, 0);
                isLinePlaced = isPlaced;
            }
            else if (isLinePlaced && (isFormatted || (i < body)))
            {
                gaps[i] = spacing.GetGap(i);
            }
        }
    }

    private bool IsMoved(SqlStatement statement)
    {
        var tokens = nesting.Tokens.Span;
        var offset = tokens[statement.Start].Range.Offset;
        return isSeparatorMoved && (statement.BodyStart < statement.End) && (ToolLineReader.Read(nesting.Source, offset, tokens[..statement.Start]) == offset);
    }

    private int? FindLineStart(int start, int body)
    {
        var tokens = nesting.Tokens.Span;
        for (var i = body; i >= start; i--)
        {
            if ((i == 0) || (tokens[i].LineBreaks > 0))
            {
                return i;
            }
        }

        return null;
    }

    private int FindFirst(int start, int body, TokenSpacing spacing)
    {
        if (FindLineStart(start, body) is { } lineStart)
        {
            return lineStart;
        }

        var tokens = nesting.Tokens.Span;
        if (tokens[start - 1].Directive != DirectiveKind.None)
        {
            return start;
        }

        var first = body;
        while ((first > start) && spacing.IsAttached(first) && (tokens[first - 1].Directive == DirectiveKind.None))
        {
            first--;
        }

        return first;
    }
}
