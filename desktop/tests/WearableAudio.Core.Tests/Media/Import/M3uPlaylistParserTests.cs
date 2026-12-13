using WearableAudio.Core.Media.Import;

public sealed class M3uPlaylistParserTests
{
    [Fact]
    public void Parse_NullContent_ThrowsArgumentNullException()
    {
        // Assign
        var parser = new M3uPlaylistParser();

        // Act
        // Assert
        Assert.Throws<ArgumentNullException>(
            () => parser.Parse(null!));
    }

    [Fact]
    public void Parse_EmptyContent_ReturnsEmptyCollection()
    {
        // Assign
        var parser = new M3uPlaylistParser();

        // Act
        var result = parser.Parse(string.Empty);

        // Assert
        Assert.Empty(result);
    }

    [Fact]
    public void Parse_SingleTrack_ReturnsTrackReference()
    {
        // Assign
        var parser = new M3uPlaylistParser();

        // Act
        var result = parser.Parse("music/song.mp3");

        // Assert
        Assert.Single(result);
        Assert.Equal("music/song.mp3", result[0]);
    }

    [Fact]
    public void Parse_WhitespaceOnlyContent_ReturnsEmptyCollection()
    {
        // Assign
        var parser = new M3uPlaylistParser();

        // Act
        var result = parser.Parse("   \n\t\n  ");

        // Assert
        Assert.Empty(result);
    }

    [Fact]
    public void Parse_MultipleTracks_PreservesTrackOrder()
    {
        // Assign
        var parser = new M3uPlaylistParser();

        var content = """
            music/third.mp3
            music/first.mp3
            music/second.mp3
            """;

        // Act
        var result = parser.Parse(content);

        // Assert
        Assert.Equal(
            new[]
            {
                "music/third.mp3",
                "music/first.mp3",
                "music/second.mp3"
            },
            result);
    }

    [Fact]
    public void Parse_BlankLines_IgnoresBlankLines()
    {
        // Assign
        var parser = new M3uPlaylistParser();

        var content = """
        music/first.mp3

        music/second.mp3

        music/third.mp3
        """;

        // Act
        var result = parser.Parse(content);

        // Assert
        Assert.Equal(
            new[]
            {
                "music/first.mp3",
                "music/second.mp3",
                "music/third.mp3"
            },
            result);
    }

    [Fact]
    public void Parse_CommentLines_IgnoresComments()
    {
        var parser = new M3uPlaylistParser();

        var content = """
            # My favorite songs
            music/first.mp3
            # Another comment
            music/second.mp3
            """;

        var result = parser.Parse(content);

        Assert.Equal(
            new[]
            {
                "music/first.mp3",
                "music/second.mp3"
            },
            result);
    }

    [Fact]
    public void Parse_ExtendedM3u_IgnoresMetadataDirectives()
    {
        var parser = new M3uPlaylistParser();

        var content = """
            #EXTM3U
            #EXTINF:326,Journey - Separate Ways
            music/first.mp3
            #EXTINF:315,Queen - Who Wants to Live Forever
            music/second.mp3
            """;

        var result = parser.Parse(content);

        Assert.Equal(
            new[]
            {
                "music/first.mp3",
                "music/second.mp3"
            },
            result);
    }

    [Fact]
    public void Parse_RelativePaths_PreservesOriginalPaths()
    {
        // Assign
        var parser = new M3uPlaylistParser();

        var content = """
        music/first.mp3
        ../music/second.mp3
        ./music/third.mp3
        ..\music\fourth.mp3
        """;

        // Act
        var result = parser.Parse(content);

        // Assert
        Assert.Equal(
            new[]
            {
            "music/first.mp3",
            "../music/second.mp3",
            "./music/third.mp3",
            @"..\music\fourth.mp3"
            },
            result);
    }

    [Theory]
    [InlineData("\r\n")]
    [InlineData("\n")]
    [InlineData("\r")]
    public void Parse_DifferentLineEndings_PreservesTracks(
    string lineEnding)
    {
        // Assign
        var parser = new M3uPlaylistParser();

        var content = string.Join(
            lineEnding,
            new[]
            {
            "music/first.mp3",
            "music/second.mp3",
            "music/third.mp3"
            });

        // Act
        var result = parser.Parse(content);

        // Assert
        Assert.Equal(
            new[]
            {
            "music/first.mp3",
            "music/second.mp3",
            "music/third.mp3"
            },
            result);
    }

