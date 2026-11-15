using WearableAudio.Core.Navigation;

namespace WearableAudio.Core.Playback;

public sealed class PlaybackController
{
    private readonly TrackNavigator _navigator;
    public PlaybackState State { get; private set; } = PlaybackState.Stopped;

    public PlaybackController(TrackNavigator navigator)
    {
        _navigator = navigator
            ?? throw new ArgumentNullException(nameof(navigator));
    }

    public void Play()
    {
        if (_navigator.SelectedTrackId is null)
        {
            return;
        }

        State = PlaybackState.Playing;
    }

    public void Pause()
    {
        if (State == PlaybackState.Playing)
            State = PlaybackState.Paused;
    }

    public void Stop()
    {
        State = PlaybackState.Stopped;
    }
}
