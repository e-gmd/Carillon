using System;
using System.IO;
using Carillon.Services;
using LibVLCSharp.Shared;

namespace Carillon.Desktop.Audio;

public class VlcAudioManager : IAudioManager, IDisposable
{
    private readonly LibVLC _libVLC;

    public VlcAudioManager()
    {
        Core.Initialize();
        _libVLC = new LibVLC();
    }

    public IAudioPlayer CreatePlayer(Stream stream)
    {
        return new VlcAudioPlayer(_libVLC, stream);
    }

    public void Dispose()
    {
        _libVLC.Dispose();
    }
}