using Avalonia;
using Avalonia.Controls;
using Carillon.ViewModels;

namespace Carillon.Views;

public partial class MainView : UserControl
{
    public MainView(MainViewModel viewModel)
    { 
        InitializeComponent();
        DataContext = viewModel;
    }
}