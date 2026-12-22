namespace BeaverKnife.FormatSql.Core.Formatting;

using BeaverKnife.FormatSql.Core.Diagnostics;
using BeaverKnife.FormatSql.Core.Options;

public sealed class SqlFormatterTests
{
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
    public void CanceledRequestThrows()
    {
        using var cts = new CancellationTokenSource();
        cts.Cancel();

        Assert.Throws<OperationCanceledException>(() => SqlFormatter.Format("SELECT 1;", FormatterOptions.Default, cts.Token));
    }

    [Theory]
    [InlineData(0, 4)]
    [InlineData(4, 0)]
    public void InvalidOptionsAreRejected(int indentSize, int tabWidth)
    {
        var options = FormatterOptions.Default with { IndentSize = indentSize, TabWidth = tabWidth };

        Assert.Throws<ArgumentOutOfRangeException>(() => SqlFormatter.Format("SELECT 1;", options, CancellationToken.None));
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
