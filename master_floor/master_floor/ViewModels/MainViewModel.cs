using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using master_floor.Models;
using master_floor.Services;
using master_floor.Views;

namespace master_floor.ViewModels;

public class MainViewModel : INotifyPropertyChanged
{
    private readonly ApiService _apiService;
    private readonly ContentPage _page;
    private ObservableCollection<Partner> _partners = new();
    private bool _isLoading;

    public MainViewModel(ApiService apiService, ContentPage page)
    {
        _apiService = apiService;
        _page = page;
        LoadPartnersCommand = new Command(async () => await LoadPartnersAsync());
        AddPartnerCommand = new Command(async () => await NavigateToAddPartner());
        OpenMaterialCalculatorCommand = new Command(async () => await OpenMaterialCalculator());
        PartnerTappedCommand = new Command<Partner>(async (partner) => await ShowPartnerActions(partner));
        LoadPartnersCommand.Execute(null);
    }

    public ObservableCollection<Partner> Partners
    {
        get => _partners;
        set { _partners = value; OnPropertyChanged(); }
    }

    public bool IsLoading
    {
        get => _isLoading;
        set { _isLoading = value; OnPropertyChanged(); }
    }

    public ICommand LoadPartnersCommand { get; }
    public ICommand AddPartnerCommand { get; }
    public ICommand OpenMaterialCalculatorCommand { get; }
    public Command<Partner> PartnerTappedCommand { get; }

    public async Task LoadPartnersAsync()
    {
        if (IsLoading) return;

        IsLoading = true;
        try
        {
            var partners = await _apiService.GetPartnersAsync();

            System.Diagnostics.Debug.WriteLine($"Загружено партнеров: {partners.Count}");
            foreach (var partner in partners)
            {
                System.Diagnostics.Debug.WriteLine($"Партнер: {partner.PartnerName}, Тип: {partner.PartnerTypeName}, ID типа: {partner.PartnerTypeId}");
            }

            await MainThread.InvokeOnMainThreadAsync(() =>
            {
                Partners.Clear();
                foreach (var partner in partners)
                {
                    Partners.Add(partner);
                }
            });
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Ошибка в LoadPartnersAsync: {ex.Message}");
            await MainThread.InvokeOnMainThreadAsync(async () =>
            {
                await _page.DisplayAlert("Ошибка", $"Не удалось загрузить партнеров: {ex.Message}", "OK");
            });
        }
        finally
        {
            IsLoading = false;
        }
    }

    private async Task ShowPartnerActions(Partner partner)
    {
        if (partner == null) return;

        string action = await _page.DisplayActionSheet(
            $"Действия с партнером: {partner.PartnerName}",
            "Отмена",
            null,
            "Редактировать",
            "История продаж");

        switch (action)
        {
            case "Редактировать":
                await NavigateToEditPartner(partner);
                break;
            case "История продаж":
                await ShowHistoryAsync(partner);
                break;
        }
    }

    private async Task NavigateToAddPartner()
    {
        var editPage = new PartnerEditPage(null);
        await _page.Navigation.PushAsync(editPage);
        await LoadPartnersAsync();
    }

    private async Task NavigateToEditPartner(Partner partner)
    {
        if (partner != null)
        {
            var editPage = new PartnerEditPage(partner);
            await _page.Navigation.PushAsync(editPage);
            await LoadPartnersAsync();
        }
    }

    private async Task ShowHistoryAsync(Partner partner)
    {
        if (partner != null)
        {
            var historyPage = new PartnerHistoryPage(partner);
            await _page.Navigation.PushAsync(historyPage);
        }
    }

    private async Task OpenMaterialCalculator()
    {
        var calculatorPage = new MaterialCalculatorPage();
        await _page.Navigation.PushAsync(calculatorPage);
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected void OnPropertyChanged([CallerMemberName] string name = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}



