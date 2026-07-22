using Hospital.Desktop.Shared.Navigation;

namespace Hospital.Desktop.Shared.Modules;

/// <summary>
/// Immutable metadata defining an enterprise desktop module.
/// </summary>
public sealed record ModuleDefinition(
    WorkspaceId WorkspaceId,
    string DisplayName,
    string Description,
    string Icon,
    string Category,
    IReadOnlyCollection<string> RequiredPermissions,
    Type ViewModelType,
    Type ViewType,
    int Order,
    bool IsVisible = true,
    bool IsEnabled = true,
    bool IsExperimental = false,
    string? FeatureFlag = null);
