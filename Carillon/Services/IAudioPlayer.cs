namespace Carillon.Services;

public interface IAudioPlayer
{
    bool IsPlaying { get; set; }
    void Play();
    void Dispose();
}