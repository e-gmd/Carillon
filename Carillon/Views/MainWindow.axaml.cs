using Avalonia.Controls;
using Carillon.ViewModels;

namespace Carillon.Views;

public partial class MainWindow : Window
{
    public MainWindow(MainViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}