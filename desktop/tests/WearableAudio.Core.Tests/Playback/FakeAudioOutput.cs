
using WearableAudio.Core.Audio;

namespace WearableAudio.Core.Tests.Playback;

internal sealed class FakeAudioOutput : IAudioOutput
{
    public string? LastPlayedTrackId { get; private set; }

    public int PlayCallCount { get; private set; }

    public int PauseCallCount { get; private set; }

    public int ResumeCallCount { get; private set; }

    public int StopCallCount { get; private set; }

    public void Play(string trackId)
    {
        LastPlayedTrackId = trackId;
        PlayCallCount++;
    }

    public void Pause()
    {
        PauseCallCount++;
    }

    public void Stop()
    {
        StopCallCount++;
    }

    public void Resume()
    {
        ResumeCallCount++;
    }
}
