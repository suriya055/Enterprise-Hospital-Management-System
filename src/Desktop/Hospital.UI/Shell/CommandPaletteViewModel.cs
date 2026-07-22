using System.Collections.ObjectModel;
using System.Windows.Input;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Hospital.UI.Services.GlobalSearch;

namespace Hospital.UI.Shell;

public partial class CommandPaletteViewModel : ObservableObject
{
    private readonly IGlobalSearchService searchService;

    [ObservableProperty]
    private bool isOpen;

    [ObservableProperty]
    private string searchText = string.Empty;

    [ObservableProperty]
    private SearchResult? selectedResult;

    public CommandPaletteViewModel(IGlobalSearchService searchService)
    {
        this.searchService = searchService;
        CloseCommand = new RelayCommand(ExecuteClose);
        ExecuteSelectedCommand = new RelayCommand(ExecuteSelected);
    }

    public ObservableCollection<SearchResult> Results { get; } = new();

    public ICommand CloseCommand { get; }

    public ICommand ExecuteSelectedCommand { get; }

    public void Toggle()
    {
        IsOpen = !IsOpen;
        if (IsOpen)
        {
            SearchText = string.Empty;
            _ = PerformSearchAsync(string.Empty);
        }
    }

    public void Open()
    {
        IsOpen = true;
        SearchText = string.Empty;
        _ = PerformSearchAsync(string.Empty);
    }

    public void Close()
    {
        IsOpen = false;
    }

    partial void OnSearchTextChanged(string value)
    {
        _ = PerformSearchAsync(value);
    }

    private async Task PerformSearchAsync(string query)
    {
        var items = await searchService.ExecuteSearchAsync(query);
        Results.Clear();
        foreach (var item in items)
        {
            Results.Add(item);
        }

        if (Results.Count > 0)
        {
            SelectedResult = Results[0];
        }
    }

    private void ExecuteClose()
    {
        IsOpen = false;
    }

    private void ExecuteSelected()
    {
        if (SelectedResult == null)
        {
            return;
        }

        IsOpen = false;
        if (SelectedResult.ActionCommand != null && SelectedResult.ActionCommand.CanExecute(SelectedResult.CommandParameter))
        {
            SelectedResult.ActionCommand.Execute(SelectedResult.CommandParameter);
        }
        else
        {
            SelectedResult.ActionCallback?.Invoke();
        }
    }
}
