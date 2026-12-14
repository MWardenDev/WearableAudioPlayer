using System.Text;
using WearableAudio.Core.Media.Import;
using Xunit;

namespace WearableAudio.Core.Tests.Media.Import;

public sealed class M3uPlaylistFileReaderTests : IDisposable
{
    private readonly string _testDirectory;
    private readonly M3uPlaylistFileReader _reader = new();

    public M3uPlaylistFileReaderTests()
    {
        _testDirectory = Path.Combine(
            Path.GetTempPath(),
            "WearableAudio.Tests",
            Guid.NewGuid().ToString("N"));

        Directory.CreateDirectory(_testDirectory);
    }

    private string WritePlaylist(
        string fileName,
        byte[] content)
    {
        var filePath = Path.Combine(
            _testDirectory,
            fileName);

        File.WriteAllBytes(filePath, content);

        return filePath;
    }

    public void Dispose()
    {
        if (Directory.Exists(_testDirectory))
        {
            Directory.Delete(
                _testDirectory,
                recursive: true);
        }
    }

    [Theory]
    [InlineData("playlist.m3u")]
    [InlineData("playlist.m3u8")]
    [InlineData("playlist.M3U")]
    [InlineData("playlist.M3U8")]
    public void Read_SupportedExtension_ReturnsTracks(
        string fileName)
    {
        var filePath = WritePlaylist(
            fileName,
            Encoding.UTF8.GetBytes(
                "track1.mp3\ntrack2.mp3"));

        var result = _reader.Read(filePath);

        Assert.Equal(
            new[] { "track1.mp3", "track2.mp3" },
            result);
    }

    [Theory]
    [InlineData("playlist.m3u")]
    [InlineData("playlist.m3u8")]
    public void Read_Utf8InternationalCharacters_PreservesCharacters(
        string fileName)
    {
        const string track = "Beyoncé - Déjà Vu.mp3";

        var filePath = WritePlaylist(
            fileName,
            Encoding.UTF8.GetBytes(track));

        var result = _reader.Read(filePath);

        Assert.Equal(track, Assert.Single(result));
    }

    [Theory]
    [InlineData("playlist.m3u")]
    [InlineData("playlist.m3u8")]
    public void Read_Utf8WithBom_ReturnsTracks(
        string fileName)
    {
        var encoding = new UTF8Encoding(true);

        var content = encoding.GetPreamble()
            .Concat(encoding.GetBytes("track1.mp3"))
            .ToArray();

        var filePath = WritePlaylist(fileName, content);

        var result = _reader.Read(filePath);

        Assert.Equal(
            "track1.mp3",
            Assert.Single(result));
    }

    [Fact]
    public void Read_Windows1252M3u_ReturnsDecodedTrack()
    {
        byte[] content =
        [
            0x43, 0x61, 0x66, 0xE9,
            0x2E, 0x6D, 0x70, 0x33
        ];

        var filePath = WritePlaylist(
            "playlist.m3u",
            content);

        var result = _reader.Read(filePath);

        Assert.Equal(
            "Café.mp3",
            Assert.Single(result));
    }

    [Fact]
    public void Read_InvalidUtf8M3u8_ThrowsDecoderFallbackException()
    {
        byte[] content =
        [
            0x43, 0x61, 0x66, 0xE9,
            0x2E, 0x6D, 0x70, 0x33
        ];

        var filePath = WritePlaylist(
            "playlist.m3u8",
            content);

        Assert.Throws<DecoderFallbackException>(
            () => _reader.Read(filePath));
    }

    [Theory]
    [InlineData("playlist.m3u")]
    [InlineData("playlist.m3u8")]
    public void Read_EmptyFile_ReturnsEmptyCollection(
        string fileName)
    {
        var filePath = WritePlaylist(
            fileName,
            Array.Empty<byte>());

        var result = _reader.Read(filePath);

        Assert.Empty(result);
    }

    [Fact]
    public void Read_CommentsOnly_ReturnsEmptyCollection()
    {
        var filePath = WritePlaylist(
            "playlist.m3u8",
            Encoding.UTF8.GetBytes(
                "#EXTM3U\n#Comment\n#Another comment"));

        var result = _reader.Read(filePath);

        Assert.Empty(result);
    }

    [Fact]
    public void Read_DuplicateTracks_PreservesOrderAndDuplicates()
    {
        var filePath = WritePlaylist(
            "playlist.m3u8",
            Encoding.UTF8.GetBytes(
                "track2.mp3\ntrack1.mp3\ntrack2.mp3"));

        var result = _reader.Read(filePath);

        Assert.Equal(
            new[]
            {
                "track2.mp3",
                "track1.mp3",
                "track2.mp3"
            },
            result);
    }

    [Fact]
    public void Read_NullPath_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(
            () => _reader.Read(null!));
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("\t")]
    public void Read_EmptyOrWhitespacePath_ThrowsArgumentException(
        string filePath)
    {
        Assert.Throws<ArgumentException>(
            () => _reader.Read(filePath));
    }

    [Theory]
    [InlineData("playlist.txt")]
    [InlineData("playlist.pls")]
    [InlineData("playlist")]
    public void Read_UnsupportedExtension_ThrowsNotSupportedException(
        string fileName)
    {
        var filePath = WritePlaylist(
            fileName,
            Array.Empty<byte>());

        Assert.Throws<NotSupportedException>(
            () => _reader.Read(filePath));
    }

    [Fact]
    public void Read_MissingFile_ThrowsFileNotFoundException()
    {
        var filePath = Path.Combine(
            _testDirectory,
            "missing.m3u");

        Assert.Throws<FileNotFoundException>(
            () => _reader.Read(filePath));
    }

    [Fact]
    public void Read_MissingDirectory_ThrowsDirectoryNotFoundException()
    {
        var filePath = Path.Combine(
            _testDirectory,
            "missing",
            "playlist.m3u");

        Assert.Throws<DirectoryNotFoundException>(
            () => _reader.Read(filePath));
    }
}
