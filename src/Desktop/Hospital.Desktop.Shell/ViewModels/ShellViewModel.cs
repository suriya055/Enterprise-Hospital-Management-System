using System.Collections.ObjectModel;
using System.Windows.Input;
using Hospital.Desktop.Infrastructure.Authentication;
using Hospital.Desktop.Shared.Modules;
using Hospital.Desktop.Shared.Mvvm;
using Hospital.Desktop.Shared.Navigation;
using Hospital.Desktop.Shared.Services;
using Hospital.Desktop.Shell.ViewModels.Navigation;
using Hospital.UI.Services.GlobalSearch;
using Hospital.UI.Services.GlobalSearch.Providers;
using Hospital.UI.Shell;

namespace Hospital.Desktop.Shell.ViewModels;

public sealed class ShellViewModel : ViewModelBase
{
    private readonly INavigationService navigationService;
    private readonly IBusyStateService busyStateService;
    private readonly IAuthenticationService authService;
    private readonly ISessionManager sessionManager;
    private readonly IModuleRegistry moduleRegistry;

    private WorkspaceId currentWorkspace;
    private bool isAuthenticated;
    private string currentUserName = "Administrator";
    private string currentUserRole = "SUPER_ADMIN";
    private bool isBusy;
    private string busyMessage = string.Empty;
    private string breadcrumbText = "Home > Dashboard";
    private bool isSidebarExpanded = true;

    public ShellViewModel(
        INavigationService navigationService,
        IBusyStateService busyStateService,
        IAuthenticationService authService,
        ISessionManager sessionManager,
        IModuleRegistry moduleRegistry)
    {
        this.navigationService = navigationService;
        this.busyStateService = busyStateService;
        this.authService = authService;
        this.sessionManager = sessionManager;
        this.moduleRegistry = moduleRegistry;

        currentWorkspace = navigationService.CurrentWorkspace;
        isAuthenticated = sessionManager.IsAuthenticated;
        if (sessionManager.CurrentSession != null)
        {
            currentUserName = sessionManager.CurrentSession.UserName;
            currentUserRole = sessionManager.CurrentSession.UserRole;
        }

        CommandPalette = new CommandPaletteViewModel(InitializeSearchService());
        NavigateCommand = new RelayCommand<WorkspaceId>(ExecuteNavigate);
        GoBackCommand = new RelayCommand(ExecuteGoBack, () => navigationService.CanNavigateBack);
        LogoutCommand = new RelayCommand(ExecuteLogout);
        ToggleCommandPaletteCommand = new RelayCommand(() => CommandPalette.Toggle());
        ToggleSidebarCommand = new RelayCommand(() => IsSidebarExpanded = !IsSidebarExpanded);

        navigationService.Navigated += HandleNavigated;
        busyStateService.BusyStateChanged += HandleBusyStateChanged;
        sessionManager.SessionChanged += HandleSessionChanged;

        BuildSidebarNavigation();
    }

    public event EventHandler? LogoutRequested;

    public CommandPaletteViewModel CommandPalette { get; }

    public ICommand ToggleCommandPaletteCommand { get; }

    public ICommand ToggleSidebarCommand { get; }

    public bool IsSidebarExpanded
    {
        get => isSidebarExpanded;
        set => SetProperty(ref isSidebarExpanded, value);
    }

    public string ApplicationTitle => "Enterprise Hospital Management System";

    public WorkspaceId CurrentWorkspace
    {
        get => currentWorkspace;
        private set => SetProperty(ref currentWorkspace, value);
    }

    public bool IsAuthenticated
    {
        get => isAuthenticated;
        private set => SetProperty(ref isAuthenticated, value);
    }

    public string CurrentUserName
    {
        get => currentUserName;
        private set => SetProperty(ref currentUserName, value);
    }

    public string CurrentUserRole
    {
        get => currentUserRole;
        private set => SetProperty(ref currentUserRole, value);
    }

    public string CurrentDateText => DateTime.Now.ToString("dd MMM yyyy | hh:mm tt");

    public bool IsBusy
    {
        get => isBusy;
        private set => SetProperty(ref isBusy, value);
    }

    public string BusyMessage
    {
        get => busyMessage;
        private set => SetProperty(ref busyMessage, value);
    }

    public string BreadcrumbText
    {
        get => breadcrumbText;
        private set => SetProperty(ref breadcrumbText, value);
    }

    public ObservableCollection<NavigationItemViewModel> NavigationItems { get; } = new();

    public ObservableCollection<NavigationGroupViewModel> NavigationGroups { get; } = new();

    public ICommand NavigateCommand { get; }

