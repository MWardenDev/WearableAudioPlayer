using WearableAudio.Core.Navigation;
using WearableAudio.Core.Playback;

namespace WearableAudio.Core.Tests.Playback;

public sealed class PlaybackCoordinatorTests
{
    [Fact]
    public void Play_WheTrackselected_SendTrackToAudioOutput()
    {
        // Arrange
        var audioOutput = new FakeAudioOutput();

        var coordinator = new PlaybackCoordinator(
            ["track-1", "track-2"],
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
        var audioOutput = new FakeAudioOutput();

        var coordinator = new PlaybackCoordinator(
            ["track-1", "track-2"],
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
        var audioOutput = new FakeAudioOutput();

        var coordinator = new PlaybackCoordinator(
            ["track-1", "track-2"],
            audioOutput);

        coordinator.Play();

        // Act
        coordinator.NextTrack();

        // Assert
        Assert.Equal("track-2", coordinator.SelectedTrackId);
        Assert.Equal("track-2", audioOutput.LastPlayedTrackId);
    }

    [Fact]
    public void NextTrack_WhenPaused_SendsPauseToAudioOutput()
    {
        // Arrange
        var audioOutput = new FakeAudioOutput();

        var coordinator = new PlaybackCoordinator(
            ["track-1", "track-2"],
            audioOutput);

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
        var audioOutput = new FakeAudioOutput();

        var coordinator = new PlaybackCoordinator(
            ["track-1", "track-2"],
            audioOutput);

        coordinator.Play();
        coordinator.Pause();

        // Act
        coordinator.NextTrack();

        //Assert
        Assert.Equal("track-2", coordinator.SelectedTrackId);
        Assert.Equal(PlaybackState.Paused, coordinator.State);
        Assert.Equal(1, audioOutput.PlayCallCount);
    }

    [Fact]
    public void Play_AfterChangingTrackWhilePaused_PlaysNeTrack()
    {
        // Arrange
        var audioOutput = new FakeAudioOutput();

        var coordinator = new PlaybackCoordinator(
            ["track-1", "track-2"],
            audioOutput);

        coordinator.Play();
        coordinator.Pause();
        coordinator.NextTrack();

        // Act
        coordinator.Play();

        // Assert
        Assert.Equal("track-2", coordinator.SelectedTrackId);
        Assert.Equal("track-2", audioOutput.LastPlayedTrackId);
        Assert.Equal(2, audioOutput.PlayCallCount);
        Assert.Equal(PlaybackState.Playing, coordinator.State);
    }


    [Fact]
    public void Play_WhenPausedOnSameTrack_ResumesPlayback()
    {
        // Arrange
        var audioOutput = new FakeAudioOutput();

        var coordinator = new PlaybackCoordinator(
            ["track-1", "track-2"],
            audioOutput);

        coordinator.Play();
        coordinator.Pause();

        // Act
        coordinator.Play();

        // Assert
        Assert.Equal(1, audioOutput.PlayCallCount);
        Assert.Equal(1, audioOutput.ResumeCallCount);
        Assert.Equal(PlaybackState.Playing, coordinator.State);
    }

    [Fact]
    public void Stop_WhenPlaying_StopsPlayback()
    {
        // Arrange
        var audioOutput = new FakeAudioOutput();

        var coordinator = new PlaybackCoordinator(
            ["track-1", "track-2"],
            audioOutput);

        coordinator.Play();

        // Act
        coordinator.Stop();

        // Assert
        Assert.Equal(PlaybackState.Stopped, coordinator.State);
        Assert.Equal(1, audioOutput.StopCallCount);
    }


    [Fact]
    public void Stop_WhenPaused_StopsPlayback()
    {
        // Arrange
        var audioOutput = new FakeAudioOutput();

        var coordinator = new PlaybackCoordinator(
            ["track-1", "track-2"],
            audioOutput);

        coordinator.Play();
        coordinator.Pause();

        // Act
        coordinator.Stop();

        // Assert
        Assert.Equal(PlaybackState.Stopped, coordinator.State);
        Assert.Equal(1, audioOutput.StopCallCount);
    }


    [Fact]
    public void Stop_WhenAlreadyStopped_DoesNotSendStopCommand()
    {
        // Arrange
        var audioOutput = new FakeAudioOutput();

        var coordinator = new PlaybackCoordinator(
            ["track-1", "track-2"],
            audioOutput);

        // Act
        coordinator.Stop();

        // Assert
        Assert.Equal(PlaybackState.Stopped, coordinator.State);
        Assert.Equal(0, audioOutput.StopCallCount);
    }


    [Fact]
    public void Play_AfterNavigatingAwayAndBackWhilePaused_RestartsTrack()
    {
        // Arrange
        var audioOutput = new FakeAudioOutput();

        var coordinator = new PlaybackCoordinator(
            ["track-1", "track-2"],
            audioOutput);

        coordinator.Play();
        coordinator.Pause();
        coordinator.NextTrack();

        // Return to the original track.
        coordinator.PreviousTrack();

        // Act
        coordinator.Play();

        // Assert
        Assert.Equal("track-1", coordinator.SelectedTrackId);
        Assert.Equal(2, audioOutput.PlayCallCount);
        Assert.Equal(0, audioOutput.ResumeCallCount);
        Assert.Equal(PlaybackState.Playing, coordinator.State);
    }

    [Fact]
    public void PreviousTrack_WhenPlaying_PlaysPreviousTrack()
    {
        // Arrange
        var audioOutput = new FakeAudioOutput();

        var coordinator = new PlaybackCoordinator(
            ["track-1", "track-2", "track-3"],
            audioOutput);

        coordinator.Play();

        // Act
        coordinator.PreviousTrack();

        // Assert
        Assert.Equal("track-3", coordinator.SelectedTrackId);
        Assert.Equal("track-3", audioOutput.LastPlayedTrackId);
        Assert.Equal(2, audioOutput.PlayCallCount);
        Assert.Equal(PlaybackState.Playing, coordinator.State);
    }

    [Fact]
    public void Constructor_WhenTrackIdsNull_ThrowsArgumentNullException()
    {
        // Arrange
        var audioOutput = new FakeAudioOutput();

        // Act
        var exception = Assert.Throws<ArgumentNullException>(
            () => new PlaybackCoordinator(null!, audioOutput));

        // Assert
        Assert.Equal("trackIds", exception.ParamName);
    }

    [Fact]
    public void Constructor_WhenAudioOutputNull_ThrowsArgumentNullException()
    {
        // Act
        var exception = Assert.Throws<ArgumentNullException>(
            () => new PlaybackCoordinator(["track-1"], null!));

        // Assert
        Assert.Equal("audioOutput", exception.ParamName);
    }

    [Fact]
    public void Constructor_WhenPlaylistEmpty_HasNoSelectedTrack()
    {
        // Arrange
        var audioOutput = new FakeAudioOutput();

        // Act
        var coordinator = new PlaybackCoordinator([], audioOutput);

        // Assert
        Assert.Null(coordinator.SelectedTrackId);
        Assert.Equal(PlaybackState.Stopped, coordinator.State);
    }

    [Fact]
    public void Play_WhenPlaylistEmpty_RemainsStopped()
    {
        // Arrange
        var audioOutput = new FakeAudioOutput();
        var coordinator = new PlaybackCoordinator([], audioOutput);

        // Act
        coordinator.Play();

        // Assert
        Assert.Equal(PlaybackState.Stopped, coordinator.State);
        Assert.Equal(0, audioOutput.PlayCallCount);
    }

    [Fact]
    public void NextTrack_WhenStopped_ChangesSelectionWithoutPlaying()
    {
        // Arrange
        var audioOutput = new FakeAudioOutput();
        var coordinator = new PlaybackCoordinator(
            ["track-1", "track-2"],
            audioOutput);

        // Act
        coordinator.NextTrack();

        // Assert
        Assert.Equal("track-2", coordinator.SelectedTrackId);
        Assert.Equal(PlaybackState.Stopped, coordinator.State);
        Assert.Equal(0, audioOutput.PlayCallCount);
    }

    [Fact]
    public void PreviousTrack_WhenStopped_ChangesSelectionWithoutPlaying()
    {
        // Arrange
        var audioOutput = new FakeAudioOutput();
        var coordinator = new PlaybackCoordinator(
            ["track-1", "track-2", "track-3"],
            audioOutput);

        // Act
        coordinator.PreviousTrack();

        // Assert
        Assert.Equal("track-3", coordinator.SelectedTrackId);
        Assert.Equal(PlaybackState.Stopped, coordinator.State);
        Assert.Equal(0, audioOutput.PlayCallCount);
    }

    [Fact]
    public void Constructor_WhenOriginalCollectionChanges_RetainsOriginalTracks()
    {
        // Arrange
        var trackIds = new List<string>
    {
        "track-1",
        "track-2"
    };

        var audioOutput = new FakeAudioOutput();
        var coordinator = new PlaybackCoordinator(
            trackIds,
            audioOutput);

        // Act
        trackIds.Clear();
        trackIds.Add("track-3");

        // Assert
        Assert.Equal("track-1", coordinator.SelectedTrackId);

        coordinator.NextTrack();

        Assert.Equal("track-2", coordinator.SelectedTrackId);

        coordinator.NextTrack();

        Assert.Equal("track-1", coordinator.SelectedTrackId);
    }

    [Fact]
    public void Play_WhenAlreadyPlaying_DoesNotRestartPlayback()
    {
        // Arrange
        var audioOutput = new FakeAudioOutput();
        var coordinator = new PlaybackCoordinator(
            ["track-1"],
            audioOutput);

        coordinator.Play();

        // Act
        coordinator.Play();

        // Assert
        Assert.Equal(PlaybackState.Playing, coordinator.State);
        Assert.Equal(1, audioOutput.PlayCallCount);
        Assert.Equal(0, audioOutput.ResumeCallCount);
        Assert.Equal("track-1", audioOutput.LastPlayedTrackId);
    }
}
