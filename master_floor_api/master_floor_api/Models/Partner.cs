using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace master_floor_api.Models;

public partial class Partner
{
 
        public int PartnerId { get; set; }
        public int? PartnerTypeId { get; set; }
        public string PartnerName { get; set; }
        public string DirectorLastName { get; set; }
        public string DirectorFirstName { get; set; }
        public string DirectorPatronymic { get; set; }
        public string Inn { get; set; }
        public int? Rating { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public int? AddressId { get; set; }

        public virtual Address Address { get; set; }
        public virtual PartnerType PartnerType { get; set; }
        public virtual ICollection<PartnerProduct> PartnerProducts { get; set; }


[NotMapped]
        public int TotalSalesQuantity { get; set; }

        [NotMapped]
        public double DiscountPercent
        {
            get
            {
                if (TotalSalesQuantity < 10000) return 0;
                if (TotalSalesQuantity >= 10000 && TotalSalesQuantity < 50000) return 5;
                if (TotalSalesQuantity >= 50000 && TotalSalesQuantity < 300000) return 10;
                return 15;
            }
        }

        [NotMapped]
        public string FullDirectorName
        {
            get
            {
                string fullName = $"{DirectorLastName} {DirectorFirstName}";
                if (!string.IsNullOrEmpty(DirectorPatronymic))
                    fullName += $" {DirectorPatronymic}";
                return fullName;
            }
        }
    }


