using System.Windows;
using Hospital.Desktop.Shell.ViewModels;

namespace Hospital.Desktop.Shell.Views;

public partial class MainWindow : Window
{
    public MainWindow(ShellView shellView, ShellViewModel shellViewModel)
    {
        InitializeComponent();
        ShellView = shellView;
        ShellView.DataContext = shellViewModel;
        DataContext = shellViewModel;

        RootGrid.Children.Add(ShellView);
    }

    public ShellView ShellView { get; }
}
