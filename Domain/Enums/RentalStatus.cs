using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Enums
{
    public enum RentalStatus
    {
        Pending = 1,         // mijoz yubordi, tasdiq kutilmoqda
        Confirmed = 2,       // tasdiqlandi, yetkazishga tayyorlanmoqda
        OutForDelivery = 3,  // kuryer olib ketdi
        Active = 4,          // mijozda (ijara boshlandi)
        ReturnRequested = 5, // qaytarish kerak / kuryer olib ketishga boradi
        Returned = 6,        // mahsulot qaytdi, tekshirilmoqda
        Closed = 7,          // garov qaytarildi, yopildi
        Cancelled = 8
    }
}
