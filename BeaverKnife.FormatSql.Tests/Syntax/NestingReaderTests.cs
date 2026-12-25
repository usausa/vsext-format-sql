namespace BeaverKnife.FormatSql.Core.Syntax;

using BeaverKnife.FormatSql.Core.Diagnostics;
using BeaverKnife.FormatSql.Core.Options;

public sealed class NestingReaderTests
{
    private const char Marker = '\u00A7';

    [Theory]
    [InlineData("SELECT 1", "")]
    [InlineData("SELECT f(a, (b)), (c)", "(a, (b)) | (b) | (c)")]
    [InlineData("SELECT CASE a WHEN 1 THEN 2 END, 3", "CASE a WHEN 1 THEN 2 END")]
    [InlineData("SELECT case when a then 1 end", "case when a then 1 end")]
    [InlineData("SELECT CASE WHEN a THEN CASE b WHEN 1 THEN 2 END END", "CASE WHEN a THEN CASE b WHEN 1 THEN 2 END END | CASE b WHEN 1 THEN 2 END")]
    [InlineData("SELECT (CASE WHEN (a) THEN 1 END)", "(CASE WHEN (a) THEN 1 END) | CASE WHEN (a) THEN 1 END | (a)")]
    [InlineData("SELECT CASE /* a */ WHEN a THEN 1 -- b\r\nEND", "CASE /* a */ WHEN a THEN 1 -- b\r\nEND")]
    [InlineData("SELECT CASE WHEN a THEN b.END END", "CASE WHEN a THEN b.END END")]
    [InlineData("SELECT CASE WHEN a = 1 THEN End END", "CASE WHEN a = 1 THEN End END")]
    [InlineData("SELECT a.Case, [CASE] FROM t WHERE b = End", "")]
    [InlineData("SELECT a AS Case FROM t", "")]
    [InlineData("SELECT (Case) FROM t", "(Case)")]
    [InlineData("SELECT Case FROM t; SELECT CASE WHEN a THEN 1 END", "CASE WHEN a THEN 1 END")]
    [InlineData("CALL f(1);\r\nCASE a WHEN 1 THEN CALL g(1); END CASE", "(1) | (1)")]
    [InlineData("SELECT CASE\r\nGO\r\nSELECT 1 END", "")]
    public void GroupsArePaired(string source, string expected)
    {
        var nesting = SyntaxSource.Read(source);

        Assert.Equal(expected, GetGroups(nesting, nesting.GetPartner));
        Assert.All(Enumerable.Range(0, nesting.Tokens.Length), x => Assert.Equal(x, nesting.GetPartner(x) is { } partner ? nesting.GetPartner(partner) : x));
    }

    [Theory]
    [InlineData("BEGIN SELECT 1; END; SELECT 2", "BEGIN SELECT 1; END")]
    [InlineData("BEGIN BEGIN SELECT 1; END; END", "BEGIN BEGIN SELECT 1; END; END | BEGIN SELECT 1; END")]
    [InlineData("BEGIN SELECT CASE WHEN a THEN 1 END, (2); END", "BEGIN SELECT CASE WHEN a THEN 1 END, (2); END")]
    [InlineData("BEGIN TRY SELECT 1; END TRY", "BEGIN TRY SELECT 1; END")]
    [InlineData("BEGIN IF a THEN SELECT 1; END IF; END", "BEGIN IF a THEN SELECT 1; END IF; END")]
    [InlineData("BEGIN LOOP SELECT 1; END LOOP; END", "BEGIN LOOP SELECT 1; END LOOP; END")]
    [InlineData("BEGIN WHILE a DO SELECT 1; END WHILE; END", "BEGIN WHILE a DO SELECT 1; END WHILE; END")]
    [InlineData("BEGIN REPEAT SELECT 1; UNTIL a END REPEAT; END", "BEGIN REPEAT SELECT 1; UNTIL a END REPEAT; END")]
    [InlineData("BEGIN FOR a AS b DO SELECT 1; END FOR; END", "BEGIN FOR a AS b DO SELECT 1; END FOR; END")]
    [InlineData("BEGIN CASE a WHEN 1 THEN SELECT 1; END CASE; END", "BEGIN CASE a WHEN 1 THEN SELECT 1; END CASE; END")]
    [InlineData("BEGIN SELECT 1 END\r\nIF a SELECT 2", "BEGIN SELECT 1 END")]
    [InlineData("BEGIN SELECT a.END FROM a WHERE b = End; END", "BEGIN SELECT a.END FROM a WHERE b = End; END")]
    [InlineData("BEGIN\r\nSELECT 1\r\nGO\r\nEND", "")]
    [InlineData("BEGIN; SELECT 1; END;", "")]
    [InlineData("BEGIN TRAN; SELECT 1; END;", "")]
    [InlineData("BEGIN TRANSACTION; SELECT 1; END;", "")]
    [InlineData("BEGIN WORK; SELECT 1; END;", "")]
    [InlineData("BEGIN DISTRIBUTED TRAN; SELECT 1; END;", "")]
    [InlineData("BEGIN DEFERRED; SELECT 1; END;", "")]
    [InlineData("BEGIN IMMEDIATE; SELECT 1; END;", "")]
    [InlineData("BEGIN EXCLUSIVE; SELECT 1; END;", "")]
    [InlineData("BEGIN\r\nGO\r\nSELECT 1; END", "")]
    [InlineData("SELECT 1; BEGIN", "")]
    [InlineData("SELECT 1; END", "")]
    public void BlocksArePaired(string source, string expected)
    {
        var nesting = SyntaxSource.Read(source);

        Assert.Equal(expected, GetGroups(nesting, nesting.GetBlockEnd));
    }

