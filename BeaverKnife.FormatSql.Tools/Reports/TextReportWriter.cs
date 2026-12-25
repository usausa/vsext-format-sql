namespace BeaverKnife.FormatSql.Tools.Reports;

using System.Globalization;

using BeaverKnife.FormatSql.Core.Configuration;
using BeaverKnife.FormatSql.Core.Diagnostics;

internal static class TextReportWriter
{
    public static void Write(TextWriter writer, CliResult result)
    {
        var written = new HashSet<string>(StringComparer.Ordinal);
        foreach (var file in result.Files)
        {
            switch (file.Status)
            {
                case FileStatus.NeedsFormatting:
                    writer.WriteLine(file.Path + ": needs formatting" + FormatEncodingChange(file));
                    break;
                case FileStatus.Formatted:
                    writer.WriteLine(file.Path + ": formatted" + FormatEncodingChange(file));
                    WriteDiagnostics(writer, file.Diagnostics, file.Path, written);
                    break;
                case FileStatus.Error:
                    WriteDiagnostics(writer, file.Diagnostics, file.Path, written);
                    break;
            }
        }

        WriteDiagnostics(writer, result.Diagnostics, null, written);
        writer.WriteLine(String.Format(
            CultureInfo.InvariantCulture,
            "{0} files: {1} unchanged, {2} need formatting, {3} formatted, {4} errors",
            result.Files.Count,
            result.Count(FileStatus.Unchanged),
            result.Count(FileStatus.NeedsFormatting),
            result.Count(FileStatus.Formatted),
            result.Count(FileStatus.Error)));
    }

    public static void WriteErrors(TextWriter writer, CliResult result)
    {
        var written = new HashSet<string>(StringComparer.Ordinal);
        foreach (var file in result.Files.Where(static x => x.Status == FileStatus.Error))
        {
            WriteDiagnostics(writer, file.Diagnostics, file.Path, written);
        }

        WriteDiagnostics(writer, result.Diagnostics, null, written);
    }

    public static void WriteConfiguration(TextWriter writer, ResolvedConfiguration? configuration, IReadOnlyList<Diagnostic> diagnostics)
    {
        if (configuration is not null)
        {
            writer.WriteLine("configuration = " + (configuration.ConfigurationPath ?? "(none)"));
            foreach (var value in configuration.Values)
            {
                var source = value.Origin == OptionOrigin.File
                    ? String.Format(CultureInfo.InvariantCulture, "file {0}:{1}", value.Path, value.Line)
                    : "default";
                writer.WriteLine(value.Key + " = " + value.Value + " (" + source + ")");
            }

            writer.WriteLine("excluded = " + (configuration.IsExcluded ? "true" : "false"));
        }

        WriteDiagnostics(writer, diagnostics, null);
    }

    public static void WriteDiagnostics(TextWriter writer, IEnumerable<Diagnostic> diagnostics, string? path) =>
        WriteDiagnostics(writer, diagnostics, path, null);

    public static string? GetEncodingChange(FileResult file) =>
        file.IsEncodingChanged ? JsonReportWriter.ToName(file.SourceEncoding) + " -> " + JsonReportWriter.ToName(file.OutputEncoding) : null;

    private static string FormatEncodingChange(FileResult file) =>
        GetEncodingChange(file) is { } change ? " (encoding " + change + ")" : string.Empty;

    private static void WriteDiagnostics(TextWriter writer, IEnumerable<Diagnostic> diagnostics, string? path, HashSet<string>? written)
    {
        foreach (var diagnostic in diagnostics)
        {
            var location = diagnostic.Location is { } explicitLocation
                ? FormatLocation(explicitLocation.Path, explicitLocation.Line, explicitLocation.Column)
                : path is not null
                    ? FormatLocation(path, diagnostic.Line, diagnostic.Column)
                    : null;
            var severity = JsonReportWriter.ToName(diagnostic.Severity);
            var line = (location is null ? string.Empty : location + ": ") + severity + " " + diagnostic.Code + ": " + diagnostic.Message;
            if ((written is null) || written.Add(line))
            {
                writer.WriteLine(line);
            }
        }
    }

    private static string FormatLocation(string path, int? line, int? column)
    {
        if (line is null)
        {
            return path;
        }

        return column is null
            ? String.Format(CultureInfo.InvariantCulture, "{0}({1})", path, line)
            : String.Format(CultureInfo.InvariantCulture, "{0}({1},{2})", path, line, column);
    }
}
