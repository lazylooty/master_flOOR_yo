using System;
using System.Collections.Generic;

namespace master_floor_api.Models;

public partial class MaterialType
{
    public int MaterialTypeId { get; set; }

    public string? MaterialTypeName { get; set; }

    public decimal? PercentReject { get; set; }

    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}
