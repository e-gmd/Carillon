using Carillon.Apple.Audio;
using Carillon.Services;
using Microsoft.Extensions.DependencyInjection;
using UIKit;

namespace Carillon.iOS;

public class Application
{
    // This is the main entry point of the application.
    static void Main(string[] args)
    {
        App.ConfigurePlatformServices = services =>
        {
            services.AddSingleton<IAudioManager, AppleAudioManager>();
        };
        
        UIApplication.Main(args, null, typeof(AppDelegate));
        
        
        
    }
}
