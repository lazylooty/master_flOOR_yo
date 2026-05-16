using master_floor.Models;
using master_floor.Services;
using master_floor.ViewModels;
using System.Globalization;

namespace master_floor.Views;

public partial class PartnerHistoryPage : ContentPage
{
    private PartnerHistoryViewModel _viewModel;

    public PartnerHistoryPage(Partner partner)
    {
        InitializeComponent();

        Resources.Add("EqualToConverter", new EqualToConverter());

        var apiService = new ApiService();
        _viewModel = new PartnerHistoryViewModel(apiService, partner, this);
        BindingContext = _viewModel;
    }
}

public class EqualToConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is int intValue && parameter is string paramString && int.TryParse(paramString, out int paramValue))
        {
            return intValue == paramValue;
        }
        return false;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}