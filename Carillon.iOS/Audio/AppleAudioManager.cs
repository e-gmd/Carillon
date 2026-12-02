using System.IO;
using AVFoundation;
using Carillon.Services;

namespace Carillon.Apple.Audio;

public class AppleAudioManager : IAudioManager
{
    public IAudioPlayer CreatePlayer(Stream stream)
    {
        return new AppleAudioPlayer(stream);
    }
}