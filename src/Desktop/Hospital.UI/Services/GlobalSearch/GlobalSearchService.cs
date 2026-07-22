namespace Hospital.UI.Services.GlobalSearch;

public interface IGlobalSearchService
{
    void RegisterProvider(ISearchProvider provider);

    Task<IReadOnlyList<SearchResult>> ExecuteSearchAsync(string query, CancellationToken cancellationToken = default);
}

public class GlobalSearchService : IGlobalSearchService
{
    private readonly List<ISearchProvider> providers = new();

    public void RegisterProvider(ISearchProvider provider)
    {
        if (!providers.Contains(provider))
        {
            providers.Add(provider);
        }
    }

    public async Task<IReadOnlyList<SearchResult>> ExecuteSearchAsync(string query, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(query))
        {
            query = string.Empty;
        }

        var results = new List<SearchResult>();
        foreach (var provider in providers)
        {
            if (cancellationToken.IsCancellationRequested)
            {
                break;
            }

            var providerResults = await provider.SearchAsync(query, cancellationToken);
            results.AddRange(providerResults);
        }

        return results;
    }
}
