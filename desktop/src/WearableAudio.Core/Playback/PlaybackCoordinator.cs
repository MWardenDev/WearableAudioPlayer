using WearableAudio.Core.Audio;
using WearableAudio.Core.Navigation;

namespace WearableAudio.Core.Playback;

public sealed class PlaybackCoordinator
{
    private readonly TrackNavigator _navigator;
    private readonly PlaybackController _controller;
    private readonly IAudioOutput _audioOutput;
    public PlaybackState State => _controller.State;
    public string? SelectedTrackId =>
        _navigator.SelectedTrackId;
    private string? _lastOutputTrackId;
    private bool _canResume;
    private Guid? _activePlaybackId;

    public PlaybackCoordinator(
        IEnumerable<string> trackIds,
        IAudioOutput audioOutput,
        ShuffleMode shuffleMode = ShuffleMode.Off,
        Random? random = null)
    {
        ArgumentNullException.ThrowIfNull(trackIds);

        _audioOutput = audioOutput
            ?? throw new ArgumentNullException(nameof(audioOutput));

        _navigator = new TrackNavigator(
            trackIds,
            shuffleMode,
            random);

        _controller = new PlaybackController(_navigator);

        _audioOutput.TrackCompleted += OnTrackCompleted;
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
            _canResume &&
            _lastOutputTrackId == trackId)
        {
            _audioOutput.Resume();
        }
        else if (previousState != PlaybackState.Playing)
        {
            StartPlayback(trackId);
        }

        _canResume = false;
    }

    public void NextTrack()
    {
        var result = _navigator.Next();

        if (result == NavigationResult.Changed)
        {
            _canResume = false;
            _activePlaybackId = null;
        }

        if (result == NavigationResult.Changed &&
            _controller.State == PlaybackState.Playing &&
            _navigator.SelectedTrackId is { } trackId)
        {
            StartPlayback(trackId);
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

        _canResume = true;
    }

    public void Stop()
    {
        if (_controller.State == PlaybackState.Stopped) { return; }

        _canResume = false;
        _activePlaybackId = null;

        _controller.Stop();
        _audioOutput.Stop();
    }

    public void PreviousTrack()
    {
        var result = _navigator.Previous();

        if (result == NavigationResult.Changed)
        {
            _canResume = false;
            _activePlaybackId = null;
        }

        if (result == NavigationResult.Changed &&
            _controller.State == PlaybackState.Playing &&
            _navigator.SelectedTrackId is { } trackId)
        {
            StartPlayback(trackId);
        }
    }

    public void StartPlayback(string trackId)
    {
        var playbackId = Guid.NewGuid();

        _activePlaybackId = playbackId;
        _lastOutputTrackId = trackId;

        _audioOutput.Play(trackId, playbackId);
    }

    private void OnTrackCompleted(Guid playbackId)
    {
        if (_controller.State == PlaybackState.Stopped) { return; }

        if (_activePlaybackId != playbackId) { return; }

        _activePlaybackId = null;
        _canResume = false;

        _navigator.Next();

        if (_navigator.SelectedTrackId is not { } trackId)
        {
            _controller.Stop();
            return;
        }

        if (_controller.State == PlaybackState.Playing) { StartPlayback(trackId); }
    }
}
