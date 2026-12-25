namespace BeaverKnife.FormatSql.Core.Syntax;

using BeaverKnife.FormatSql.Core.Diagnostics;

internal static class SyntaxDiagnostic
{
    public static Diagnostic Create(string source, string code, string message, int offset)
    {
        var (line, column) = TextPosition.ToLineColumn(source, offset);
        return new Diagnostic(code, DiagnosticSeverity.Error, message, line, column, offset, null);
    }
}
