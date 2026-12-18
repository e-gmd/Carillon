using System.IO;
using Carillon.Services;
using LibVLCSharp.Shared;

public class VlcAudioPlayer : IAudioPlayer
{
    private readonly MediaPlayer _player;
    private readonly Media _media;
    private readonly StreamMediaInput _mediaInput;
    private readonly Stream _stream;

    public bool IsPlaying { get; set; }

    public VlcAudioPlayer(LibVLC libVLC, Stream stream)
    {
        _stream = stream;

        _mediaInput = new StreamMediaInput(stream);
        _media = new Media(libVLC, _mediaInput);
       
        _player = new MediaPlayer(libVLC);

        _player.EndReached += (_, _) =>
        {
            if (IsPlaying)
                _player.Play(_media);
        };
    }

    public void Play()
    {
        _player.Play(_media);
        
    }

    public void Dispose()
    {
        _player.Stop();
        _player.Dispose();
        _media.Dispose();
        _mediaInput.Dispose();
        _stream.Dispose();
    }
}