using System.Windows.Input;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Hospital.UI.Shell;

public partial class ApplicationHeaderViewModel : ObservableObject
{
    [ObservableProperty]
    private string applicationName = "Enterprise Hospital Management System";

    [ObservableProperty]
    private string environmentBadge = string.Empty;

    [ObservableProperty]
    private string currentUserName = "Administrator";

    [ObservableProperty]
    private string currentUserRole = "SUPER_ADMIN";

    [ObservableProperty]
    private string notificationCount = "5";

    public ApplicationHeaderViewModel(
        ICommand? toggleSidebarCommand = null,
        ICommand? globalSearchCommand = null,
        ICommand? logoutCommand = null)
    {
        ToggleSidebarCommand = toggleSidebarCommand ?? new RelayCommand(() => { });
        GlobalSearchCommand = globalSearchCommand ?? new RelayCommand(() => { });
        LogoutCommand = logoutCommand ?? new RelayCommand(() => { });
    }

    public ICommand ToggleSidebarCommand { get; }

    public ICommand GlobalSearchCommand { get; }

    public ICommand LogoutCommand { get; }
}
