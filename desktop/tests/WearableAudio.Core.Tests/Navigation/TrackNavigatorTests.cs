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

    [Fact]
    public void Constructor_WithInvalidShuffleMode_ThrowsArgumentOutOfRangeException()
    {
        // Arrange
        var trackIds = new[] { "track-001", "track-042" };
        var invalidMode = (ShuffleMode)999;

        // Act
        Action act = () => new TrackNavigator(
            trackIds,
            invalidMode);

        // Assert
        Assert.Throws<ArgumentOutOfRangeException>(act);
    }

    [Fact]
    public void Constructor_WithShuffleOnce_PreservesAllTracks()
    {
        // Arrange
        string[] trackIds =
        [
            "track-001",
            "track-042",
            "track-087",
            "track-113"
        ];

        // Act
        var navigator = new TrackNavigator(
            trackIds,
            ShuffleMode.Once,
            new Random(42));

        // Assert
        var visited = new List<string>();

        for (var i = 0; i < trackIds.Length; i++)
        {
            visited.Add(navigator.SelectedTrackId!);
            navigator.Next();
        }

        Assert.Equal(
            trackIds.OrderBy(id => id),
            visited.OrderBy(id => id));
    }

    [Fact]
    public void Constructor_WithShuffleOnce_UsesShuffledOrder()
    {
        // Arrange
        string[] trackIds =
        [
            "track-001",
            "track-042",
            "track-087",
            "track-113"
        ];

        const int seed = 42;

        var expectedOrder = trackIds.ToList();
        Shuffle.Apply(expectedOrder, new Random(seed));

        // Act
        var navigator = new TrackNavigator(
            trackIds,
            ShuffleMode.Once,
            new Random(seed));

        // Assert
        foreach (var expectedTrackId in expectedOrder)
        {
            Assert.Equal(expectedTrackId, navigator.SelectedTrackId);
            navigator.Next();
        }
    }

    [Fact]
    public void Constructor_WithShuffleOff_PreservesOriginalOrder()
    {
        // Arrange
        string[] trackIds =
        [
            "track-001",
        "track-042",
        "track-087"
        ];

        var navigator = new TrackNavigator(
            trackIds,
            ShuffleMode.Off,
            new Random(42));

        // Act & Assert
        foreach (var expectedTrackId in trackIds)
        {
            Assert.Equal(expectedTrackId, navigator.SelectedTrackId);
            navigator.Next();
        }
    }

    [Fact]
    public void IsReshuffleEligible_RequiresMoreThanHalfPlayed()
    {
        // Arrange
        var navigator = new TrackNavigator(
            ["track-001", "track-002", "track-003", "track-004"],
            ShuffleMode.EveryCycle);

        // Assert: Nothing has played
        Assert.False(navigator.IsReshuffleEligible);

        // Act: Play the first track
        navigator.MarkCurrentTrackPlayed();
        Assert.False(navigator.IsReshuffleEligible);

        // Act: Play the second track (50%)
        navigator.Next();
        navigator.MarkCurrentTrackPlayed();
        Assert.False(navigator.IsReshuffleEligible);

        // Act: Play the third track (75%)
        navigator.Next();
        navigator.MarkCurrentTrackPlayed();
        Assert.True(navigator.IsReshuffleEligible);
    }

    [Theory]
    [InlineData(0, 0, ShuffleMode.EveryCycle, false)]
    [InlineData(1, 0, ShuffleMode.EveryCycle, false)]
    [InlineData(1, 1, ShuffleMode.EveryCycle, true)]
    [InlineData(5, 2, ShuffleMode.EveryCycle, false)]
    [InlineData(5, 3, ShuffleMode.EveryCycle, true)]
    [InlineData(5, 5, ShuffleMode.Off, false)]
    [InlineData(5, 5, ShuffleMode.Once, false)]
    public void IsReshuffleEligible_HandlesBoundaries(
    int trackCount,
    int playedCount,
    ShuffleMode mode,
    bool expected)
    {
        // Arrange
        var trackIds = Enumerable.Range(1, trackCount)
            .Select(i => $"track-{i:D3}")
            .ToArray();

        var navigator = new TrackNavigator(trackIds, mode);

        // Act
        for (var i = 0; i < playedCount; i++)
        {
            navigator.MarkCurrentTrackPlayed();
            navigator.Next();
        }

        // Assert
        Assert.Equal(expected, navigator.IsReshuffleEligible);
    }

    [Fact]
    public void AdvanceAfterPlayback_BeforeEnd_AdvancesNormally()
    {
        // Arrange
        var navigator = new TrackNavigator(
            ["track-001", "track-002", "track-003"],
            ShuffleMode.Off);

        // Act
        var result = navigator.AdvanceAfterPlayback();

        // Assert
        Assert.Equal(NavigationResult.Changed, result);
        Assert.Equal("track-002", navigator.SelectedTrackId);
    }

    [Fact]
    public void IsAtEndOfPlaylist_WhenEmpty_ReturnsFalse()
    {
        // Arrange
        var navigator = new TrackNavigator([]);

        // Assert
        Assert.False(navigator.IsAtEndOfPlaylist);
    }

    [Fact]
    public void IsAtEndOfPlaylist_WhenSingleTrack_ReturnsTrue()
    {
        // Arrange
        var navigator = new TrackNavigator(["track-1"]);

        // Assert
        Assert.True(navigator.IsAtEndOfPlaylist);
    }

    [Fact]
    public void IsAtEndOfPlaylist_WhenAtBeginning_ReturnsFalse()
    {
        // Arrange
        var navigator = new TrackNavigator(
            ["track-1", "track-2"]);

        // Assert
        Assert.False(navigator.IsAtEndOfPlaylist);
    }

    [Fact]
    public void IsAtEndOfPlaylist_WhenAtLastTrack_ReturnsTrue()
    {
        // Arrange
        var navigator = new TrackNavigator(
            ["track-1", "track-2", "track-3"]);

        // Act
        navigator.Next();
        navigator.Next();

        // Assert
        Assert.True(navigator.IsAtEndOfPlaylist);
    }

    [Fact]
    public void IsAtEndOfPlaylist_AfterWrapping_ReturnsFalse()
    {
        // Arrange
        var navigator = new TrackNavigator(
            ["track-1", "track-2"]);

        navigator.Next();

        // Act
        navigator.Next();

        // Assert
        Assert.False(navigator.IsAtEndOfPlaylist);
        Assert.Equal("track-1", navigator.SelectedTrackId);
    }
}
