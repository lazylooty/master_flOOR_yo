using System.Text.Json.Serialization;

namespace master_floor.Models;

public class PartnerType
{
    [JsonPropertyName("partnerTypeId")]
    public int PartnerTypeId { get; set; }

    [JsonPropertyName("typeName")]
    public string TypeName { get; set; } = "";
}