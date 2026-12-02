using Carillon.Services;
using Stream = System.IO.Stream;

namespace Carillon.Android.Audio;

public class AndroidAudioManager : IAudioManager
{

    public IAudioPlayer CreatePlayer(Stream stream)
    {
        return new AndroidAudioPlayer(stream);
    }
}