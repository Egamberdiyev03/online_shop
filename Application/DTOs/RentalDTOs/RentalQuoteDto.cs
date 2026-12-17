using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs.RentalDTOs
{
    public class RentalQuoteDto
    {
        public bool IsAvailable { get; set; }           // hammasi bo'sh va yetkazish mumkin
        public string? Error { get; set; }
        public List<RentalQuoteLineDto> Lines { get; set; } = new();
        public decimal RentTotal { get; set; }
        public decimal DepositTotal { get; set; }
        public decimal DeliveryFee { get; set; }
        public double DistanceKm { get; set; }
        public decimal GrandTotal { get; set; }
    }
}
