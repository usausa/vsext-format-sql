namespace BeaverKnife.FormatSql.Tools.Files;

using System.Buffers;
using System.Security.Cryptography;
using System.Text;

using BeaverKnife.FormatSql.Core.Diagnostics;
using BeaverKnife.FormatSql.Core.Options;

internal sealed class SourceDocument
{
    private static readonly UTF8Encoding Utf8 = new(false, true);

    private static readonly UnicodeEncoding Utf16Le = new(false, true, true);

    private static readonly UnicodeEncoding Utf16Be = new(true, true, true);

    private SourceDocument(byte[] bytes, string text, FileEncoding encoding)
    {
        Bytes = bytes;
        Text = text;
        Encoding = encoding;
    }

    public ReadOnlyMemory<byte> Bytes { get; }

    public string Text { get; }

    public FileEncoding Encoding { get; }

    public string TextHash => CreateTextHash(Text);

    public static string CreateTextHash(string text)
    {
        var buffer = ArrayPool<byte>.Shared.Rent(System.Text.Encoding.UTF8.GetByteCount(text));
        try
        {
            var length = System.Text.Encoding.UTF8.GetBytes(text, buffer);
            Span<byte> digest = stackalloc byte[SHA256.HashSizeInBytes];
            SHA256.HashData(buffer.AsSpan(0, length), digest);
            return "sha256:" + Convert.ToHexStringLower(digest);
        }
        finally
        {
            ArrayPool<byte>.Shared.Return(buffer);
        }
    }

    public static SourceDocument Decode(byte[] bytes, out Diagnostic? diagnostic)
    {
        diagnostic = null;
        if (DetectEncoding(bytes) is not { } encoding)
        {
            diagnostic = CreateEncodingDiagnostic("Unsupported encoding. Use UTF-8 or UTF-16 with BOM.");
            return new SourceDocument(bytes, string.Empty, FileEncoding.Utf8);
        }

        var decoder = GetEncoding(encoding);
        var preambleLength = GetPreamble(encoding).Length;
        string text;
        try
        {
            text = decoder.GetString(bytes, preambleLength, bytes.Length - preambleLength);
        }
        catch (DecoderFallbackException)
        {
            diagnostic = CreateEncodingDiagnostic("The file cannot be decoded as " + decoder.WebName + ".");
            return new SourceDocument(bytes, string.Empty, encoding);
        }

        return new SourceDocument(bytes, text, encoding);
    }

    public static byte[] Encode(string text, FileEncoding encoding)
    {
        var target = GetEncoding(encoding);
        var preamble = GetPreamble(encoding);
        var result = new byte[preamble.Length + target.GetByteCount(text)];
        preamble.CopyTo(result);
        target.GetBytes(text, result.AsSpan(preamble.Length));
        return result;
    }

    public static bool IsEncoded(byte[] content, string text, FileEncoding encoding)
    {
        var document = Decode(content, out var diagnostic);
        return (diagnostic is null) && (document.Encoding == encoding) && (document.Text == text);
    }

    private static FileEncoding? DetectEncoding(byte[] bytes)
    {
        if (bytes is [0x00, 0x00, 0xFE, 0xFF, ..] or [0xFF, 0xFE, 0x00, 0x00, ..])
        {
            return null;
        }

        return bytes switch
        {
            [0xEF, 0xBB, 0xBF, ..] => FileEncoding.Utf8Bom,
            [0xFF, 0xFE, ..] => FileEncoding.Utf16Le,
            [0xFE, 0xFF, ..] => FileEncoding.Utf16Be,
            _ => FileEncoding.Utf8
        };
    }

    private static Encoding GetEncoding(FileEncoding encoding) => encoding switch
    {
        FileEncoding.Utf16Le => Utf16Le,
        FileEncoding.Utf16Be => Utf16Be,
        _ => Utf8
    };

    private static ReadOnlySpan<byte> GetPreamble(FileEncoding encoding) => encoding switch
    {
        FileEncoding.Utf8Bom => [0xEF, 0xBB, 0xBF],
        FileEncoding.Utf16Le => [0xFF, 0xFE],
        FileEncoding.Utf16Be => [0xFE, 0xFF],
        _ => []
    };

    private static Diagnostic CreateEncodingDiagnostic(string message) =>
        new(DiagnosticCodes.UnsupportedEncoding, DiagnosticSeverity.Error, message, null, null, null, null);
}
