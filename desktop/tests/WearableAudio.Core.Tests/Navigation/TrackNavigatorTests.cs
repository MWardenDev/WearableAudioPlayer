using WearableAudio.Core.Navigation;

namespace WearableAudio.Core.Tests.Navigation;

public class TrackNavigatorTests
{
    [Fact]
    public void Constructor_WithTracks_SelectsFirstTrack()
    {
        // Arrange & Act
        var navigator = new TrackNavigator(
            ["track-001", "track-042", "track-087"]);

        // Assert
        Assert.Equal("track-001", navigator.SelectedTrackId);
    }

    [Fact]
    public void Constructor_WithEmptyPlaylist_SelectsNothing()
    {
        // Arrange & Act
        var navigator = new TrackNavigator([]);

        // Assert
        Assert.Null(navigator.SelectedTrackId);
    }

    [Fact]
    public void Constructor_WithDuplicateTrackIds_ThrowsArgumentException()
    {
        // Arrange
        string[] trackIds =
        [
            "track-001",
            "track-042",
            "track-001"
        ];

        // Act
        Action act = () => new TrackNavigator(trackIds);

        // Assert
        Assert.Throws<ArgumentException>(act);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_WithInvalidTrackId_ThrowsArgumentException(string? invalidTrackId)
    {
        // Arrange
        string[] trackIds =
        [
            "track-001",
            invalidTrackId!,
            "track-003"
        ];

        // Act
        Action act = () => new TrackNavigator(trackIds);

        // Assert
        Assert.ThrowsAny<ArgumentException>(act);
    }

    [Fact]
    public void Next_WithMultipleTracks_AdvancesSelection()
    {
        // Arrange
        var navigator = new TrackNavigator(
            ["track-001", "track-042", "track-087"]);

        // Act
        var result = navigator.Next();

        // Assert
        Assert.Equal(NavigationResult.Changed, result);
        Assert.Equal("track-042", navigator.SelectedTrackId);
    }

    [Fact]
    public void Next_AtEndOfPlaylist_WrapsToFirstTrack()
    {
        // Arrange
        var navigator = new TrackNavigator(
            ["track-001", "track-042"]);

        // Act
        navigator.Next();
        var result = navigator.Next();

        // Assert
        Assert.Equal(NavigationResult.Changed, result);
        Assert.Equal("track-001", navigator.SelectedTrackId);
    }

    [Fact]
    public void Next_WithEmptyPlaylist_ReturnsNoTracks()
    {
        // Arrange
        var navigator = new TrackNavigator([]);

        // Act
        var result = navigator.Next();

        // Assert
        Assert.Equal(NavigationResult.NoTracks, result);
        Assert.Null(navigator.SelectedTrackId);
    }

    [Fact]
    public void Next_WithSingleTrack_ReturnsUnchanged()
    {
        // Arrange
        var navigator = new TrackNavigator(["track-001"]);

        // Act
        var result = navigator.Next();

        // Assert
        Assert.Equal(NavigationResult.Unchanged, result);
        Assert.Equal("track-001", navigator.SelectedTrackId);
    }

    [Fact]
    public void Previous_WithMultipleTracks_MovesToPriorTrack()
    {
        // Arrange
        var navigator = new TrackNavigator(
            ["track-001", "track-042", "track-087"]);

        navigator.Next();
        navigator.Next();

        // Act
        var result = navigator.Previous();

        // Assert
        Assert.Equal(NavigationResult.Changed, result);
        Assert.Equal("track-042", navigator.SelectedTrackId);
    }

    [Fact]
    public void Previous_AtStartOfPlaylist_WrapsToLastTrack()
    {
        // Arrange
        var navigator = new TrackNavigator(
            ["track-001", "track-042", "track-087"]);

        // Act
        var result = navigator.Previous();

        // Assert
        Assert.Equal(NavigationResult.Changed, result);
        Assert.Equal("track-087", navigator.SelectedTrackId);
    }

    [Fact]
    public void Previous_WithEmptyPlaylist_ReturnsNoTracks()
    {
        // Arrange
        var navigator = new TrackNavigator([]);

        // Act
        var result = navigator.Previous();

        // Assert
        Assert.Equal(NavigationResult.NoTracks, result);
        Assert.Null(navigator.SelectedTrackId);
    }

    [Fact]
    public void Previous_WithSingleTrack_ReturnsUnchanged()
    {
        // Arrange
        var navigator = new TrackNavigator(["track-001"]);

        // Act
        var result = navigator.Previous();

        // Assert
        Assert.Equal(NavigationResult.Unchanged, result);
        Assert.Equal("track-001", navigator.SelectedTrackId);
    }
}
