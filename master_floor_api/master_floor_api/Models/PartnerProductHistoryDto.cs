namespace master_floor_api.Models
{
    public class PartnerProductHistoryDto
    {
        public string ProductName { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public DateOnly? SaleDate { get; set; }
        public decimal? MinPrice { get; set; }
    }
}
