using System;
using System.Collections.Generic;

namespace master_floor_api.Models;

public partial class Product
{
    public int ProductId { get; set; }

    public int? ProductTypeId { get; set; }

    public string? ProductName { get; set; }

    public int? ArticleNumber { get; set; }
    
    public decimal? MinPrice { get; set; }

    public int? MaterialTypeId { get; set; }

    public virtual MaterialType? MaterialType { get; set; }

    public virtual ICollection<PartnerProduct> PartnerProducts { get; set; } = new List<PartnerProduct>();

    public virtual ProductsType? ProductType { get; set; }
}
