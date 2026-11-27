namespace WearableAudio.Core.Audio;

public interface IAudioOutput
{
    void Play(string trackId);
    void Resume();
    void Pause();
    void Stop();
}
