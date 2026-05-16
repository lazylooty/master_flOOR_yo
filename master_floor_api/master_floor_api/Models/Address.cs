
namespace master_floor_api.Models
{
    public partial class Address
    {
        public int AddressId { get; set; }
        public string Index { get; set; }
        public string Region { get; set; }
        public string City { get; set; }
        public string Street { get; set; }
        public string House { get; set; }
        
        public virtual ICollection<Partner> Partners { get; set; }
    }
}