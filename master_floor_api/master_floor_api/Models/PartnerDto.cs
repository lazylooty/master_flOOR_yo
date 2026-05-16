namespace master_floor_api.Models
{
    public class PartnerDto
    {
        public int PartnerId { get; set; }
        public string PartnerName { get; set; }
        public int? PartnerTypeId { get; set; }
        public string DirectorLastName { get; set; }
        public string DirectorFirstName { get; set; }
        public string DirectorPatronymic { get; set; }
        public string Phone { get; set; }
        public int? Rating { get; set; }
        public string Email { get; set; }
        public string Inn { get; set; }
        public string Index { get; set; }
        public string Region { get; set; }
        public string City { get; set; }
        public string Street { get; set; }
        public string House { get; set; }
    }
}