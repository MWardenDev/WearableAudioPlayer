using System.Text;

namespace WearableAudio.Core.Media.Import;

public sealed class M3uPlaylistFileReader
{
    private static readonly UTF8Encoding StrictUtf8 =
        new UTF8Encoding(
            encoderShouldEmitUTF8Identifier: false,
            throwOnInvalidBytes: true);

    private readonly M3uPlaylistParser _parser = new();

    public IReadOnlyList<string> Read(string filePath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);

        var extension = Path.GetExtension(filePath);

        var isM3u = extension.Equals(
            ".m3u",
            StringComparison.OrdinalIgnoreCase);

        var isM3u8 = extension.Equals(
            ".m3u8",
            StringComparison.OrdinalIgnoreCase);

        if (!isM3u && !isM3u8)
        {
            throw new NotSupportedException(
                $"Unsupported playlist extension: '{extension}'.");
        }

        var bytes = File.ReadAllBytes(filePath);

        var content = DecodeContent(bytes, isM3u);

        return _parser.Parse(content);
    }

    private static string DecodeContent(
        byte[] bytes,
        bool allowLegacyEncoding)
    {
        try
        {
            return StrictUtf8.GetString(bytes);
        }
        catch (DecoderFallbackException)
            when (allowLegacyEncoding)
        {
            return DecodeLegacyContent(bytes);
        }
    }

    private static string DecodeLegacyContent(byte[] bytes)
    {
        var encoding = CodePagesEncodingProvider.Instance
            .GetEncoding(1252)
            ?? throw new NotSupportedException(
                "Windows-1252 encoding is unavailable.");

        return encoding.GetString(bytes);
    }
}
