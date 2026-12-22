namespace BeaverKnife.FormatSql.Core.Cli;

using System.Security.Cryptography;
using System.Text;

using BeaverKnife.FormatSql.Core.Diagnostics;
using BeaverKnife.FormatSql.Core.Options;
using BeaverKnife.FormatSql.Tools.Files;

public sealed class SourceDocumentTests
{
    private const string Text = "SELECT N'\u3042';";

    public static TheoryData<byte[], FileEncoding> RoundTripBytes { get; } = new()
    {
        { Encoding.UTF8.GetBytes(Text), FileEncoding.Utf8 },
        { Concat([0xEF, 0xBB, 0xBF], Encoding.UTF8.GetBytes(Text)), FileEncoding.Utf8Bom },
        { Concat([0xFF, 0xFE], Encoding.Unicode.GetBytes(Text)), FileEncoding.Utf16Le },
        { Concat([0xFE, 0xFF], Encoding.BigEndianUnicode.GetBytes(Text)), FileEncoding.Utf16Be }
    };

    public static TheoryData<byte[]> InvalidBytes { get; } = new()
    {
        Concat([0x53, 0xFF, 0x3B], []),
        Concat([0x82, 0xA0], []),
        Concat([0xFF, 0xFE, 0x00, 0x00, 0x53, 0x00, 0x00, 0x00], []),
        Concat([0x00, 0x00, 0xFE, 0xFF, 0x00, 0x00, 0x00, 0x53], [])
    };

    [Theory]
    [MemberData(nameof(RoundTripBytes))]
    public void EncodingIsPreserved(byte[] bytes, FileEncoding encoding)
    {
        var document = SourceDocument.Decode(bytes, out var diagnostic);

        Assert.Null(diagnostic);
        Assert.Equal(Text, document.Text);
        Assert.Equal(encoding, document.Encoding);
        Assert.Equal(bytes, SourceDocument.Encode(Text, encoding));
    }

    [Theory]
    [InlineData(FileEncoding.Utf8)]
    [InlineData(FileEncoding.Utf8Bom)]
    [InlineData(FileEncoding.Utf16Le)]
    [InlineData(FileEncoding.Utf16Be)]
    public void EncodedBytesAreReadBack(FileEncoding encoding)
    {
        var bytes = SourceDocument.Encode(Text, encoding);

        Assert.True(SourceDocument.IsEncoded(bytes, Text, encoding));
        Assert.False(SourceDocument.IsEncoded(bytes, Text + " ", encoding));
        Assert.False(SourceDocument.IsEncoded(bytes, Text, encoding == FileEncoding.Utf8 ? FileEncoding.Utf8Bom : FileEncoding.Utf8));
    }

    [Theory]
    [MemberData(nameof(InvalidBytes))]
    public void UnsupportedEncodingIsReported(byte[] bytes)
    {
        SourceDocument.Decode(bytes, out var diagnostic);

        Assert.Equal(DiagnosticCodes.UnsupportedEncoding, diagnostic?.Code);
    }

    [Fact]
    public void HashUsesText()
    {
        var utf8 = SourceDocument.Decode(Encoding.UTF8.GetBytes(Text), out _);
        var utf16 = SourceDocument.Decode(Concat([0xFF, 0xFE], Encoding.Unicode.GetBytes(Text)), out _);

        Assert.Equal(utf8.TextHash, utf16.TextHash);
        Assert.Matches("^sha256:[0-9a-f]{64}$", utf8.TextHash);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(20000)]
    public void HashMatchesUtf8Bytes(int repeat)
    {
        var text = string.Concat(Enumerable.Repeat("a\U0001F600\u3042", repeat)) + "\uD800";
        var expected = "sha256:" + Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(text)));

        Assert.Equal(expected, SourceDocument.CreateTextHash(text));
    }

    private static byte[] Concat(byte[] prefix, byte[] body) => [.. prefix, .. body];
}
