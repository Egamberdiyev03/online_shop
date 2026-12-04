using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services.DeliveryServices
{
    internal class DeliveryFeeOptions
    {
        public List<DeliveryZone> Zones { get; set; } = new()
        {
            new() { UpToKm = 5,  Price = 15000 },
            new() { UpToKm = 10, Price = 20000 },
            new() { UpToKm = 15, Price = 25000 },
            new() { UpToKm = 20, Price = 30000 },
        };

        public decimal FreeDeliveryFrom { get; set; } = 0;   // shu summadan yuqori buyurtma bepul (0 = o'chirilgan)
        public decimal PeakMultiplier { get; set; } = 1;     // 1 = o'chirilgan; masalan 1.3 = +30%
        public int PeakStartHour { get; set; } = 18;         
        public int PeakEndHour { get; set; } = 20;
        public decimal RoundTo { get; set; } = 500;
    }
}