    [Fact]
    public void Parse_DuplicateReferences_PreservesDuplicates()
    {
        // Assign
        var parser = new M3uPlaylistParser();

        var content = """
        music/first.mp3
        music/second.mp3
        music/first.mp3
        """;

        // Act
        var result = parser.Parse(content);

        // Assert
        Assert.Equal(
            new[]
            {
            "music/first.mp3",
            "music/second.mp3",
            "music/first.mp3"
            },
            result);
    }

    [Fact]
    public void Parse_UnicodePaths_PreservesOriginalCharacters()
    {
        // Assign
        var parser = new M3uPlaylistParser();

        var content = """
        music/Beyoncé/Halo.mp3
        music/Björk/Jóga.mp3
        music/日本語/音楽.mp3
        """;

        // Act
        var result = parser.Parse(content);

        // Assert
        Assert.Equal(
            new[]
            {
            "music/Beyoncé/Halo.mp3",
            "music/Björk/Jóga.mp3",
            "music/日本語/音楽.mp3"
            },
            result);
    }

    [Theory]
    [InlineData("\uFEFFmusic/first.mp3")]
    [InlineData("\uFEFF#EXTM3U\nmusic/first.mp3")]
    public void Parse_LeadingByteOrderMark_RemovesMarker(
    string content)
    {
        // Assign
        var parser = new M3uPlaylistParser();

        // Act
        var result = parser.Parse(content);

        // Assert
        Assert.Single(result);
        Assert.Equal("music/first.mp3", result[0]);
    }

    [Fact]
    public void Parse_TrackReferencesWithWhitespace_PreservesWhitespace()
    {
        // Assign
        var parser = new M3uPlaylistParser();

        var content =
            "  music/first.mp3\nmusic/second.mp3  ";

        // Act
        var result = parser.Parse(content);

        // Assert
        Assert.Equal(
            new[]
            {
            "  music/first.mp3",
            "music/second.mp3  "
            },
            result);
    }

    [Fact]
    public void Parse_IndentedComments_IgnoresComments()
    {
        // Assign
        var parser = new M3uPlaylistParser();

        var content =
            "  # Comment\n\t#EXTINF:120,Song\nmusic/first.mp3";

        // Act
        var result = parser.Parse(content);

        // Assert
        Assert.Single(result);
        Assert.Equal("music/first.mp3", result[0]);
    }

    [Fact]
    public void Parse_TrackReferenceWithHash_PreservesHash()
    {
        // Assign
        var parser = new M3uPlaylistParser();

        // Act
        var result = parser.Parse("music/Song #1.mp3");

        // Assert
        Assert.Single(result);
        Assert.Equal("music/Song #1.mp3", result[0]);
    }

    [Fact]
    public void Parse_ByteOrderMarkOnly_ReturnsEmptyCollection()
    {
        // Assign
        var parser = new M3uPlaylistParser();

        // Act
        var result = parser.Parse("\uFEFF");

        // Assert
        Assert.Empty(result);
    }

    [Fact]
    public void Parse_NonLeadingUnicodeMarker_PreservesCharacter()
    {
        // Assign
        var parser = new M3uPlaylistParser();

        var content =
            "music/first.mp3\nmusic/\uFEFFsecond.mp3";

        // Act
        var result = parser.Parse(content);

        // Assert
        Assert.Equal(
            new[]
            {
            "music/first.mp3",
            "music/\uFEFFsecond.mp3"
            },
            result);
    }

    [Fact]
    public void Parse_AbsolutePaths_PreservesOriginalPaths()
    {
        // Arrange
        var parser = new M3uPlaylistParser();

        var content = """
        C:\Music\Journey\Separate Ways.mp3
        D:\Music\Queen\Who Wants to Live Forever.mp3
        /home/user/music/Boston/More Than a Feeling.mp3
        """;

        // Act
        var result = parser.Parse(content);

        // Assert
        Assert.Equal(
            new[]
            {
            @"C:\Music\Journey\Separate Ways.mp3",
            @"D:\Music\Queen\Who Wants to Live Forever.mp3",
            "/home/user/music/Boston/More Than a Feeling.mp3"
            },
            result);
    }
}
