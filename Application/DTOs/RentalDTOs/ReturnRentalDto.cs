using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs.RentalDTOs
{
    public class ReturnRentalDto
    {
        public string? Condition { get; set; }          // qaytgandagi holat izohi
        public decimal DamageFee { get; set; }          // shikast uchun ushlab qolinadigan summa (0 = yo'q)
    }
}
