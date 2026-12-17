using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs.RentalDTOs
{
    public class RentalQuoteLineDto
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = "";
        public int Quantity { get; set; }
        public int Periods { get; set; }
       // public RentalPriceUnit Unit { get; set; }
        public decimal Subtotal { get; set; }
        public decimal Deposit { get; set; }
        public int FreeQuantity { get; set; }           // shu davrda bo'sh donalar soni
        public bool IsAvailable { get; set; }
        public string? Error { get; set; }
    }
}
