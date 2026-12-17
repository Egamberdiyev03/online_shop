using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs.RentalDTOs
{
    public class RentalItemDto
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = "";
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public RentalPriceUnit Unit { get; set; }
        public int Periods { get; set; }
        public decimal DepositPerUnit { get; set; }
        public decimal Subtotal { get; set; }
    }
}
