namespace BeaverKnife.FormatSql.Core.Files;

using BeaverKnife.FormatSql.Core.Configuration;
using BeaverKnife.FormatSql.Core.Diagnostics;
using BeaverKnife.FormatSql.Core.Formatting;

public static class FileFormatter
{
    public static FileFormatResult FormatAndWrite(string path, ResolvedConfiguration configuration, CancellationToken cancellationToken)
    {
        var result = Format(path, configuration, true, cancellationToken);
        if (result is not { Status: FileFormatStatus.Formatted, Source: { } source, Content: { } content })
        {
            return result;
        }

        return SafeFileWriter.Write(path, source.Bytes, content) switch
        {
            null => result,
            { Severity: DiagnosticSeverity.Error } error => CreateError(source, [error]),
            var warning => result with { Diagnostics = [warning] }
        };
    }

    public static FileFormatResult Format(string path, ResolvedConfiguration configuration, bool createContent, CancellationToken cancellationToken)
    {
        byte[] bytes;
        try
        {
            bytes = File.ReadAllBytes(path);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return CreateError(null, DiagnosticCodes.IoError, ex.Message);
        }

        return Format(bytes, configuration, createContent, cancellationToken);
    }

    public static FileFormatResult Format(byte[] bytes, ResolvedConfiguration configuration, bool createContent, CancellationToken cancellationToken)
    {
        var document = SourceDocument.Decode(bytes, out var encodingDiagnostic);
        if (encodingDiagnostic is not null)
        {
            return CreateError(null, [encodingDiagnostic]);
        }

        if (configuration.Options is not { } options)
        {
            return CreateError(document, configuration.Diagnostics);
        }

        var result = SqlFormatter.Format(document.Text, options, cancellationToken);
        if (result.Status != FormatStatus.Success)
        {
            return CreateError(document, result.Diagnostics);
        }

        var encoding = options.Encoding ?? document.Encoding;
        var converted = encoding != document.Encoding;
        if ((result.Edits.Count == 0) && !converted)
        {
            return new FileFormatResult(FileFormatStatus.Unchanged, [], [])
            {
                Source = document,
                OutputEncoding = encoding,
                Content = createContent ? document.Bytes : default(ReadOnlyMemory<byte>?)
            };
        }

        ReadOnlyMemory<byte>? content = null;
        if (createContent || converted)
        {
            var text = TextEdits.Apply(document.Text, result.Edits);
            var encoded = SourceDocument.Encode(text, encoding);
            if (converted && !SourceDocument.IsEncoded(encoded, text, encoding))
            {
                return CreateError(document, DiagnosticCodes.InternalError, "The converted file cannot be read back.");
            }

            content = encoded;
        }

        return new FileFormatResult(FileFormatStatus.Formatted, result.Edits, [])
        {
            Source = document,
            OutputEncoding = encoding,
            Content = content
        };
    }

    private static FileFormatResult CreateError(SourceDocument? document, string code, string message) =>
        CreateError(document, [new Diagnostic(code, DiagnosticSeverity.Error, message, null, null, null, null)]);

    private static FileFormatResult CreateError(SourceDocument? document, IReadOnlyList<Diagnostic> diagnostics) =>
        new(FileFormatStatus.Failed, [], diagnostics) { Source = document };
}
