using System;
using System.IO;
using AVFoundation;
using Carillon.Services;
using Foundation;

namespace Carillon.Apple.Audio;

public class AppleAudioPlayer : IAudioPlayer
{
    private readonly AVAudioPlayer _player;
    private readonly string _filePath;

    public bool IsPlaying
    {
        get => _player.NumberOfLoops == -1;
        set => _player.NumberOfLoops = value ? -1 : 0;
    }

    public AppleAudioPlayer(Stream stream)
    {
        _filePath = Path.Combine(
            Path.GetTempPath(),
            $"{Guid.NewGuid()}.mp3"
        );

        using (var file = File.Create(_filePath))
        {
            stream.CopyTo(file);
        }

        var url = NSUrl.FromFilename(_filePath);

        _player = AVAudioPlayer.FromUrl(url)?? throw new Exception("AVAudioPlayer initialization failed");

        if (!_player.PrepareToPlay())
            throw new Exception("Unable to prepare audio player.");
    }

    public void Play()
    {
        bool success = _player.Play();

        if (!success)
            throw new Exception("Audio playback failed");
    }

    public void Dispose()
    {
        _player.Stop();
        _player.Dispose();

        if (File.Exists(_filePath))
            File.Delete(_filePath);
    }
}