using System;
using System.IO;
using Android.Media;
using Carillon.Services;
using Stream = System.IO.Stream;

public class AndroidAudioPlayer : IAudioPlayer, IDisposable
{
    private readonly MediaPlayer _player;
    private readonly string _filePath;
    public bool IsPlaying
    {
        get => _player.Looping;
        set => _player.Looping = value;
    }

    public AndroidAudioPlayer(Stream stream)
    {
        // MediaPlayer ne lit pas directement un System.IO.Stream.
        // On copie donc le flux dans un fichier temporaire.
        var cacheDir = Android.App.Application.Context.CacheDir!.AbsolutePath;

        _filePath = Path.Combine(cacheDir, $"{Guid.NewGuid()}.mp3");

        using (var file = File.Create(_filePath))
        {
            stream.CopyTo(file);
        }

        _player = new MediaPlayer();
        _player.SetDataSource(_filePath);
        _player.Prepare();
        _player.Error += (_, e) =>
        {
            Android.Util.Log.Error("CarillonAudio", e.ToString());
        };
    }

    public void Play()
    {
        _player.Start();
        Android.Util.Log.Info(
            "CarillonAudio",
            $"Playing: {_player.IsPlaying}"
        );
    }

    public void Dispose()
    {
        _player.Release();
        _player.Dispose();

        if (File.Exists(_filePath))
            File.Delete(_filePath);
    }
    
    
    
    
}