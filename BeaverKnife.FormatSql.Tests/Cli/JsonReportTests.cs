namespace BeaverKnife.FormatSql.Core.Cli;

using System.Text.Json;

using BeaverKnife.FormatSql.Core.Formatting;
using BeaverKnife.FormatSql.Core.Options;
using BeaverKnife.FormatSql.Tools.Reports;

public sealed class JsonReportTests
{
    [Fact]
    public void EditsReproduceFormattedText()
    {
        const string source = "a\r\nb\n\U0001F600c";
        TextEdit[] edits = [new(0, 1, "\"A\"\\"), new(1, 2, "\n"), new(7, 0, "\u3042")];
        var file = new FileResult("Query.sql", FileStatus.NeedsFormatting, null, [], edits)
        {
            Source = source,
            SourceEncoding = FileEncoding.Utf8,
            OutputEncoding = FileEncoding.Utf8
        };
        using var writer = new StringWriter();

        JsonReportWriter.Write(writer, new CliResult("check", [file], []), "1.0.0");

        using var document = JsonDocument.Parse(writer.ToString());
        var actual = document.RootElement.GetProperty("files")[0].GetProperty("edits").EnumerateArray()
            .Select(static x => new TextEdit(x.GetProperty("offset").GetInt32(), x.GetProperty("length").GetInt32(), x.GetProperty("replacement").GetString()!))
            .ToList();
        Assert.Equal(edits, actual);
        Assert.Equal("\"A\"\\\nb\n\U0001F600\u3042c", TextEdits.Apply(source, actual));
    }
}
