namespace BeaverKnife.FormatSql.Core.Diagnostics;

public static class DiagnosticCodes
{
    public const string FormattingRequired = "SQLFORMAT001";

    public const string InvalidStructure = "SQLFORMAT100";

    public const string UnsupportedInput = "SQLFORMAT101";

    public const string LimitExceeded = "SQLFORMAT102";

    public const string UnsupportedEncoding = "SQLFORMAT103";

    public const string InvalidConfiguration = "SQLFORMAT200";

    public const string IoError = "SQLFORMAT300";

    public const string Conflict = "SQLFORMAT301";

    public const string NotWritable = "SQLFORMAT302";

    public const string InvalidArgument = "SQLFORMAT400";

    public const string NoTarget = "SQLFORMAT401";

    public const string Canceled = "SQLFORMAT500";

    public const string Timeout = "SQLFORMAT501";

    public const string InternalError = "SQLFORMAT900";
}
