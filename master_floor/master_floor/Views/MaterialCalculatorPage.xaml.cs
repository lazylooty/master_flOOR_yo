using master_floor.Models;
using master_floor.Services;
using Microsoft.Maui.Controls;

namespace master_floor.Views;

public partial class MaterialCalculatorPage : ContentPage
{
    private readonly ApiService _apiService;
    private List<ProductTypeItem> _productTypes;
    private List<MaterialTypeItem> _materialTypes;

    public MaterialCalculatorPage()
    {
        InitializeComponent();
        _apiService = new ApiService();
        LoadTypes();
    }

    private async void LoadTypes()
    {
        try
        {
            CalculateButton.Text = "Загрузка...";
            CalculateButton.IsEnabled = false;

            _productTypes = await _apiService.GetProductTypesAsync();
            _materialTypes = await _apiService.GetMaterialTypesAsync();

            ProductTypePicker.ItemsSource = _productTypes;
            ProductTypePicker.ItemDisplayBinding = new Binding("Name");

            MaterialTypePicker.ItemsSource = _materialTypes;
            MaterialTypePicker.ItemDisplayBinding = new Binding("Name");

            CalculateButton.Text = "Рассчитать";
            CalculateButton.IsEnabled = true;
        }
        catch (Exception ex)
        {
            await DisplayAlert("Ошибка", $"Не удалось загрузить данные: {ex.Message}", "OK");
            CalculateButton.Text = "Рассчитать";
            CalculateButton.IsEnabled = true;
        }
    }

    private async void OnCalculateClicked(object sender, EventArgs e)
    {
       
        if (ProductTypePicker.SelectedItem == null)
        {
            await DisplayAlert("Ошибка", "Выберите тип продукции", "OK");
            return;
        }

       
        if (MaterialTypePicker.SelectedItem == null)
        {
            await DisplayAlert("Ошибка", "Выберите тип материала", "OK");
            return;
        }

      
        if (!int.TryParse(QuantityEntry.Text, out int quantity) || quantity <= 0)
        {
            await DisplayAlert("Ошибка", "Введите корректное количество продукции (целое положительное число)", "OK");
            return;
        }

        if (!double.TryParse(WidthEntry.Text, out double width) || width <= 0)
        {
            await DisplayAlert("Ошибка", "Введите корректную ширину (положительное число)", "OK");
            return;
        }

       
        if (!double.TryParse(LengthEntry.Text, out double length) || length <= 0)
        {
            await DisplayAlert("Ошибка", "Введите корректную длину (положительное число)", "OK");
            return;
        }

        var selectedProductType = (ProductTypeItem)ProductTypePicker.SelectedItem;
        var selectedMaterialType = (MaterialTypeItem)MaterialTypePicker.SelectedItem;

        CalculateButton.Text = "Расчет...";
        CalculateButton.IsEnabled = false;

        try
        {
            int result = await _apiService.CalculateMaterialAsync(
                selectedProductType.Id,
                selectedMaterialType.Id,
                quantity,
                width,
                length);

            if (result == -1)
            {
                await DisplayAlert("Ошибка",
                    "Не удалось выполнить расчет. Проверьте:\n" +
                    "- Существуют ли выбранные типы продукции и материала\n" +
                    "- Корректность введенных данных",
                    "OK");
                ResultFrame.IsVisible = false;
            }
            else
            {
                ResultLabel.Text = result.ToString();
                ResultFrame.IsVisible = true;
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Ошибка", $"Ошибка при расчете: {ex.Message}", "OK");
            ResultFrame.IsVisible = false;
        }
        finally
        {
            CalculateButton.Text = "Рассчитать";
            CalculateButton.IsEnabled = true;
        }
    }

    private async void OnCloseClicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}



