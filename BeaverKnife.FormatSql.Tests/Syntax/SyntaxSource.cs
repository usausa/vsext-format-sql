namespace BeaverKnife.FormatSql.Core.Syntax;

internal static class SyntaxSource
{
    public static SqlNesting Read(string source)
    {
        var scan = SqlScanner.Scan(source, TestContext.Current.CancellationToken);
        Assert.Null(scan.Diagnostic);

        var result = NestingReader.Read(source, scan.Tokens, TestContext.Current.CancellationToken);
        Assert.Null(result.Diagnostic);

        return result.Nesting;
    }

    public static string GetText(SqlNesting nesting, int start, int end)
    {
        var tokens = nesting.Tokens.Span;
        return start == end ? string.Empty : nesting.Source[tokens[start].Range.Offset..tokens[end - 1].Range.End];
    }
}
