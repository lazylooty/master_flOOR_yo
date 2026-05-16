using System.Text;
using System.Text.Json;
using master_floor.Models;

namespace master_floor.Services;

public class ApiService
{
    private readonly HttpClient _httpClient;
    private readonly JsonSerializerOptions _jsonOptions;

    public ApiService()
    {
        _httpClient = new HttpClient();
        _httpClient.BaseAddress = new Uri("http://localhost:5100/api/");
        _httpClient.Timeout = TimeSpan.FromSeconds(30);
        _jsonOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
        };
    }

    public async Task<List<Partner>> GetPartnersAsync()
    {
        try
        {
            var response = await _httpClient.GetAsync("Partners");
            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                System.Diagnostics.Debug.WriteLine($"Получены партнеры: {json}");
                var partners = JsonSerializer.Deserialize<List<Partner>>(json, _jsonOptions) ?? new List<Partner>();
                foreach (var partner in partners)
                {
                    System.Diagnostics.Debug.WriteLine($"Партнер из API: {partner.PartnerName}, PartnerTypeId={partner.PartnerTypeId}");
                }
                return partners;
            }
            return new List<Partner>();
        }
        catch (Exception ex)
        {
            await ShowError("Ошибка", $"Не удалось загрузить список партнеров: {ex.Message}");
            return new List<Partner>();
        }
    }

    public async Task<Partner?> GetPartnerAsync(int id)
    {
        try
        {
            var response = await _httpClient.GetAsync($"Partners/{id}");
            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<Partner>(json, _jsonOptions);
            }
            return null;
        }
        catch (Exception ex)
        {
            await ShowError("Ошибка", $"Не удалось загрузить данные партнера: {ex.Message}");
            return null;
        }
    }

    public async Task<bool> AddPartnerAsync(Partner partner)
    {
        try
        {
            var partnerToSend = new
            {
                partner.PartnerName,
                partner.PartnerTypeId,
                partner.DirectorLastName,
                partner.DirectorFirstName,
                partner.DirectorPatronymic,
                Inn = partner.Inn ?? "",
                Rating = partner.Rating ?? 0,
                partner.Email,
                partner.Phone,
                Index = partner.Index ?? "",
                Region = partner.Region ?? "",
                City = partner.City ?? "",
                Street = partner.Street ?? "",
                House = partner.House ?? ""
            };

            var json = JsonSerializer.Serialize(partnerToSend, _jsonOptions);
            System.Diagnostics.Debug.WriteLine($"Отправляемые данные: {json}");
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync("Partners", content);
            var responseContent = await response.Content.ReadAsStringAsync();
            System.Diagnostics.Debug.WriteLine($"Ответ сервера: {responseContent}");

            if (!response.IsSuccessStatusCode)
            {
                await ShowError("Ошибка сервера", responseContent);
            }

            return response.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            await ShowError("Ошибка", $"Не удалось добавить партнера: {ex.Message}");
            return false;
        }
    }

    public async Task<bool> UpdatePartnerAsync(int id, Partner partner)
    {
        try
        {
            var partnerToSend = new
            {
                partner.PartnerId,


                partner.PartnerName,
                partner.PartnerTypeId,
                partner.DirectorLastName,
                partner.DirectorFirstName,
                partner.DirectorPatronymic,
                Inn = partner.Inn ?? "",
                Rating = partner.Rating ?? 0,
                partner.Email,
                partner.Phone,
                partner.AddressId,
                Index = partner.Index ?? "",
                Region = partner.Region ?? "",
                City = partner.City ?? "",
                Street = partner.Street ?? "",
                House = partner.House ?? ""
            };

            var json = JsonSerializer.Serialize(partnerToSend, _jsonOptions);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _httpClient.PutAsync($"Partners/{id}", content);
            var responseContent = await response.Content.ReadAsStringAsync();
            System.Diagnostics.Debug.WriteLine($"Ответ сервера при обновлении: {responseContent}");

            if (!response.IsSuccessStatusCode)
            {
                await ShowError("Ошибка сервера", responseContent);
            }

            return response.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            await ShowError("Ошибка", $"Не удалось обновить данные партнера: {ex.Message}");
            return false;
        }
    }

    public async Task<List<PartnerType>> GetPartnerTypesAsync()
    {
        try
        {
            var response = await _httpClient.GetAsync("PartnerTypes");
            System.Diagnostics.Debug.WriteLine($"GetPartnerTypesAsync статус: {response.StatusCode}");
            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                System.Diagnostics.Debug.WriteLine($"Получены типы партнеров: {json}");
                var types = JsonSerializer.Deserialize<List<PartnerType>>(json, _jsonOptions) ?? new List<PartnerType>();
                return types;
            }
            else
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка загрузки типов: {response.StatusCode}");
                return new List<PartnerType>();
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Исключение при загрузке типов: {ex.Message}");
            return new List<PartnerType>();
        }
    }

    public async Task<List<PartnerProductHistory>> GetPartnerHistoryAsync(int partnerId)
    {
        try
        {
            var response = await _httpClient.GetAsync($"Partners/{partnerId}/history");
            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<List<PartnerProductHistory>>(json, _jsonOptions) ?? new List<PartnerProductHistory>();
            }
            return new List<PartnerProductHistory>();
        }
        catch (Exception ex)
        {
            await ShowError("Ошибка", $"Не удалось загрузить историю: {ex.Message}");
            return new List<PartnerProductHistory>();
        }
    }

    public async Task<int> CalculateMaterialAsync(int productTypeId, int materialTypeId, int quantity, double width, double length)
    {
        try
        {
            var request = new
            {
                ProductTypeId = productTypeId,
                MaterialTypeId = materialTypeId,
                Quantity = quantity,
                Width = width,
                Length = length
            };

            var json = JsonSerializer.Serialize(request, _jsonOptions);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync("MaterialCalculator/calculate", content);

            if (response.IsSuccessStatusCode)
            {
                var resultJson = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<int>(resultJson, _jsonOptions);
            }
            return -1;
        }
        catch
        {
            return -1;
        }
    }

    public async Task<List<ProductTypeItem>> GetProductTypesAsync()
    {
        try
        {
            var response = await _httpClient.GetAsync("MaterialCalculator/producttypes");
            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<List<ProductTypeItem>>(json, _jsonOptions) ?? new List<ProductTypeItem>();
            }
            return new List<ProductTypeItem>();
        }
        catch (Exception ex)
        {
            await ShowError("Ошибка", $"Не удалось загрузить типы продукции: {ex.Message}");
            return new List<ProductTypeItem>();
        }
    }

    public async Task<List<MaterialTypeItem>> GetMaterialTypesAsync()
    {
        try
        {
            var response = await _httpClient.GetAsync("MaterialCalculator/materialtypes");
            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<List<MaterialTypeItem>>(json, _jsonOptions) ?? new List<MaterialTypeItem>();
            }
            return new List<MaterialTypeItem>();
        }
        catch (Exception ex)
        {
            await ShowError("Ошибка", $"Не удалось загрузить типы материалов: {ex.Message}");
            return new List<MaterialTypeItem>();
        }
    }

    private async Task ShowError(string title, string message)
    {
        try
        {
            if (Application.Current?.MainPage != null)
                await Application.Current.MainPage.DisplayAlert(title, message, "OK");
        }
        catch { }
    }
}


