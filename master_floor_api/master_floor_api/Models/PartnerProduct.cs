using System;
using System.Collections.Generic;

namespace master_floor_api.Models;

public partial class PartnerProduct
{
    public int PartnerProductsId { get; set; }

    public int? ProductId { get; set; }

    public int? PartnerId { get; set; }

    public int? QuantityProduct { get; set; }

    public DateOnly? DateSale { get; set; }

    public virtual Partner? Partner { get; set; }

    public virtual Product? Product { get; set; }
}
