namespace BeaverKnife.FormatSql.Core.Formatting;

using System.Globalization;

using BeaverKnife.FormatSql.Core.Diagnostics;
using BeaverKnife.FormatSql.Core.Options;
using BeaverKnife.FormatSql.Core.Syntax;

public static class SqlFormatter
{
    public const int MaxSourceLength = 16 * 1024 * 1024;

    public static FormatResult Format(string source, FormatterOptions options, CancellationToken cancellationToken)
    {
        ValidateOptions(options);
        cancellationToken.ThrowIfCancellationRequested();

        if (source.Length > MaxSourceLength)
        {
            var message = String.Format(CultureInfo.InvariantCulture, "Source length exceeds {0} characters.", MaxSourceLength);
            return Fail(new Diagnostic(DiagnosticCodes.LimitExceeded, DiagnosticSeverity.Error, message, null, null, null, null));
        }

        var scan = SqlScanner.Scan(source, cancellationToken);
        if (scan.Diagnostic is not null)
        {
            return Fail(scan.Diagnostic);
        }

        var result = NestingReader.Read(source, scan.Tokens, cancellationToken);
        if (result.Diagnostic is not null)
        {
            return Fail(result.Diagnostic);
        }

        var edits = CreateEdits(result.Nesting, options, cancellationToken);
        return edits is null
            ? Fail(new Diagnostic(DiagnosticCodes.InternalError, DiagnosticSeverity.Error, "Generated edits are invalid.", null, null, null, null))
            : new FormatResult(FormatStatus.Success, edits, []);
    }

    private static List<TextEdit>? CreateEdits(SqlNesting nesting, FormatterOptions options, CancellationToken cancellationToken)
    {
        var layout = ScriptLayout.Create(nesting, options, cancellationToken);
        var lineBreak = LineBreak.Select(nesting.Source, options.EndOfLine, out var isMixed);
        var edits = CreateEdits(nesting, layout, options, lineBreak, cancellationToken);
        if (isMixed && (edits is not null))
        {
            var outputLineBreak = LineBreak.Detect(TextEdits.Apply(nesting.Source, edits), out _);
            if (outputLineBreak != lineBreak)
            {
                edits = CreateEdits(nesting, layout, options, outputLineBreak, cancellationToken);
            }
        }

        return edits;
    }

    private static List<TextEdit>? CreateEdits(SqlNesting nesting, ScriptLayout layout, FormatterOptions options, string lineBreak, CancellationToken cancellationToken)
    {
        var source = nesting.Source;
        var tokens = nesting.Tokens.Span;
        var edits = GapWriter.CreateEdits(source, tokens, layout, options, lineBreak, cancellationToken);
        if (options.InsertFinalNewline is { } insertFinalNewline)
        {
            LineBreak.AddFinalEdit(source, tokens, insertFinalNewline, options.EndOfLine is null, lineBreak, edits);
        }

        if (options.EndOfLine is not null)
        {
            edits = LineBreak.Convert(source, tokens, edits, lineBreak, cancellationToken);
        }

        return OutputVerifier.IsValid(source, tokens, layout, edits, options, cancellationToken) ? edits : null;
    }

    private static FormatResult Fail(Diagnostic diagnostic)
    {
        var status = diagnostic.Code switch
        {
            DiagnosticCodes.UnsupportedInput => FormatStatus.UnsupportedInput,
            DiagnosticCodes.LimitExceeded => FormatStatus.LimitExceeded,
            DiagnosticCodes.InternalError => FormatStatus.InternalError,
            _ => FormatStatus.InvalidInput
        };
        return new FormatResult(status, [], [diagnostic]);
    }

    private static void ValidateOptions(FormatterOptions options)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(options.IndentSize, nameof(options));
        ArgumentOutOfRangeException.ThrowIfGreaterThan(options.IndentSize, FormatterOptions.MaxSpaceCount, nameof(options));
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(options.TabWidth, nameof(options));
        ArgumentOutOfRangeException.ThrowIfGreaterThan(options.TabWidth, FormatterOptions.MaxSpaceCount, nameof(options));
        if (options.MaxBlankLines is { } maxBlankLines)
        {
            ArgumentOutOfRangeException.ThrowIfNegative(maxBlankLines, nameof(options));
        }

        if (options.MaxLineLength is { } maxLineLength)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(maxLineLength, nameof(options));
        }

        if (options is
            { BreakStatements: not (BreakMode.Always or BreakMode.IfWritten or BreakMode.IfLong) } or
            { BreakListItems: not (BreakMode.Always or BreakMode.IfWritten or BreakMode.IfLong) } or
            { BreakConditions: not (BreakMode.Always or BreakMode.IfWritten or BreakMode.IfLong) } or
            { BreakJoinConditions: not (BreakMode.Always or BreakMode.IfWritten or BreakMode.IfMultiline or BreakMode.IfLong) } or
            { BreakSubqueries: not (BreakMode.Always or BreakMode.IfWritten or BreakMode.IfLong) } or
            { BreakCase: not (BreakMode.Always or BreakMode.IfWritten or BreakMode.IfMultiple or BreakMode.IfLong) } or
            { BreakParentheses: not (BreakMode.IfWritten or BreakMode.IfLong) } or
            { BreakInsertLists: not (BreakMode.Always or BreakMode.IfWritten or BreakMode.IfLong or BreakMode.Never) } or
            { BreakDirectives: not (BreakMode.Always or BreakMode.IfWritten) })
        {
            throw new ArgumentException("Unsupported break mode.", nameof(options));
        }
    }
}
