using System.Windows.Controls;
using Hospital.Desktop.Shared.Modules;
using Hospital.Desktop.Shared.Navigation;
using Hospital.Desktop.Shared.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Hospital.Desktop.Shell.Views;

public partial class ShellView : UserControl
{
    private readonly INavigationService navigationService;
    private readonly IModuleRegistry moduleRegistry;
    private readonly IServiceProvider serviceProvider;

    public ShellView(
        INavigationService navigationService,
        IModuleRegistry moduleRegistry,
        IServiceProvider serviceProvider)
    {
        InitializeComponent();
        this.navigationService = navigationService;
        this.moduleRegistry = moduleRegistry;
        this.serviceProvider = serviceProvider;

        this.navigationService.Navigated += HandleNavigated;
        RenderCurrentWorkspace();
    }

    private void HandleNavigated(object? sender, EventArgs e)
    {
        RenderCurrentWorkspace();
    }

    private void RenderCurrentWorkspace()
    {
        WorkspaceId currentWorkspace = navigationService.CurrentWorkspace;
        ModuleDefinition? module = moduleRegistry.GetModule(currentWorkspace);

        if (module is not null)
        {
            // Resolve View & ViewModel lazily from ServiceProvider
            var view = (UserControl)serviceProvider.GetRequiredService(module.ViewType);
            var viewModel = serviceProvider.GetRequiredService(module.ViewModelType);
            view.DataContext = viewModel;

            // Trigger IWorkspaceViewModel.OnEnterAsync lifecycle if implemented
            if (viewModel is IWorkspaceViewModel workspaceVm)
            {
                _ = workspaceVm.OnEnterAsync();
            }

            WorkspaceContentHost.Content = view;
            Serilog.Log.Information("[WPF-Shell] Rendered Workspace {WorkspaceId} using View {ViewType}", currentWorkspace, module.ViewType.Name);
        }
        else
        {
            Serilog.Log.Warning("[WPF-Shell] Module definition for Workspace {WorkspaceId} not found in ModuleRegistry.", currentWorkspace);
        }
    }
}
