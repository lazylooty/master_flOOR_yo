using master_floor.Models;
using master_floor.Services;
using master_floor.ViewModels;
using master_floor.Converters;

namespace master_floor.Views;

public partial class PartnerEditPage : ContentPage
{
    public PartnerEditPage(Partner? existingPartner = null)
    {
        InitializeComponent();

        var apiService = new ApiService();
        var viewModel = new PartnerEditViewModel(apiService, existingPartner, this);
        BindingContext = viewModel;
    }
}