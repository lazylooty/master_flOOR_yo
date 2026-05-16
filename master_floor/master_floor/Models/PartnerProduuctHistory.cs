using System.Text.Json.Serialization;

namespace master_floor.Models;

public class PartnerProductHistory
{
    [JsonPropertyName("productName")]
    public string ProductName { get; set; } = string.Empty;

    [JsonPropertyName("quantity")]
    public int Quantity { get; set; }

    [JsonPropertyName("saleDate")]
    public DateOnly? SaleDate { get; set; }

    [JsonPropertyName("minPrice")]
    public decimal? MinPrice { get; set; }

    public string FormattedSaleDate => SaleDate?.ToString("dd.MM.yyyy") ?? "Дата не указана";
}