    public RelayCommand GoBackCommand { get; }

    public ICommand LogoutCommand { get; }

    private void BuildSidebarNavigation()
    {
        NavigationItems.Clear();
        NavigationGroups.Clear();

        IReadOnlyList<ModuleDefinition> registeredModules = moduleRegistry.GetModules();

        var clinicalGroup = new NavigationGroupViewModel("Clinical", "🩺");
        var diagnosticsGroup = new NavigationGroupViewModel("Diagnostics", "🧪");
        var financialGroup = new NavigationGroupViewModel("Financial", "💳");
        var operationsGroup = new NavigationGroupViewModel("Operations", "⚙️");
        var commsGroup = new NavigationGroupViewModel("Communication", "🔔");
        var analyticsGroup = new NavigationGroupViewModel("Analytics", "📈");
        var adminGroup = new NavigationGroupViewModel("Administration", "🔐");

        foreach (ModuleDefinition module in registeredModules)
        {
            if (!module.IsVisible)
            {
                continue;
            }

            var item = new NavigationItemViewModel(
                module.WorkspaceId,
                module.DisplayName,
                module.Icon,
                module.Category ?? string.Empty,
                module.Order,
                NavigateCommand)
            {
                IsSelected = module.WorkspaceId == currentWorkspace
            };

            NavigationItems.Add(item);

            string categoryUpper = module.Category?.Trim().ToUpperInvariant() ?? string.Empty;
            switch (categoryUpper)
            {
                case "CLINICAL":
                    clinicalGroup.Items.Add(item);
                    break;
                case "DIAGNOSTICS":
                    diagnosticsGroup.Items.Add(item);
                    break;
                case "FINANCIAL":
                    financialGroup.Items.Add(item);
                    break;
                case "OPERATIONS":
                    operationsGroup.Items.Add(item);
                    break;
                case "COMMUNICATION":
                    commsGroup.Items.Add(item);
                    break;
                case "ANALYTICS":
                    analyticsGroup.Items.Add(item);
                    break;
                case "ADMINISTRATION":
                    adminGroup.Items.Add(item);
                    break;
                default:
                    clinicalGroup.Items.Add(item);
                    break;
            }
        }

        if (clinicalGroup.Items.Count > 0)
        {
            NavigationGroups.Add(clinicalGroup);
        }

        if (diagnosticsGroup.Items.Count > 0)
        {
            NavigationGroups.Add(diagnosticsGroup);
        }

        if (financialGroup.Items.Count > 0)
        {
            NavigationGroups.Add(financialGroup);
        }

        if (operationsGroup.Items.Count > 0)
        {
            NavigationGroups.Add(operationsGroup);
        }

        if (commsGroup.Items.Count > 0)
        {
            NavigationGroups.Add(commsGroup);
        }

        if (analyticsGroup.Items.Count > 0)
        {
            NavigationGroups.Add(analyticsGroup);
        }

        if (adminGroup.Items.Count > 0)
        {
            NavigationGroups.Add(adminGroup);
        }
    }

    private void ExecuteNavigate(WorkspaceId workspaceId)
    {
        navigationService.NavigateTo(workspaceId);
    }

    private void ExecuteGoBack()
    {
        navigationService.NavigateBack();
    }

    private async void ExecuteLogout()
    {
        await authService.LogoutAsync();
        LogoutRequested?.Invoke(this, EventArgs.Empty);
    }

    private void HandleNavigated(object? sender, EventArgs e)
    {
        CurrentWorkspace = navigationService.CurrentWorkspace;
        UpdateActiveNavigationSelection();
        GoBackCommand.RaiseCanExecuteChanged();
    }

    private void HandleBusyStateChanged(object? sender, EventArgs e)
    {
        IsBusy = busyStateService.IsBusy;
        BusyMessage = busyStateService.Message;
    }

    private void HandleSessionChanged(object? sender, UserSession? session)
    {
        if (session != null)
        {
            CurrentUserName = session.UserName;
            CurrentUserRole = session.UserRole;
            IsAuthenticated = true;
        }
        else
        {
            IsAuthenticated = false;
        }
    }

    private void UpdateActiveNavigationSelection()
    {
        foreach (NavigationItemViewModel item in NavigationItems)
        {
            item.IsSelected = item.WorkspaceId == CurrentWorkspace;
        }
    }

    private IGlobalSearchService InitializeSearchService()
    {
        var service = new GlobalSearchService();
        service.RegisterProvider(new NavigationSearchProvider());
        service.RegisterProvider(new QuickActionSearchProvider());
        service.RegisterProvider(new PatientSearchProvider());
        return service;
    }
}
