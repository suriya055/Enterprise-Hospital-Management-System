using System.Windows.Input;

namespace Hospital.UI.Services.GlobalSearch;

public class SearchResult
{
    public string Category { get; set; } = "General";

    public string Title { get; set; } = string.Empty;

    public string Subtitle { get; set; } = string.Empty;

    public string Icon { get; set; } = "🔍";

    public ICommand? ActionCommand { get; set; }

    public object? CommandParameter { get; set; }

    public Action? ActionCallback { get; set; }
}
