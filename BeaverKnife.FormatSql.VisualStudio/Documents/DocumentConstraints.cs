namespace BeaverKnife.FormatSql.VisualStudio.Documents;

using BeaverKnife.FormatSql.VisualStudio.Formatting;

using Microsoft.VisualStudio.Extensibility;

internal static class DocumentConstraints
{
    public static ActivationConstraint ActiveSql => ActivationConstraint.Or(
        ActivationConstraint.EditorContentType("SQL Server Tools"),
        ActivationConstraint.ClientContext(ClientContextKey.Shell.ActiveEditorFileName, DocumentFormatter.FileNamePattern),
        ActivationConstraint.ClientContext(ClientContextKey.Shell.ActiveSelectionFileName, DocumentFormatter.FileNamePattern));
}
