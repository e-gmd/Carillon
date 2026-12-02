using System;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

using Carillon.Services;
using Carillon.ViewModels;
using Carillon.Views;

namespace Carillon;

public partial class App : Application
{
    public static IServiceProvider Services { get; private set; } = null!;

    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);

#if DEBUG
        this.AttachDeveloperTools();
#endif
    }
    
    public static Action<IServiceCollection>? ConfigurePlatformServices { get; set; }
    private IServiceProvider? _serviceProvider;

    public override void OnFrameworkInitializationCompleted()
    {
        var services = new ServiceCollection();

        // Services
        services.AddSingleton<AlarmService>();
        services.AddSingleton<AlarmScheduler>();

        // ViewModels
        services.AddTransient<SirenViewModel>();
        services.AddTransient<TimerViewModel>();
        services.AddTransient<MainViewModel>();

        // Views
        services.AddTransient<SirenView>();
        services.AddTransient<MainView>();
        services.AddTransient<MainWindow>();
        
        // Services spécifiques à la plateforme
        ConfigurePlatformServices?.Invoke(services);

        _serviceProvider = services.BuildServiceProvider();

#if DEBUG
        services.AddLogging(logging =>
        {
            logging.AddDebug();
        });
#endif

        Services = services.BuildServiceProvider();

        if (ApplicationLifetime is
            IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.MainWindow =
                Services.GetRequiredService<MainWindow>();
        }
        else if (ApplicationLifetime is
                 ISingleViewApplicationLifetime singleView)
        {
            singleView.MainView =
                Services.GetRequiredService<MainView>();
        }

        base.OnFrameworkInitializationCompleted();
    }
}