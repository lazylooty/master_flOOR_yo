using System;
using System.Collections.Generic;

namespace master_floor_api.Models;

public partial class ProductsType
{
    public int ProductTypeId { get; set; }

    public string? ProductTypeName { get; set; }

    public decimal? ProductTypeCoefficient { get; set; }

    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}
