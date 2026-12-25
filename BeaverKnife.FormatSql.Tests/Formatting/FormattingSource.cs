namespace BeaverKnife.FormatSql.Core.Formatting;

using BeaverKnife.FormatSql.Core.Options;

internal static class FormattingSource
{
    public static string Format(string source, FormatterOptions options)
    {
        var token = TestContext.Current.CancellationToken;
        var result = SqlFormatter.Format(source, options, token);
        Assert.Equal(FormatStatus.Success, result.Status);
        Assert.True(TextEdits.IsValid(source, result.Edits));

        var output = TextEdits.Apply(source, result.Edits);
        var second = SqlFormatter.Format(output, options, token);
        Assert.Equal(FormatStatus.Success, second.Status);
        Assert.Empty(second.Edits);
        return output;
    }
}
