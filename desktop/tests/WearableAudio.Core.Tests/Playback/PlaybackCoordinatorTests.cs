using WearableAudio.Core.Navigation;
using WearableAudio.Core.Playback;

namespace WearableAudio.Core.Tests.Playback;

public sealed class PlaybackCoordinatorTests
{
    [Fact]
    public void Play_WheTrackselected_SendTrackToAudioOutput()
    {
        // Arrange
        var navigator = new TrackNavigator(["track-1", "track-2"]);
        var controller = new PlaybackController(navigator);
        var audioOutput = new FakeAudioOutput();

        var coordinator = new PlaybackCoordinator(
            navigator,
            audioOutput);

        // Act
        coordinator.Play();

        // Assert
        Assert.Equal("track-1", audioOutput.LastPlayedTrackId);
    }


    [Fact]
    public void Play_WithCoordinatorOwnedController_PlaysSelectedTrack()
    {
        // Arrange
        var navigator = new TrackNavigator(["track-1"]);
        var audioOutput = new FakeAudioOutput();

        var coordinator = new PlaybackCoordinator(
            navigator,
            audioOutput);

        // Act
        coordinator.Play();

        // Assert
        Assert.Equal("track-1", audioOutput.LastPlayedTrackId);
    }

    [Fact]
    public void NextTrack_WhenPlaying_PlaysNextTrack()
    {
        // Arrange
        var navigator = new TrackNavigator(["track-1", "track-2"]);
        var audioOutput = new FakeAudioOutput();
        var coordinator = new PlaybackCoordinator(navigator, audioOutput);

        coordinator.Play();

        // Act
        coordinator.NextTrack();

        // Assert
        Assert.Equal("track-2", navigator.SelectedTrackId);
        Assert.Equal("track-2", audioOutput.LastPlayedTrackId);
    }

    [Fact]
    public void NextTrack_WhenPaused_SendsPauseToAudioOutput()
    {
        // Arrange
        var navigator = new TrackNavigator(["track-1", "track-2"]);
        var audioOutput = new FakeAudioOutput();
        var coordinator = new PlaybackCoordinator(navigator, audioOutput);

        coordinator.Play();

        // Act
        coordinator.Pause();

        //Assert
        Assert.Equal(1, audioOutput.PlayCallCount);
        Assert.Equal(1, audioOutput.PauseCallCount);
        Assert.Equal(PlaybackState.Paused, coordinator.State);
    }

    [Fact]
    public void NextTrack_WhenPaused_ChangeSelectionWithoutPlaying()
    {
        // Arrange
        var navigator = new TrackNavigator(["track-1", "track-2"]);
        var audioOutput = new FakeAudioOutput();
        var coordinator = new PlaybackCoordinator(navigator, audioOutput);

        coordinator.Play();
        coordinator.Pause();

        // Act
        coordinator.NextTrack();

        //Assert
        Assert.Equal("track-2", navigator.SelectedTrackId);
        Assert.Equal(PlaybackState.Paused, coordinator.State);
        Assert.Equal(1, audioOutput.PlayCallCount);
    }

    [Fact]
    public void Play_AfterChangingTrackWhilePaused_PlaysNeTrack()
    {
        // Arrange
        var navigator = new TrackNavigator(["track-1", "track-2"]);
        var audioOutput = new FakeAudioOutput();
        var coordinator = new PlaybackCoordinator(navigator, audioOutput);

        coordinator.Play();
        coordinator.Pause();
        coordinator.NextTrack();

        // Act
        coordinator.Play();

        // Assert
        Assert.Equal("track-2", navigator.SelectedTrackId);
        Assert.Equal("track-2", audioOutput.LastPlayedTrackId);
        Assert.Equal(2, audioOutput.PlayCallCount);
        Assert.Equal(PlaybackState.Playing, coordinator.State);
    }


    [Fact]
    public void Play_WhenPausedOnSameTrack_ResumesPlayback()
    {
        // Arrange
        var navigator = new TrackNavigator(["track-1"]);
        var audioOutput = new FakeAudioOutput();
        var coordinator = new PlaybackCoordinator(navigator, audioOutput);

        coordinator.Play();
        coordinator.Pause();

        // Act
        coordinator.Play();

        // Assert
        Assert.Equal(1, audioOutput.PlayCallCount);
        Assert.Equal(1, audioOutput.ResumeCallCount);
        Assert.Equal(PlaybackState.Playing, coordinator.State);
    }


}
