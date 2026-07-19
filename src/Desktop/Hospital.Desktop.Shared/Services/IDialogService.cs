namespace Hospital.Desktop.Shared.Services;

public interface IDialogService
{
    void ShowInformation(string title, string message);

    void ShowError(string title, string message);
}
