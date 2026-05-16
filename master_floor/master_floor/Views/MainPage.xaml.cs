using master_floor.Services;
using master_floor.ViewModels;

namespace master_floor.Views;

public partial class MainPage : ContentPage
{
    private readonly MainViewModel _viewModel;

    public MainPage()
    {
        InitializeComponent();
        var apiService = new ApiService();
        _viewModel = new MainViewModel(apiService, this);
        BindingContext = _viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.LoadPartnersAsync();
    }
}