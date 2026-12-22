namespace BeaverKnife.FormatSql.Core.Formatting;

using System.Globalization;

using BeaverKnife.FormatSql.Core.Diagnostics;
using BeaverKnife.FormatSql.Core.Options;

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
            return new FormatResult(FormatStatus.LimitExceeded, [], [new Diagnostic(DiagnosticCodes.LimitExceeded, DiagnosticSeverity.Error, message, null, null, null, null)]);
        }

        return new FormatResult(FormatStatus.Success, [], []);
    }

    private static void ValidateOptions(FormatterOptions options)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(options.IndentSize, nameof(options));
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(options.TabWidth, nameof(options));
    }
}
