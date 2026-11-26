using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Enums
{
    public enum OrderStatus
    {
        Pending,           // Kutilmoqda
        Confirmed,         // Tasdiqlangan
        AssignedToCourier, // Kuryerga biriktirilgan
        Shipped,           // Kuryer tomonidan jo'natildi
        Delivered,         // Yetkazildi 
        Cancelled ,         // Bekor qilindi
        DeliveryFailed     // Yetkazib berish muvaffaqiyatsiz bo'ldi mijoz telni olmayapti yoki boshqa sabablar
    }
}
