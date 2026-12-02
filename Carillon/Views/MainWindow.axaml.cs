using System;
using Avalonia.Controls;
using Carillon.ViewModels;

namespace Carillon.Views;

public partial class MainWindow : Window
{
    public MainWindow(MainView mainView)
    {
        InitializeComponent();
        Content = mainView;
    }
}