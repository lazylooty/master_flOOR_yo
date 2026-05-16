using System.Text.Json.Serialization;

namespace master_floor.Models
{
    public class ProductTypeItem
    {
        [JsonPropertyName("productTypeId")]
        public int Id { get; set; }

        [JsonPropertyName("productTypeName")]
        public string Name { get; set; } = string.Empty;

        [JsonPropertyName("productTypeCoefficient")]
        public decimal? Coefficient { get; set; }
    }

    public class MaterialTypeItem
    {
        [JsonPropertyName("materialTypeId")]
        public int Id { get; set; }

        [JsonPropertyName("materialTypeName")]
        public string Name { get; set; } = string.Empty;

        [JsonPropertyName("percentReject")]
        public decimal? PercentReject { get; set; }
    }
}