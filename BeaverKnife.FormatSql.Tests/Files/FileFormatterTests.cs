namespace BeaverKnife.FormatSql.Core.Files;

using BeaverKnife.FormatSql.Core.Configuration;
using BeaverKnife.FormatSql.Core.Diagnostics;
using BeaverKnife.FormatSql.Core.Options;

public sealed class FileFormatterTests
{
    private const string Source = "SELECT 1;\n";

    private const string EncodingConfiguration = """{ "encoding": "utf-8-bom" }""";

    [Fact]
    public void UnchangedFileIsNotWritten()
    {
        using var temp = new TempDirectory();
        var path = temp.Write("Query.sql", Source);
        var time = new DateTime(2020, 1, 2, 3, 4, 5, DateTimeKind.Utc);
        File.SetLastWriteTimeUtc(path, time);

        var result = FormatAndWrite(path);

        Assert.Equal(FileFormatStatus.Unchanged, result.Status);
        Assert.Equal(time, File.GetLastWriteTimeUtc(path));
    }

    [Fact]
    public void ContentIsCreatedOnRequest()
    {
        using var temp = new TempDirectory();
        var path = temp.Write("Query.sql", Source);

        var withContent = Format(path, true);
        var withoutContent = Format(path, false);

        Assert.Equal(FileFormatStatus.Unchanged, withContent.Status);
        Assert.Equal(FileFormatStatus.Unchanged, withoutContent.Status);
        Assert.Equal(SourceDocument.Encode(Source, FileEncoding.Utf8), withContent.Content?.ToArray());
        Assert.Null(withoutContent.Content);
    }

    [Fact]
    public void EncodingIsConvertedWithoutEdits()
    {
        using var temp = new TempDirectory();
        temp.Write(ConfigurationKeys.FileName, EncodingConfiguration);
        var path = temp.Write("Query.sql", Source);

        var result = FormatAndWrite(path);

        Assert.Equal(FileFormatStatus.Formatted, result.Status);
        Assert.Empty(result.Edits);
        Assert.Equal(FileEncoding.Utf8Bom, result.OutputEncoding);
        Assert.Equal(SourceDocument.Encode(Source, FileEncoding.Utf8Bom), File.ReadAllBytes(path));
    }

    [Theory]
    [InlineData(FileEncoding.Utf8)]
    [InlineData(FileEncoding.Utf8Bom)]
    [InlineData(FileEncoding.Utf16Le)]
    [InlineData(FileEncoding.Utf16Be)]
    public void FormattedTextIsWrittenInSourceEncoding(FileEncoding encoding)
    {
        using var temp = new TempDirectory();
        var path = temp.WriteBytes("Query.sql", SourceDocument.Encode("select  N'\u3042'  from t;\r\n", encoding));

        var result = FormatAndWrite(path);

        Assert.Equal(FileFormatStatus.Formatted, result.Status);
        Assert.Equal(SourceDocument.Encode("SELECT N'\u3042' FROM t;\r\n", encoding), File.ReadAllBytes(path));
        Assert.Equal(FileFormatStatus.Unchanged, FormatAndWrite(path).Status);
    }

    [Theory]
    [InlineData("SELECT 'a\n", """{ "encoding": "utf-8-bom" }""", DiagnosticCodes.InvalidStructure)]
    [InlineData(Source, """{ "encoding": "utf-8-bom", "unknown": 1 }""", DiagnosticCodes.InvalidConfiguration)]
    public void FailedFileIsNotWritten(string text, string configuration, string code)
    {
        using var temp = new TempDirectory();
        temp.Write(ConfigurationKeys.FileName, configuration);
        var path = temp.Write("Query.sql", text);

        var result = FormatAndWrite(path);

        Assert.Equal(FileFormatStatus.Failed, result.Status);
        Assert.Equal(code, Assert.Single(result.Diagnostics).Code);
        Assert.Equal(SourceDocument.Encode(text, FileEncoding.Utf8), File.ReadAllBytes(path));
    }

    [Fact]
    public void MissingFileIsReported()
    {
        using var temp = new TempDirectory();

        var result = FormatAndWrite(temp.Combine("Query.sql"));

        Assert.Equal(FileFormatStatus.Failed, result.Status);
        Assert.Equal(DiagnosticCodes.IoError, Assert.Single(result.Diagnostics).Code);
    }

    [Fact]
    public void ReadOnlyFileIsReportedOnlyWhenChanged()
    {
        using var temp = new TempDirectory();
        temp.Write("Changed/" + ConfigurationKeys.FileName, EncodingConfiguration);
        var unchanged = temp.Write("Query.sql", Source);
        var changed = temp.Write("Changed/Query.sql", Source);
        File.SetAttributes(unchanged, FileAttributes.ReadOnly);
        File.SetAttributes(changed, FileAttributes.ReadOnly);
        try
        {
            Assert.Equal(FileFormatStatus.Unchanged, FormatAndWrite(unchanged).Status);
            Assert.Equal(DiagnosticCodes.NotWritable, Assert.Single(FormatAndWrite(changed).Diagnostics).Code);
        }
        finally
        {
            File.SetAttributes(unchanged, FileAttributes.Normal);
            File.SetAttributes(changed, FileAttributes.Normal);
        }
    }

    private static FileFormatResult FormatAndWrite(string path) =>
        FileFormatter.FormatAndWrite(path, OptionsResolver.Resolve(path), TestContext.Current.CancellationToken);

    private static FileFormatResult Format(string path, bool createContent) =>
        FileFormatter.Format(path, OptionsResolver.Resolve(path), createContent, TestContext.Current.CancellationToken);
}
