namespace BeaverKnife.FormatSql.Core.Formatting;

using System.Text.Json;

using BeaverKnife.FormatSql.Core.Configuration;
using BeaverKnife.FormatSql.Core.Diagnostics;
using BeaverKnife.FormatSql.Core.Options;
using BeaverKnife.FormatSql.Core.Syntax;

public sealed class SqlFormatterTests
{
    public static TheoryData<string> BreakModeKeys => new(ConfigurationKeys.All.Where(static x => OptionProperty.Get(x)?.PropertyType == typeof(BreakMode)));

    [Theory]
    [InlineData("")]
    [InlineData("SELECT 1;")]
    [InlineData("SELECT 1;\r\n")]
    public void ValidInputSucceedsWithoutEdits(string source)
    {
        var result = SqlFormatter.Format(source, FormatterOptions.Default, CancellationToken.None);

        Assert.Equal(FormatStatus.Success, result.Status);
        Assert.Empty(result.Edits);
        Assert.Empty(result.Diagnostics);
    }

    [Fact]
    public void EditsAreMinimal()
    {
        var result = SqlFormatter.Format("SELECT a,b\r\nfrom  t;\r\n", FormatterOptions.Default, CancellationToken.None);

        Assert.Equal(FormatStatus.Success, result.Status);
        Assert.Equal([new TextEdit(6, 1, "\r\n    "), new TextEdit(9, 0, "\r\n    "), new TextEdit(12, 4, "FROM"), new TextEdit(16, 2, " ")], result.Edits);
    }

    [Theory]
    [InlineData("SELECT 1;\r\nSELECT 'a", FormatStatus.InvalidInput, DiagnosticCodes.InvalidStructure)]
    [InlineData("SELECT 1;\r\nSELECT (1", FormatStatus.InvalidInput, DiagnosticCodes.InvalidStructure)]
    [InlineData("SELECT 1;\r\nSELECT # a", FormatStatus.UnsupportedInput, DiagnosticCodes.UnsupportedInput)]
    public void UnreadableInputReturnsDiagnosticWithoutEdits(string source, FormatStatus status, string code)
    {
        var result = SqlFormatter.Format(source, FormatterOptions.Default, CancellationToken.None);

        Assert.Equal(status, result.Status);
        Assert.Empty(result.Edits);
        var diagnostic = Assert.Single(result.Diagnostics);
        Assert.Equal((code, DiagnosticSeverity.Error), (diagnostic.Code, diagnostic.Severity));
        Assert.Equal((2, 8), (diagnostic.Line, diagnostic.Column));
    }

    [Fact]
    public void TooDeepSourceExceedsLimit()
    {
        var source = $"SELECT {new string('(', NestingReader.MaxDepth + 1)}1{new string(')', NestingReader.MaxDepth + 1)}";

        var result = SqlFormatter.Format(source, FormatterOptions.Default, CancellationToken.None);

        Assert.Equal(FormatStatus.LimitExceeded, result.Status);
        Assert.Empty(result.Edits);
        Assert.Equal(DiagnosticCodes.LimitExceeded, Assert.Single(result.Diagnostics).Code);
    }

    [Fact]
    public void CanceledRequestThrows()
    {
        using var cts = new CancellationTokenSource();
        cts.Cancel();

        Assert.Throws<OperationCanceledException>(() => SqlFormatter.Format("SELECT 1;", FormatterOptions.Default, cts.Token));
    }

    [Theory]
    [InlineData(0, 4, 1, 80, 80)]
    [InlineData(101, 4, 1, 80, 80)]
    [InlineData(4, 0, 1, 80, 80)]
    [InlineData(4, 101, 1, 80, 80)]
    [InlineData(4, 4, -1, 80, 80)]
    [InlineData(4, 4, 1, 0, 80)]
    [InlineData(4, 4, 1, 80, 0)]
    public void InvalidOptionsAreRejected(int indentSize, int tabWidth, int maxBlankLines, int maxLineLength, int maxInsertLineLength)
    {
        var options = FormatterOptions.Default with { IndentSize = indentSize, TabWidth = tabWidth, MaxBlankLines = maxBlankLines, MaxLineLength = maxLineLength, MaxInsertLineLength = maxInsertLineLength };

        Assert.Throws<ArgumentOutOfRangeException>(() => SqlFormatter.Format("SELECT 1;", options, CancellationToken.None));
    }

    [Fact]
    public void UnlimitedOptionsAreAccepted()
    {
        var options = FormatterOptions.Default with { MaxBlankLines = null, MaxLineLength = null };

        Assert.Equal(FormatStatus.Success, SqlFormatter.Format("SELECT 1;", options, CancellationToken.None).Status);
    }

    [Theory]
    [MemberData(nameof(BreakModeKeys))]
    public void BreakModesFollowResolver(string key)
    {
        using var temp = new TempDirectory();
        foreach (var mode in Enum.GetValues<BreakMode>())
        {
            temp.Write(ConfigurationKeys.FileName, OptionProperty.CreateJson(key, $"\"{JsonNamingPolicy.CamelCase.ConvertName(mode.ToString())}\""));
            var supported = OptionsResolver.Resolve(temp.Combine("Query.sql")).Options is not null;

            var exception = Record.Exception(() => SqlFormatter.Format("SELECT 1;", OptionProperty.CreateOptions(key, mode), CancellationToken.None));

            Assert.Equal(supported ? null : typeof(ArgumentException), exception?.GetType());
        }
    }

    [Fact]
    public void TooLongSourceExceedsLimit()
    {
        var source = new string(' ', SqlFormatter.MaxSourceLength + 1);

        var result = SqlFormatter.Format(source, FormatterOptions.Default, CancellationToken.None);

        Assert.Equal(FormatStatus.LimitExceeded, result.Status);
        Assert.Empty(result.Edits);
        Assert.Equal(DiagnosticCodes.LimitExceeded, Assert.Single(result.Diagnostics).Code);
    }
}
