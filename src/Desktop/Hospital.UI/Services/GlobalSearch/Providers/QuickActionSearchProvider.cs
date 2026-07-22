namespace Hospital.UI.Services.GlobalSearch.Providers;

public class QuickActionSearchProvider : ISearchProvider
{
    private readonly List<SearchResult> defaultQuickActions = new()
    {
        new SearchResult { Category = "Quick Actions", Title = "Register New Patient", Subtitle = "Add new demographic record to MPI", Icon = "➕" },
        new SearchResult { Category = "Quick Actions", Title = "Create Clinical Appointment", Subtitle = "Book OPD consultation slot", Icon = "📅" },
        new SearchResult { Category = "Quick Actions", Title = "Generate Revenue Report", Subtitle = "Export daily financial summary", Icon = "📈" },
        new SearchResult { Category = "Quick Actions", Title = "Print Patient Identity Cards", Subtitle = "Batch print barcode labels", Icon = "🖨️" },
        new SearchResult { Category = "Quick Actions", Title = "Export Master Patient Roster", Subtitle = "Download CSV/Excel audit export", Icon = "📤" }
    };

    public string ProviderName => "Quick Actions";

    public Task<IEnumerable<SearchResult>> SearchAsync(string query, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(query))
        {
            return Task.FromResult<IEnumerable<SearchResult>>(defaultQuickActions);
        }

        var matches = defaultQuickActions.Where(i =>
            i.Title.Contains(query, StringComparison.OrdinalIgnoreCase) ||
            i.Subtitle.Contains(query, StringComparison.OrdinalIgnoreCase));

        return Task.FromResult<IEnumerable<SearchResult>>(matches);
    }
}
