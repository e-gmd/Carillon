using System.IO;

namespace Carillon.Services;

public interface IAudioManager
{
    IAudioPlayer CreatePlayer(Stream stream);
}

