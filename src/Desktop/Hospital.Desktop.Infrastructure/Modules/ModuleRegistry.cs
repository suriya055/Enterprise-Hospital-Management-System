using System.Collections.Concurrent;
using Hospital.Desktop.Shared.Modules;
using Hospital.Desktop.Shared.Navigation;

namespace Hospital.Desktop.Infrastructure.Modules;

/// <summary>
/// Thread-safe in-memory registry of desktop modules.
/// </summary>
public sealed class ModuleRegistry : IModuleRegistry
{
    private readonly ConcurrentDictionary<WorkspaceId, ModuleDefinition> modules = new();

    public void Register(ModuleDefinition module)
    {
        ArgumentNullException.ThrowIfNull(module);
        modules[module.WorkspaceId] = module;
    }

    public IReadOnlyList<ModuleDefinition> GetModules()
    {
        return modules.Values
            .Where(m => m.IsVisible)
            .OrderBy(m => m.Order)
            .ToList();
    }

    public ModuleDefinition? GetModule(WorkspaceId workspaceId)
    {
        return modules.TryGetValue(workspaceId, out ModuleDefinition? module) ? module : null;
    }
}
