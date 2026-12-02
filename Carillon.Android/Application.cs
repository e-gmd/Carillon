using Android.App;
using Android.Runtime;
using Avalonia;
using Avalonia.Android;
using Carillon.Android.Audio;
using Carillon.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Carillon.Android
{
    [Application]
    public class Application : AvaloniaAndroidApplication<App>
    {
        protected Application(nint javaReference, JniHandleOwnership transfer) : base(javaReference, transfer)
        {
        }
        
        protected override AppBuilder CustomizeAppBuilder(AppBuilder builder)
        {
            App.ConfigurePlatformServices = services =>
            {
                services.AddSingleton<IAudioManager, AndroidAudioManager>();
            };
            
            return base.CustomizeAppBuilder(builder)
            .WithInterFont();
        }
    }
}
