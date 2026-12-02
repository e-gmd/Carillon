using Carillon.Services;
using CommunityToolkit.Mvvm.ComponentModel;

namespace Carillon.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    public SirenViewModel Siren { get; }
    public TimerViewModel Timer { get; }
    
    
    public MainViewModel(SirenViewModel siren, TimerViewModel timer)
    {
        Siren = siren;
        Timer = timer;
    }
}
