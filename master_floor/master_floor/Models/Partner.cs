using System.Text.Json.Serialization;

namespace master_floor.Models;

public class Partner
{
    private string _phone = string.Empty;

    [JsonPropertyName("partnerId")]
    public int PartnerId { get; set; }

    [JsonPropertyName("partnerTypeId")]
    public int? PartnerTypeId { get; set; }

    [JsonPropertyName("partnerName")]
    public string PartnerName { get; set; } = string.Empty;

    [JsonPropertyName("directorLastName")]
    public string DirectorLastName { get; set; } = string.Empty;

    [JsonPropertyName("directorFirstName")]
    public string DirectorFirstName { get; set; } = string.Empty;

    [JsonPropertyName("directorPatronymic")]
    public string DirectorPatronymic { get; set; } = string.Empty;

    [JsonPropertyName("inn")]
    public string Inn { get; set; } = string.Empty;

    [JsonPropertyName("rating")]
    public int? Rating { get; set; }

    [JsonPropertyName("email")]
    public string Email { get; set; } = string.Empty;

    [JsonPropertyName("phone")]
    public string Phone
    {
        get => FormatPhoneNumber(_phone);
        set => _phone = value ?? string.Empty;
    }

    [JsonPropertyName("addressId")]
    public int? AddressId { get; set; }

    [JsonPropertyName("index")]
    public string Index { get; set; } = string.Empty;

    [JsonPropertyName("region")]
    public string Region { get; set; } = string.Empty;

    [JsonPropertyName("city")]
    public string City { get; set; } = string.Empty;

    [JsonPropertyName("street")]
    public string Street { get; set; } = string.Empty;

    [JsonPropertyName("house")]
    public string House { get; set; } = string.Empty;

    [JsonPropertyName("totalSalesQuantity")]
    public int TotalSalesQuantity { get; set; }

    [JsonPropertyName("discountPercent")]
    public double DiscountPercent { get; set; }

    [JsonPropertyName("partnerTypeName")]
    public string PartnerTypeName { get; set; } = string.Empty;

    [JsonIgnore]
    public string FullDirectorName => $"{DirectorLastName} {DirectorFirstName} {DirectorPatronymic}".Trim();

    // Форматирует номер телефона: +7 (XXX) XXX-XX-XX
    private string FormatPhoneNumber(string phone)
    {
        if (string.IsNullOrEmpty(phone)) return string.Empty;

        var digits = new string(phone.Where(char.IsDigit).ToArray());

        if (digits.Length == 11 && digits[0] == '7')
            return $"+7 ({digits.Substring(1, 3)}) {digits.Substring(4, 3)}-{digits.Substring(7, 2)}-{digits.Substring(9, 2)}";
        else if (digits.Length == 11 && digits[0] == '8')
            return $"+7 ({digits.Substring(1, 3)}) {digits.Substring(4, 3)}-{digits.Substring(7, 2)}-{digits.Substring(9, 2)}";
        else if (digits.Length == 10)
            return $"+7 ({digits.Substring(0, 3)}) {digits.Substring(3, 3)}-{digits.Substring(6, 2)}-{digits.Substring(8, 2)}";

        return phone;
    }
}