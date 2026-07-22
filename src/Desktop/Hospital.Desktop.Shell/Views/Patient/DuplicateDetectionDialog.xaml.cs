using System.Windows;
using Hospital.Desktop.Shell.ViewModels.Patient;

namespace Hospital.Desktop.Shell.Views.Patient;

public partial class DuplicateDetectionDialog : Window
{
    public DuplicateDetectionDialog(DuplicateDetectionViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
        viewModel.RequestClose += (_, _) =>
        {
            DialogResult = viewModel.DialogResult;
            Close();
        };
    }
}
