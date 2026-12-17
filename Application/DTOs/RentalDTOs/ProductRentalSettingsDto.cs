using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs.RentalDTOs
{
    public class ProductRentalSettingsDto
    {
        public bool? IsRentable { get; set; }
        public int? RentableQuantity { get; set; }
        public decimal? RentPrice { get; set; }
        public RentalPriceUnit? RentUnit { get; set; }
        public int? MinRentPeriod { get; set; } = 1;
        public int? MaxRentPeriod { get; set; }
        public decimal? DepositAmount { get; set; }
    }
}
