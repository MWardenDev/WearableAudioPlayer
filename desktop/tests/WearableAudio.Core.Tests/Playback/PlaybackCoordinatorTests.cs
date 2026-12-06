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

    [Fact]
    public void Play_WhenStopped_CreatesPlaybackId()
    {
        // Arrange
        var audioOutput = new FakeAudioOutput();

        var coordinator = new PlaybackCoordinator(
            ["track-1", "track-2"],
            audioOutput);

        // Act
        coordinator.Play();

        // Assert
        Assert.NotNull(audioOutput.LastPlaybackId);
        Assert.NotEqual(Guid.Empty, audioOutput.LastPlaybackId.Value);
    }

    [Fact]
    public void Play_WhenResuming_PreservesPlaybackId()
    {
        // Arrange
        var audioOutput = new FakeAudioOutput();

        var coordinator = new PlaybackCoordinator(
            ["track-1", "track-2"],
            audioOutput);

        coordinator.Play();

        var originalPlaybackId = audioOutput.LastPlaybackId;

        coordinator.Pause();

        // Act
        coordinator.Play();

        // Assert
        Assert.NotNull(originalPlaybackId);
        Assert.Equal(originalPlaybackId, audioOutput.LastPlaybackId);
        Assert.Equal(1, audioOutput.PlayCallCount);
        Assert.Equal(1, audioOutput.ResumeCallCount);
    }

    [Fact]
    public void NextTrack_WhenPlaying_CreatesNewPlaybackId()
    {
        // Arrange
        var audioOutput = new FakeAudioOutput();

        var coordinator = new PlaybackCoordinator(
            ["track-1", "track-2"],
            audioOutput);

        coordinator.Play();

        var originalPlaybackId = audioOutput.LastPlaybackId;

        // Act
        coordinator.NextTrack();

        // Assert
        Assert.NotNull(originalPlaybackId);
        Assert.NotNull(audioOutput.LastPlaybackId);
        Assert.NotEqual(originalPlaybackId, audioOutput.LastPlaybackId);
        Assert.Equal("track-2", audioOutput.LastPlayedTrackId);
    }

    [Fact]
    public void PreviousTrack_WhenReturningToOriginalTrack_CreatesNewPlaybackId()
    {
        // Arrange
        var audioOutput = new FakeAudioOutput();

        var coordinator = new PlaybackCoordinator(
            ["track-1", "track-2"],
            audioOutput);

        coordinator.Play();

        var originalPlaybackId = audioOutput.LastPlaybackId;

        coordinator.NextTrack();

        var secondPlaybackId = audioOutput.LastPlaybackId;

        // Act
        coordinator.PreviousTrack();

        // Assert
        Assert.Equal("track-1", audioOutput.LastPlayedTrackId);
        Assert.NotNull(audioOutput.LastPlaybackId);
        Assert.NotEqual(originalPlaybackId, audioOutput.LastPlaybackId);
        Assert.NotEqual(secondPlaybackId, audioOutput.LastPlaybackId);
        Assert.Equal(3, audioOutput.PlayCallCount);
    }

    [Fact]
    public void Play_AfterStopping_CreatesNewPlaybackId()
    {
        // Arrange
        var audioOutput = new FakeAudioOutput();

        var coordinator = new PlaybackCoordinator(
            ["track-1", "track-2"],
            audioOutput);

        coordinator.Play();

        var originalPlaybackId = audioOutput.LastPlaybackId;

        coordinator.Stop();

        // Act
        coordinator.Play();

        // Assert
        Assert.NotNull(originalPlaybackId);
        Assert.NotNull(audioOutput.LastPlaybackId);
        Assert.NotEqual(originalPlaybackId, audioOutput.LastPlaybackId);
        Assert.Equal("track-1", audioOutput.LastPlayedTrackId);
        Assert.Equal(2, audioOutput.PlayCallCount);
    }

    [Fact]
    public void TrackCompleted_WhenPlaying_PlaysNextTrack()
    {
        // Arrange
        var audioOutput = new FakeAudioOutput();

        var coordinator = new PlaybackCoordinator(
            ["track-1", "track-2", "track-3"],
            audioOutput);

        coordinator.Play();

        var playbackId = audioOutput.LastPlaybackId!.Value;

        // Act
        audioOutput.CompleteTrack(playbackId);

        // Assert
        Assert.Equal("track-2", coordinator.SelectedTrackId);
        Assert.Equal("track-2", audioOutput.LastPlayedTrackId);
        Assert.Equal(PlaybackState.Playing, coordinator.State);
        Assert.Equal(2, audioOutput.PlayCallCount);
        Assert.NotNull(audioOutput.LastPlaybackId);
        Assert.NotEqual(playbackId, audioOutput.LastPlaybackId.Value);
    }

    [Fact]
    public void TrackCompleted_WhenStopped_DoesNotAdvance()
    {
        // Arrange
        var audioOutput = new FakeAudioOutput();

        var coordinator = new PlaybackCoordinator(
            ["track-1", "track-2"],
            audioOutput);

        coordinator.Play();

        var playbackId = audioOutput.LastPlaybackId!.Value;

        coordinator.Stop();

        // Act
        audioOutput.CompleteTrack(playbackId);

        // Assert
        Assert.Equal("track-1", coordinator.SelectedTrackId);
        Assert.Equal(PlaybackState.Stopped, coordinator.State);
        Assert.Equal(1, audioOutput.PlayCallCount);
    }

    [Fact]
    public void TrackCompleted_WhenPlaybackIdIsOutdated_DoesNotAdvance()
    {
        // Arrange
        var audioOutput = new FakeAudioOutput();

        var coordinator = new PlaybackCoordinator(
            ["track-1", "track-2"],
            audioOutput);

        coordinator.Play();

        var originalPlaybackId =
            audioOutput.LastPlaybackId!.Value;

        coordinator.NextTrack();
        coordinator.PreviousTrack();

        var currentPlaybackId =
            audioOutput.LastPlaybackId;

        // Act
        audioOutput.CompleteTrack(originalPlaybackId);

        // Assert
        Assert.Equal("track-1", coordinator.SelectedTrackId);
        Assert.Equal("track-1", audioOutput.LastPlayedTrackId);
        Assert.Equal(currentPlaybackId, audioOutput.LastPlaybackId);
        Assert.Equal(PlaybackState.Playing, coordinator.State);
        Assert.Equal(3, audioOutput.PlayCallCount);
    }

    [Fact]
    public void TrackCompleted_WhenNotificationIsDuplicated_AdvancesOnlyOnce()
    {
        // Arrange
        var audioOutput = new FakeAudioOutput();

        var coordinator = new PlaybackCoordinator(
            ["track-1", "track-2", "track-3"],
            audioOutput);

        coordinator.Play();

        var playbackId = audioOutput.LastPlaybackId!.Value;

        // Act
        audioOutput.CompleteTrack(playbackId);
        audioOutput.CompleteTrack(playbackId);

        // Assert
        Assert.Equal("track-2", coordinator.SelectedTrackId);
        Assert.Equal("track-2", audioOutput.LastPlayedTrackId);
        Assert.Equal(PlaybackState.Playing, coordinator.State);
        Assert.Equal(2, audioOutput.PlayCallCount);
    }

    [Fact]
    public void TrackCompleted_WhenLastTrackPlaying_PlaysFirstTrack()
    {
        // Arrange
        var audioOutput = new FakeAudioOutput();

        var coordinator = new PlaybackCoordinator(
            ["track-1", "track-2"],
            audioOutput);

        coordinator.Play();
        coordinator.NextTrack();

        var playbackId = audioOutput.LastPlaybackId!.Value;

        // Act
        audioOutput.CompleteTrack(playbackId);

        // Assert
        Assert.Equal("track-1", coordinator.SelectedTrackId);
        Assert.Equal("track-1", audioOutput.LastPlayedTrackId);
        Assert.Equal(PlaybackState.Playing, coordinator.State);
        Assert.Equal(3, audioOutput.PlayCallCount);
        Assert.NotEqual(playbackId, audioOutput.LastPlaybackId);
    }

    [Fact]
    public void TrackCompleted_WhenPlaylistHasOneTrack_RestartsTrack()
    {
        // Arrange
        var audioOutput = new FakeAudioOutput();

        var coordinator = new PlaybackCoordinator(
            ["track-1"],
            audioOutput);

        coordinator.Play();

        var playbackId = audioOutput.LastPlaybackId!.Value;

        // Act
        audioOutput.CompleteTrack(playbackId);

        // Assert
        Assert.Equal("track-1", coordinator.SelectedTrackId);
        Assert.Equal("track-1", audioOutput.LastPlayedTrackId);
        Assert.Equal(PlaybackState.Playing, coordinator.State);
        Assert.Equal(2, audioOutput.PlayCallCount);
        Assert.NotNull(audioOutput.LastPlaybackId);
        Assert.NotEqual(playbackId, audioOutput.LastPlaybackId.Value);
    }

    [Fact]
    public void TrackCompleted_WhenPlaylistEmpty_RemainsStopped()
    {
        // Arrange
        var audioOutput = new FakeAudioOutput();

        var coordinator = new PlaybackCoordinator(
            [],
            audioOutput);

        // Act
        audioOutput.CompleteTrack(Guid.NewGuid());

        // Assert
        Assert.Null(coordinator.SelectedTrackId);
        Assert.Equal(PlaybackState.Stopped, coordinator.State);
        Assert.Equal(0, audioOutput.PlayCallCount);
    }

    [Fact]
    public void TrackCompleted_WhenPaused_AdvancesWithoutPlaying()
    {
        // Arrange
        var audioOutput = new FakeAudioOutput();

        var coordinator = new PlaybackCoordinator(
            ["track-1", "track-2"],
            audioOutput);

        coordinator.Play();

        var playbackId = audioOutput.LastPlaybackId!.Value;

        coordinator.Pause();

        // Act
        audioOutput.CompleteTrack(playbackId);

        // Assert
        Assert.Equal("track-2", coordinator.SelectedTrackId);
        Assert.Equal("track-1", audioOutput.LastPlayedTrackId);
        Assert.Equal(PlaybackState.Paused, coordinator.State);
        Assert.Equal(1, audioOutput.PlayCallCount);
        Assert.Equal(1, audioOutput.PauseCallCount);
    }

    [Fact]
    public void Play_AfterTrackCompletesWhilePaused_StartsNextTrack()
    {
        // Arrange
        var audioOutput = new FakeAudioOutput();

        var coordinator = new PlaybackCoordinator(
            ["track-1", "track-2"],
            audioOutput);

        coordinator.Play();

        var playbackId = audioOutput.LastPlaybackId!.Value;

        coordinator.Pause();
        audioOutput.CompleteTrack(playbackId);

        // Act
        coordinator.Play();

        // Assert
        Assert.Equal("track-2", coordinator.SelectedTrackId);
        Assert.Equal("track-2", audioOutput.LastPlayedTrackId);
        Assert.Equal(PlaybackState.Playing, coordinator.State);
        Assert.Equal(2, audioOutput.PlayCallCount);
        Assert.Equal(0, audioOutput.ResumeCallCount);
        Assert.NotNull(audioOutput.LastPlaybackId);
        Assert.NotEqual(playbackId, audioOutput.LastPlaybackId.Value);
    }

    [Fact]
    public void TrackCompleted_AfterNextTrackWhilePaused_DoesNotAdvance()
    {
        // Arrange
        var audioOutput = new FakeAudioOutput();

        var coordinator = new PlaybackCoordinator(
            ["track-1", "track-2", "track-3"],
            audioOutput);

        coordinator.Play();

        var playbackId = audioOutput.LastPlaybackId!.Value;

        coordinator.Pause();
        coordinator.NextTrack();

        // Act
        audioOutput.CompleteTrack(playbackId);

        // Assert
        Assert.Equal("track-2", coordinator.SelectedTrackId);
        Assert.Equal(PlaybackState.Paused, coordinator.State);
        Assert.Equal(1, audioOutput.PlayCallCount);
    }

    [Fact]
    public void TrackCompleted_AfterPreviousTrackWhilePaused_DoesNotAdvance()
    {
        // Arrange
        var audioOutput = new FakeAudioOutput();

        var coordinator = new PlaybackCoordinator(
            ["track-1", "track-2", "track-3"],
            audioOutput);

        coordinator.Play();

        var playbackId = audioOutput.LastPlaybackId!.Value;

        coordinator.Pause();
        coordinator.PreviousTrack();

        // Act
        audioOutput.CompleteTrack(playbackId);

        // Assert
        Assert.Equal("track-3", coordinator.SelectedTrackId);
        Assert.Equal(PlaybackState.Paused, coordinator.State);
        Assert.Equal(1, audioOutput.PlayCallCount);
    }

    [Fact]
    public void TrackCompleted_WhenPausedAndDuplicated_AdvancesOnlyOnce()
    {
        // Arrange
        var audioOutput = new FakeAudioOutput();

        var coordinator = new PlaybackCoordinator(
            ["track-1", "track-2", "track-3"],
            audioOutput);

        coordinator.Play();

        var playbackId = audioOutput.LastPlaybackId!.Value;

        coordinator.Pause();

        // Act
        audioOutput.CompleteTrack(playbackId);
        audioOutput.CompleteTrack(playbackId);

        // Assert
        Assert.Equal("track-2", coordinator.SelectedTrackId);
        Assert.Equal(PlaybackState.Paused, coordinator.State);
        Assert.Equal(1, audioOutput.PlayCallCount);
    }
}
