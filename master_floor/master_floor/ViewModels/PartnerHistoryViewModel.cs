using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using master_floor.Models;
using master_floor.Services;

namespace master_floor.ViewModels;

public class PartnerHistoryViewModel : INotifyPropertyChanged
{
    private readonly ApiService _apiService;
    private readonly ContentPage _page;
    private ObservableCollection<PartnerProductHistory> _history = new();
    private ObservableCollection<PartnerProductHistory> _filteredHistory = new();
    private bool _isLoading;
    private Partner _partner;
    private string _searchText = string.Empty;
    private bool _hasNoSearchResults;

    public PartnerHistoryViewModel(ApiService apiService, Partner partner, ContentPage page)
    {
        _apiService = apiService;
        _partner = partner;
        _page = page;
        LoadHistoryCommand = new Command(async () => await LoadHistoryAsync());
        CloseCommand = new Command(async () => await ClosePage());

        Task.Run(async () => await LoadHistoryAsync());
    }

    public ObservableCollection<PartnerProductHistory> History
    {
        get => _history;
        set
        {
            _history = value;
            OnPropertyChanged();
            FilterHistory();
        }
    }

    public ObservableCollection<PartnerProductHistory> FilteredHistory
    {
        get => _filteredHistory;
        set { _filteredHistory = value; OnPropertyChanged(); }
    }

    public bool IsLoading
    {
        get => _isLoading;
        set { _isLoading = value; OnPropertyChanged(); }
    }

    public Partner Partner => _partner;

    public string SearchText
    {
        get => _searchText;
        set
        {
            if (_searchText != value)
            {
                _searchText = value;
                OnPropertyChanged();
                FilterHistory();
            }
        }
    }

    public bool HasNoSearchResults
    {
        get => _hasNoSearchResults;
        set { _hasNoSearchResults = value; OnPropertyChanged(); }
    }

    public ICommand LoadHistoryCommand { get; }
    public ICommand CloseCommand { get; }

    private void FilterHistory()
    {
        if (History == null || !History.Any())
        {
            FilteredHistory = new ObservableCollection<PartnerProductHistory>();
            HasNoSearchResults = false;
            return;
        }

        if (string.IsNullOrWhiteSpace(SearchText))
        {
            FilteredHistory = new ObservableCollection<PartnerProductHistory>(History);
            HasNoSearchResults = false;
        }
        else
        {
            var filtered = History.Where(h =>
                h.ProductName.Contains(SearchText, StringComparison.OrdinalIgnoreCase));

            FilteredHistory = new ObservableCollection<PartnerProductHistory>(filtered);
            HasNoSearchResults = !FilteredHistory.Any();
        }
    }

    private async Task LoadHistoryAsync()
    {
        if (IsLoading) return;

        IsLoading = true;
        try
        {
            var history = await _apiService.GetPartnerHistoryAsync(_partner.PartnerId);

            await MainThread.InvokeOnMainThreadAsync(() =>
            {
                History.Clear();
                foreach (var item in history)
                {
                    History.Add(item);
                }
                FilterHistory();
            });
        }
        catch (Exception ex)
        {
            await MainThread.InvokeOnMainThreadAsync(async () =>
            {
                await _page.DisplayAlert("Ошибка", $"Не удалось загрузить историю: {ex.Message}", "OK");
            });
        }
        finally
        {
            IsLoading = false;
        }
    }

    private async Task ClosePage()
    {
        await _page.Navigation.PopAsync();
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected void OnPropertyChanged([CallerMemberName] string name = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));}
