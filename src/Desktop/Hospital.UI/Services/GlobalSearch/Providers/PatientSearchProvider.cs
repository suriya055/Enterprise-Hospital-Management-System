namespace Hospital.UI.Services.GlobalSearch.Providers;

public class PatientSearchProvider : ISearchProvider
{
    private readonly List<SearchResult> defaultPatients = new()
    {
        new SearchResult { Category = "Patients", Title = "Open Patient #PAT-2026-000452", Subtitle = "David Miller | Male | DOB: 1978-05-14", Icon = "👤" },
        new SearchResult { Category = "Patients", Title = "Open Patient #PAT-2026-000891", Subtitle = "Sarah Jenkins | Female | DOB: 1985-11-22", Icon = "👤" },
        new SearchResult { Category = "Patients", Title = "Open Patient #PAT-2026-001204", Subtitle = "Robert Vance | Male | DOB: 1964-03-09", Icon = "👤" }
    };

    public string ProviderName => "Patients";

    public Task<IEnumerable<SearchResult>> SearchAsync(string query, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(query))
        {
            return Task.FromResult<IEnumerable<SearchResult>>(defaultPatients);
        }

        var matches = defaultPatients.Where(i =>
            i.Title.Contains(query, StringComparison.OrdinalIgnoreCase) ||
            i.Subtitle.Contains(query, StringComparison.OrdinalIgnoreCase));

        return Task.FromResult<IEnumerable<SearchResult>>(matches);
    }
}
