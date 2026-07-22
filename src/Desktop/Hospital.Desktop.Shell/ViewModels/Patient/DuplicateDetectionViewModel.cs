using System.Collections.ObjectModel;
using System.Windows.Input;
using Hospital.Application.Patient.Models;
using Hospital.Desktop.Shared.Mvvm;

namespace Hospital.Desktop.Shell.ViewModels.Patient;

public sealed class DuplicateDetectionViewModel : ViewModelBase
{
    private DuplicateMatchResult? selectedCandidate;

    public DuplicateDetectionViewModel(IReadOnlyList<DuplicateMatchResult> matches)
    {
        Matches = new ObservableCollection<DuplicateMatchResult>(matches);
        ProceedCommand = new RelayCommand(() => CloseDialog(proceedWithRegistration: true));
        CancelCommand = new RelayCommand(() => CloseDialog(proceedWithRegistration: false));
    }

    public event EventHandler? RequestClose;

    public ObservableCollection<DuplicateMatchResult> Matches { get; }

    public DuplicateMatchResult? SelectedCandidate
    {
        get => selectedCandidate;
        set => SetProperty(ref selectedCandidate, value);
    }

    public ICommand ProceedCommand { get; }

    public ICommand CancelCommand { get; }

    public bool? DialogResult { get; private set; }

    private void CloseDialog(bool proceedWithRegistration)
    {
        DialogResult = proceedWithRegistration;
        RequestClose?.Invoke(this, EventArgs.Empty);
    }
}
