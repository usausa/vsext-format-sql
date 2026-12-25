namespace BeaverKnife.FormatSql.Core.Cli;

using BeaverKnife.FormatSql.Core.Diagnostics;
using BeaverKnife.FormatSql.Tools.Reports;

public sealed class TextReportTests
{
    [Fact]
    public void WarningIsWrittenAfterFormattedFile()
    {
        var warning = new Diagnostic(DiagnosticCodes.IoError, DiagnosticSeverity.Warning, "Locked.", null, null, null, null);
        var file = new FileResult("Query.sql", FileStatus.Formatted, null, [warning], []);
        using var writer = new StringWriter();

        TextReportWriter.Write(writer, new CliResult("format", [file], []));

        var expected = string.Join(
            Environment.NewLine,
            "Query.sql: formatted",
            "Query.sql: warning " + DiagnosticCodes.IoError + ": Locked.",
            "1 files: 0 unchanged, 0 need formatting, 1 formatted, 0 errors",
            string.Empty);
        Assert.Equal(expected, writer.ToString());
    }
}
