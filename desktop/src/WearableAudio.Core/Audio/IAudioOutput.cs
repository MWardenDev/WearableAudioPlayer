using System.Diagnostics.Tracing;

namespace WearableAudio.Core.Audio;

public interface IAudioOutput
{
    event Action<Guid>? TrackCompleted;

    void Play(string trackId, Guid playbackId);
    void Resume();
    void Pause();
    void Stop();
}
