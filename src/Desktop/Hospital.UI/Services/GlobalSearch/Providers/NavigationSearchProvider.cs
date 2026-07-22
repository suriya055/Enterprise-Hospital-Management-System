namespace Hospital.UI.Services.GlobalSearch.Providers;

public class NavigationSearchProvider : ISearchProvider
{
    private readonly List<SearchResult> defaultNavigationItems = new()
    {
        new SearchResult { Category = "Modules", Title = "Open Master Patient Index (MPI)", Subtitle = "Clinical > Master Patient Registry", Icon = "👥" },
        new SearchResult { Category = "Modules", Title = "Open EMR Clinical Charts", Subtitle = "Clinical > Electronic Medical Records", Icon = "🩺" },
        new SearchResult { Category = "Modules", Title = "Open Pharmacy Station", Subtitle = "Diagnostics > Pharmacy Inventory & Dispensing", Icon = "💊" },
        new SearchResult { Category = "Modules", Title = "Open Laboratory Workstation", Subtitle = "Diagnostics > Lab Orders & Results", Icon = "🧪" },
        new SearchResult { Category = "Modules", Title = "Open Executive Dashboard", Subtitle = "Analytics > Hospital Command Center", Icon = "📊" },
        new SearchResult { Category = "Modules", Title = "Open Billing & Invoicing", Subtitle = "Financial > Patient Accounts & Revenue", Icon = "💰" },
        new SearchResult { Category = "Modules", Title = "Open Appointments & Scheduling", Subtitle = "Clinical > OPD Queue & Slots", Icon = "📅" },
        new SearchResult { Category = "Modules", Title = "Open Inventory & Stock", Subtitle = "Operations > Medical Supplies & Logistics", Icon = "📦" }
    };

    public string ProviderName => "Navigation";

    public Task<IEnumerable<SearchResult>> SearchAsync(string query, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(query))
        {
            return Task.FromResult<IEnumerable<SearchResult>>(defaultNavigationItems);
        }

        var matches = defaultNavigationItems.Where(i =>
            i.Title.Contains(query, StringComparison.OrdinalIgnoreCase) ||
            i.Subtitle.Contains(query, StringComparison.OrdinalIgnoreCase));

        return Task.FromResult<IEnumerable<SearchResult>>(matches);
    }
}