    [Fact]
    public void NextIsBehindGroup()
    {
        var nesting = SyntaxSource.Read("SELECT (a) b");

        Assert.Equal([1, 4, 3, 4, 5], Enumerable.Range(0, nesting.Tokens.Length).Select(nesting.GetNext));
    }

    [Theory]
    [InlineData("SELECT \u00A7(1")]
    [InlineData("SELECT (1, \u00A7(2")]
    [InlineData("SELECT \u00A7(1, (2)")]
    [InlineData("SELECT \u00A7(1; SELECT 2")]
    [InlineData("SELECT \u00A7(1; SELECT (2)")]
    [InlineData("SELECT \u00A7(CASE WHEN a THEN 1")]
    [InlineData("SELECT CASE WHEN \u00A7(a THEN 1 END")]
    [InlineData("SELECT /*% if (a) { */(/*% } else { */\u00A7((/*% } */1)")]
    public void UnclosedParenthesisIsInvalid(string source)
    {
        AssertDiagnostic(DiagnosticCodes.InvalidStructure, "The parenthesis is not closed.", source);
    }

    [Theory]
    [InlineData("SELECT 1\u00A7)")]
    [InlineData("SELECT (1)\u00A7)")]
    [InlineData("SELECT (1); SELECT 2\u00A7)")]
    [InlineData("SELECT CASE WHEN a\u00A7) THEN 1 END")]
    [InlineData("SELECT (1/*% if (a) { */)/*% } else { */\u00A7))/*% } */")]
    public void ExtraParenthesisIsInvalid(string source)
    {
        AssertDiagnostic(DiagnosticCodes.InvalidStructure, "Unexpected character ')'.", source);
    }

    [Theory]
    [InlineData("(", "1", ")")]
    [InlineData("CASE ", "1", " END")]
    public void DepthIsLimited(string open, string value, string close)
    {
        var opens = String.Concat(Enumerable.Repeat(open, NestingReader.MaxDepth));
        var closes = String.Concat(Enumerable.Repeat(close, NestingReader.MaxDepth));

        Assert.NotNull(SyntaxSource.Read($"SELECT {opens}{value}{closes}, ({value})"));
        AssertDiagnostic(DiagnosticCodes.LimitExceeded, "Nesting depth exceeds 256 levels.", $"SELECT {opens}{Marker}({value}){closes}");
    }

    [Fact]
    public void DepthDoesNotCountBlocksAndNames()
    {
        var names = String.Concat(Enumerable.Repeat("SELECT Case FROM t;", NestingReader.MaxDepth + 1));
        var batches = String.Concat(Enumerable.Repeat("SELECT Case FROM t\nGO\n", NestingReader.MaxDepth + 1));
        var blocks = String.Concat(Enumerable.Repeat("BEGIN ", NestingReader.MaxDepth + 1));

        Assert.NotNull(SyntaxSource.Read($"{names}\n{batches}{blocks}"));
    }

    [Fact]
    public void CanceledRequestThrows()
    {
        using var cts = new CancellationTokenSource();
        cts.Cancel();

        Assert.Throws<OperationCanceledException>(() => NestingReader.Read("a", Scan("a"), cts.Token));
    }

    private static string GetGroups(SqlNesting nesting, Func<int, int?> find) =>
        String.Join(" | ", Enumerable.Range(0, nesting.Tokens.Length).Where(x => find(x) > x).Select(x => SyntaxSource.GetText(nesting, x, find(x).GetValueOrDefault() + 1)));

    private static void AssertDiagnostic(string code, string message, string markedSource)
    {
        var offset = markedSource.IndexOf(Marker, StringComparison.Ordinal);
        var source = markedSource.Remove(offset, 1);

        var diagnostic = NestingReader.Read(source, Scan(source), TestContext.Current.CancellationToken).Diagnostic;

        Assert.Equal((code, message, offset), (diagnostic?.Code, diagnostic?.Message, diagnostic?.Offset));
    }

    private static ReadOnlyMemory<SqlToken> Scan(string source)
    {
        var scan = SqlScanner.Scan(source, DirectiveSyntax.Accessor, TestContext.Current.CancellationToken);
        Assert.Null(scan.Diagnostic);
        return scan.Tokens;
    }
}
