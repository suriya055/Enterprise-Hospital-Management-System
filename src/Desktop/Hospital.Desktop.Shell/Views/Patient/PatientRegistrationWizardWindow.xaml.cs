using System.Windows;
using Hospital.Desktop.Shell.ViewModels.Patient;

namespace Hospital.Desktop.Shell.Views.Patient;

public partial class PatientRegistrationWizardWindow : Window
{
    public PatientRegistrationWizardWindow(PatientRegistrationWizardViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
        viewModel.RequestClose += (_, _) =>
        {
            DialogResult = viewModel.RegistrationResult;
            Close();
        };
    }
}
