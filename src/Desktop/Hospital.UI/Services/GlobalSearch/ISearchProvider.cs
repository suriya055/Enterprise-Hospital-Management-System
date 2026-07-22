namespace Hospital.UI.Services.GlobalSearch;

public interface ISearchProvider
{
    string ProviderName { get; }

    Task<IEnumerable<SearchResult>> SearchAsync(string query, CancellationToken cancellationToken = default);
}
