using System.Windows.Input;
using Hospital.Desktop.Shared.Mvvm;
using Hospital.Desktop.Shared.Navigation;

namespace Hospital.Desktop.Shell.ViewModels.Navigation;

public sealed class NavigationItemViewModel : ViewModelBase
{
    private bool isSelected;
    private bool isEnabled = true;

    public NavigationItemViewModel(
        WorkspaceId workspaceId,
        string title,
        string icon,
        string category,
        int order,
        ICommand navigateCommand)
    {
        WorkspaceId = workspaceId;
        Title = title;
        Icon = icon;
        Category = category;
        Order = order;
        NavigateCommand = navigateCommand;
    }

    public WorkspaceId WorkspaceId { get; }

    public string Title { get; }

    public string Icon { get; }

    public string Category { get; }

    public int Order { get; }

    public ICommand NavigateCommand { get; }

    public bool IsSelected
    {
        get => isSelected;
        set => SetProperty(ref isSelected, value);
    }

    public bool IsEnabled
    {
        get => isEnabled;
        set => SetProperty(ref isEnabled, value);
    }
}
