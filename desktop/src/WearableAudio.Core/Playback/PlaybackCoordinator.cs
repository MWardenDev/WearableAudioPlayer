using System.Diagnostics.Tracing;
using WearableAudio.Core.Audio;
using WearableAudio.Core.Navigation;

namespace WearableAudio.Core.Playback;

public sealed class PlaybackCoordinator
{
    private readonly TrackNavigator _navigator;
    private readonly PlaybackController _controller;
    private readonly IAudioOutput _audioOutput;
    public PlaybackState State => _controller.State;
    private string? _lastOutputTrackId;

    public PlaybackCoordinator(
        TrackNavigator navigator,
        IAudioOutput audioOutput)
    {
        _navigator = navigator
            ?? throw new ArgumentNullException(nameof(navigator));

        _audioOutput = audioOutput
            ?? throw new ArgumentNullException(nameof(audioOutput));

        _controller = new PlaybackController(_navigator);
    }


    public void Play()
    {
        if (_navigator.SelectedTrackId is not { } trackId)
        {
            return;
        }

        var previousState = _controller.State;

        _controller.Play();

        if (previousState == PlaybackState.Paused &&
            _lastOutputTrackId == trackId)
        {
            _audioOutput.Resume();
        }
        else if (previousState != PlaybackState.Playing)
        {
            _audioOutput.Play(trackId);
            _lastOutputTrackId = trackId;
        }
    }


    public void NextTrack()
    {
        var result = _navigator.Next();

        if (result == NavigationResult.Changed &&
            _controller.State == PlaybackState.Playing &&
            _navigator.SelectedTrackId is { } trackId)
        {
            _audioOutput.Play(trackId);
            _lastOutputTrackId = trackId;
        }
    }

    public void Pause()
    {
        if (_controller.State != PlaybackState.Playing)
        {
            return;
        }

        _controller.Pause();
        _audioOutput.Pause();
    }
}
