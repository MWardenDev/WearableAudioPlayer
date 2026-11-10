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

    [Fact]
    public void MarkCurrentTrackPlayed_RecordsOnlySelectedTrack()
    {
        // Arrange
        var navigator = new TrackNavigator(
            ["track-001", "track-042", "track-087"]);

        navigator.Next();
        navigator.Next();

        // Act
        navigator.MarkCurrentTrackPlayed();

        // Assert
        Assert.False(navigator.HasPlayed("track-001"));
        Assert.False(navigator.HasPlayed("track-042"));
        Assert.True(navigator.HasPlayed("track-087"));
    }

    [Fact]
    public void MarkCurrentTrackPlayed_CalledTwice_CountsTrackOnce()
    {
        // Arrange
        var navigator = new TrackNavigator(
            ["track-001", "track-042", "track-087"]);

        // Act
        navigator.MarkCurrentTrackPlayed();
        navigator.MarkCurrentTrackPlayed();

        // Assert
        Assert.True(navigator.HasPlayed("track-001"));
        Assert.False(navigator.HasPlayed("track-042"));
        Assert.Equal(1, navigator.PlayedTrackCount);
    }

    [Fact]
    public void IsCycleComplete_OnlyTrueAfterAllTracksPlayed()
    {
        // Arrange
        var navigator = new TrackNavigator(
            ["track-001", "track-042", "track-087"]);

        // Act & Assert
        Assert.False(navigator.IsCycleComplete);

        navigator.MarkCurrentTrackPlayed();
        Assert.False(navigator.IsCycleComplete);

        navigator.Next();
        navigator.MarkCurrentTrackPlayed();
        Assert.False(navigator.IsCycleComplete);

        navigator.Next();
        navigator.MarkCurrentTrackPlayed();
        Assert.True(navigator.IsCycleComplete);
    }

    [Fact]
    public void IsCycleComplete_EmptyPlaylist_ReturnsFalse()
    {
        // Arrange
        var navigator = new TrackNavigator([]);

        // Act & Assert
        Assert.False(navigator.IsCycleComplete);
    }

    [Fact]
    public void IsCycleComplete_ReplayingTrack_RemainsComplete()
    {
        // Arrange
        var navigator = new TrackNavigator(
            ["track-001", "track-042"]);

        navigator.MarkCurrentTrackPlayed();
        navigator.Next();
        navigator.MarkCurrentTrackPlayed();

        // Act
        navigator.Previous();
        navigator.MarkCurrentTrackPlayed();

        // Assert
        Assert.True(navigator.IsCycleComplete);
        Assert.Equal(2, navigator.PlayedTrackCount);
    }
}
