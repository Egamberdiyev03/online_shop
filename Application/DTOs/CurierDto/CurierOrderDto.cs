using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs.CurierDto
{
    public class CurierOrderDto
    {
        public int OrderId { get; set; }
        public string Status { get; set; } = default!;
        public string DeliveryAddress { get; set; } = default!;
        public decimal TotalAmount { get; set; }
        public DateTime CreatedAt { get; set; }
        public PaymentShortDto? Payment { get; set; }
    }
}
