using System.Collections.ObjectModel;
using Hospital.Desktop.Shared.Mvvm;

namespace Hospital.Desktop.Shell.ViewModels.Navigation;

public sealed class NavigationGroupViewModel : ViewModelBase
{
    private bool isExpanded = true;

    public NavigationGroupViewModel(string categoryName, string categoryIcon)
    {
        CategoryName = categoryName;
        CategoryIcon = categoryIcon;
    }

    public string CategoryName { get; }

    public string CategoryIcon { get; }

    public ObservableCollection<NavigationItemViewModel> Items { get; } = new();

    public bool IsExpanded
    {
        get => isExpanded;
        set => SetProperty(ref isExpanded, value);
    }
}
