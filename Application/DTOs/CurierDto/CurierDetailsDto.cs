using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs.CurierDto
{
    public class CurierDetailsDto : CurierResponseDto
    {
        public string? BankAccountNumber { get; set; } // faqat o'zi yoki admin ko'rsin

        public int TotalDeliveredOrders { get; set; }
        public decimal CashCollected { get; set; }
        public decimal CashHandedOver { get; set; }
        public decimal CashDebt => CashCollected - CashHandedOver;

        public List<CurierOrderDto> RecentOrders { get; set; } = new();
    }
}
