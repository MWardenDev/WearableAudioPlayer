using WearableAudio.Core.Navigation;
using WearableAudio.Core.Playback;
using Xunit.Sdk;

namespace WearableAudio.Core.Tests.Playback;

public sealed class PlaybackControllerTests
{
    [Fact]
    public void NewController_StartsStopped()
    {
        // Arrange
        var controller = CreateController();

        // Act
        var state = controller.State;

        // Assert
        Assert.Equal(PlaybackState.Stopped, state);
    }


    [Fact]
    public void Play_WhenStopped_ChangesStateToPlaying()
    {
        // Arrange
        var controller = CreateController();

        // Act
        controller.Play();

        // Assert
        Assert.Equal(PlaybackState.Playing, controller.State);
    }


    [Fact]
    public void Pause_WhenPlaying_ChangesStateToPaused()
    {
        // Arrange
        var controller = CreateController();
        controller.Play();

        // Act
        controller.Pause();

        // Assert
        Assert.Equal(PlaybackState.Paused, controller.State);
    }


    [Fact]
    public void Pause_WhenAlreadyPaused_RemainsPaused()
    {
        // Arrange
        var controller = CreateController();
        controller.Play();
        controller.Pause();

        // Act
        controller.Pause();

        // Assert
        Assert.Equal(PlaybackState.Paused, controller.State);
    }

    [Fact]
    public void Pause_WhenStopped_RemainsStopped()
    {
        // Arrange
        var controller = CreateController();

        // Act
        controller.Pause();

        // Assert
        Assert.Equal(PlaybackState.Stopped, controller.State);
    }

    [Fact]
    public void Stop_WhenPlaying_ChangesStateToStopped()
    {
        // Arrange
        var controller = CreateController();
        controller.Play();

        // Act
        controller.Stop();

        // Assert
        Assert.Equal(PlaybackState.Stopped, controller.State);
    }

    [Fact]
    public void Stop_WhenPaused_ChangesStateToStopped()
    {
        // Arrange
        var controller = CreateController();
        controller.Play();
        controller.Pause();

        // Act
        controller.Stop();

        // Assert
        Assert.Equal(PlaybackState.Stopped, controller.State);
    }

    [Fact]
    public void Stop_WhenAlreadyStopped_RemainsStopped()
    {
        // Arrange
        var controller = CreateController();

        // Act
        controller.Stop();

        // Assert
        Assert.Equal(PlaybackState.Stopped, controller.State);
    }

    [Fact]
    public void Play_WhenPaused_ChangesStateToPlaying()
    {
        // Arrange
        var controller = CreateController();
        controller.Play();
        controller.Pause();

        // Act
        controller.Play();

        // Assert
        Assert.Equal(PlaybackState.Playing, controller.State);
    }

    [Fact]
    public void Play_WhenAlreadyPlaying_RemainsPlaying()
    {
        // Arrange
        var controller = CreateController();
        controller.Play();

        // Act
        controller.Play();

        // Assert
        Assert.Equal(PlaybackState.Playing, controller.State);
    }


    [Fact]
    public void Play_WhenNoTracks_RemainsStopped()
    {
        // Arrange
        var navigator = new TrackNavigator(Array.Empty<string>());
        var controller = new PlaybackController(navigator);

        // Act
        controller.Play();

        // Assert
        Assert.Equal(PlaybackState.Stopped, controller.State);
    }


    [Fact]
    public void Play_WhenTrackSelected_ChangesStateToPlaying()
    {
        // Arrange
        var navigator = new TrackNavigator(["track-1", "track-2"]);
        var controller = new PlaybackController(navigator);

        // Act
        controller.Play();

        // Assert
        Assert.Equal(PlaybackState.Playing, controller.State);
    }


    [Fact]
    public void NextTrack_WhenStopped_DoesNotStartPlayback()
    {
        // Arrange
        var navigator = new TrackNavigator(["track-1", "track-2"]);
        var controller = new PlaybackController(navigator);

        // Act
        navigator.Next();

        // Assert
        Assert.Equal("track-2", navigator.SelectedTrackId);
        Assert.Equal(PlaybackState.Stopped, controller.State);
    }


    [Fact]
    public void NextTrack_WhenPlaying_RemainsPlaying()
    {
        // Arrange
        var navigator = new TrackNavigator(["track-1", "track-2"]);
        var controller = new PlaybackController(navigator);
        controller.Play();

        // Act
        navigator.Next();

        // Assert
        Assert.Equal("track-2", navigator.SelectedTrackId);
        Assert.Equal(PlaybackState.Playing, controller.State);
    }


    [Fact]
    public void NextTrack_WhenPaused_RemainsPaused()
    {
        // Arrange
        var navigator = new TrackNavigator(["track-1", "track-2"]);
        var controller = new PlaybackController(navigator);

        controller.Play();
        controller.Pause();

        // Act
        navigator.Next();

        // Assert
        Assert.Equal("track-2", navigator.SelectedTrackId);
        Assert.Equal(PlaybackState.Paused, controller.State);
    }


    private static PlaybackController CreateController()
    {
        var navigator = new TrackNavigator(["track-1"]);
        return new PlaybackController(navigator);
    }
}
