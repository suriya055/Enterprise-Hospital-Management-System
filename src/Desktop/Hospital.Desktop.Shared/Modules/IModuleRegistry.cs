using Hospital.Desktop.Shared.Navigation;

namespace Hospital.Desktop.Shared.Modules;

/// <summary>
/// Central registry storing metadata for all desktop modules.
/// </summary>
public interface IModuleRegistry
{
    /// <summary>Registers a new module definition.</summary>
    void Register(ModuleDefinition module);

    /// <summary>Retrieves all registered modules ordered by Display Order.</summary>
    IReadOnlyList<ModuleDefinition> GetModules();

    /// <summary>Retrieves a module by WorkspaceId.</summary>
    ModuleDefinition? GetModule(WorkspaceId workspaceId);
}
