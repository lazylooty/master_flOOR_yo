using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using master_floor.Models;
using master_floor.Services;

namespace master_floor.ViewModels;

public class PartnerEditViewModel : INotifyPropertyChanged
{
    private readonly ApiService _apiService;
    private readonly ContentPage _page;
    private Partner _partner = new();
    private List<PartnerType> _partnerTypes = new();
    private PartnerType? _selectedPartnerType;
    private bool _isEditing;
    private bool _isLoading;
    private string _ratingText = "0";
    private string _errorMessage = string.Empty;

    public PartnerEditViewModel(ApiService apiService, Partner? existingPartner, ContentPage page)
    {
        _apiService = apiService;
        _page = page;
        _isEditing = existingPartner != null;
        SaveCommand = new Command(async () => await SavePartnerAsync());
        CancelCommand = new Command(async () => await CancelAsync());
        Task.Run(async () => await InitializeAsync(existingPartner));
    }

    public Partner Partner
    {
        get => _partner;
        set { _partner = value; OnPropertyChanged(); }
    }

    public string PageTitle => IsEditing ? "Редактирование партнера" : "Добавление нового партнера";
    public List<PartnerType> PartnerTypes
    {
        get => _partnerTypes;
        set
        {
            _partnerTypes = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(HasPartnerTypes));
        }
    }

    public bool HasPartnerTypes => PartnerTypes != null && PartnerTypes.Any();

    public PartnerType? SelectedPartnerType
    {
        get => _selectedPartnerType;
        set
        {
            _selectedPartnerType = value;
            if (Partner != null && value != null)
            {
                Partner.PartnerTypeId = value.PartnerTypeId;
                Partner.PartnerTypeName = value.TypeName;
            }
            OnPropertyChanged();
        }
    }

    public string RatingText
    {
        get => _ratingText;
        set
        {
            _ratingText = value;
            if (int.TryParse(value, out int rating))
            {
                if (rating < 0) rating = 0;
                else if (rating > 10) rating = 10;
                Partner.Rating = rating;
                if (_ratingText != rating.ToString())
                {
                    _ratingText = rating.ToString();
                    OnPropertyChanged(nameof(RatingText));
                }
            }
            else if (!string.IsNullOrEmpty(value))
            {
                Partner.Rating = 0;
                _ratingText = "0";
                OnPropertyChanged(nameof(RatingText));
            }
            OnPropertyChanged();
        }
    }


    public bool IsEditing
    {
        get => _isEditing;
        set
        {
            _isEditing = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(PageTitle)); 
        }
    }

    public bool IsLoading
    {
        get => _isLoading;
        set { _isLoading = value; OnPropertyChanged(); }
    }

    public string ErrorMessage
    {
        get => _errorMessage;
        set { _errorMessage = value; OnPropertyChanged(); }
    }

    public ICommand SaveCommand { get; }
    public ICommand CancelCommand { get; }

    private async Task InitializeAsync(Partner? existingPartner)
    {
        IsLoading = true;
        try
        {
            PartnerTypes = await _apiService.GetPartnerTypesAsync();
            System.Diagnostics.Debug.WriteLine($"Загружено типов из БД: {PartnerTypes?.Count ?? 0}");

            if (PartnerTypes == null || !PartnerTypes.Any())
            {
                ErrorMessage = "Не удалось загрузить типы партнеров. Проверьте подключение к серверу.";
                await _page.DisplayAlert("Ошибка", ErrorMessage, "OK");
                return;
            }

            foreach (var type in PartnerTypes)
            {
                System.Diagnostics.Debug.WriteLine($"Тип: ID={type.PartnerTypeId}, Name={type.TypeName}");
            }

            if (_isEditing && existingPartner != null)
            {
                Partner = await _apiService.GetPartnerAsync(existingPartner.PartnerId) ?? existingPartner;


                if (Partner != null)
                {
                    if (Partner.PartnerTypeId.HasValue)
                    {
                        SelectedPartnerType = PartnerTypes.FirstOrDefault(t => t.PartnerTypeId == Partner.PartnerTypeId.Value);
                        if (SelectedPartnerType == null)
                        {
                            System.Diagnostics.Debug.WriteLine($"Тип с ID {Partner.PartnerTypeId} не найден");
                        }
                    }
                    if (Partner.Rating < 0) Partner.Rating = 0;
                    if (Partner.Rating > 10) Partner.Rating = 10;
                    RatingText = Partner.Rating.ToString();
                }
            }
            else
            {
                Partner = new Partner
                {
                    PartnerName = string.Empty,
                    PartnerTypeId = PartnerTypes.FirstOrDefault()?.PartnerTypeId ?? 0,
                    PartnerTypeName = PartnerTypes.FirstOrDefault()?.TypeName ?? string.Empty,
                    DirectorLastName = string.Empty,
                    DirectorFirstName = string.Empty,
                    DirectorPatronymic = string.Empty,
                    Rating = 0,
                    Phone = string.Empty,
                    Email = string.Empty,
                    Index = string.Empty,
                    Region = string.Empty,
                    City = string.Empty,
                    Street = string.Empty,
                    House = string.Empty,
                    TotalSalesQuantity = 0,
                    DiscountPercent = 0
                };
                SelectedPartnerType = PartnerTypes.FirstOrDefault();
                RatingText = "0";
            }
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Ошибка загрузки: {ex.Message}";
            System.Diagnostics.Debug.WriteLine($"Ошибка в InitializeAsync: {ex.Message}");
            await _page.DisplayAlert("Ошибка", ErrorMessage, "OK");
        }
        finally
        {
            IsLoading = false;
        }
    }

    private async Task SavePartnerAsync()
    {
        try
        {
            if (string.IsNullOrWhiteSpace(Partner.PartnerName))
            {
                await _page.DisplayAlert("Ошибка", "Заполните наименование партнера", "OK");
                return;
            }

            if (SelectedPartnerType == null)
            {
                await _page.DisplayAlert("Ошибка", "Выберите тип партнера", "OK");
                return;
            }

            if (string.IsNullOrWhiteSpace(Partner.City))
            {
                await _page.DisplayAlert("Ошибка", "Заполните город", "OK");
                return;
            }

            if (string.IsNullOrWhiteSpace(Partner.DirectorLastName))
            {
                await _page.DisplayAlert("Ошибка", "Заполните фамилию директора", "OK");
                return;
            }

            if (string.IsNullOrWhiteSpace(Partner.DirectorFirstName))
            {
                await _page.DisplayAlert("Ошибка", "Заполните имя директора", "OK");
                return;
            }

            if (Partner.Rating < 0 || Partner.Rating > 10)
            {
                await _page.DisplayAlert("Ошибка", "Рейтинг должен быть от 0 до 10", "OK");
                return;
            }

            IsLoading = true;
            bool success;

            Partner.PartnerTypeId = SelectedPartnerType.PartnerTypeId;

            if (!_isEditing)
            {
                Partner.AddressId = null;
            }

            if (_isEditing)
            {
                success = await _apiService.UpdatePartnerAsync(Partner.PartnerId, Partner);
            }
            else
            {
                success = await _apiService.AddPartnerAsync(Partner);
            }

            if (success)
            {
                await _page.DisplayAlert("Успех", _isEditing ? "Данные обновлены" : "Партнер добавлен", "OK");
                await ClosePage();
            }
            else
            {
                await _page.DisplayAlert("Ошибка", "Не удалось сохранить данные. Проверьте подключение к серверу.", "OK");
            }
        }
        catch (Exception ex)
        {
            await _page.DisplayAlert("Ошибка", ex.Message, "OK");
        }
        finally
        {
            IsLoading = false;
        }
    }

    private async Task CancelAsync()
    {
        bool confirm = await _page.DisplayAlert("Подтверждение", "Отменить изменения?", "Да", "Нет");
        if (confirm)
            await ClosePage();
    }

    private async Task ClosePage()
    {
        await _page.Navigation.PopAsync();
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected void OnPropertyChanged([CallerMemberName] string name = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}