using Application.DTOs.RentalDTOs;
using Application.Extentions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces.IRentalInterfaces
{
    internal interface IRentalCurierService
    {
        Task<ResponseModel<List<RentalDto>>> GetMyDeliveriesAsync(int curierUserId);

        // Mijozga yetkazildi: OutForDelivery -> Active (ijara boshlanadi)
        Task<ResponseModel<string>> MarkDeliveredToCustomerAsync(int curierUserId, int rentalId);

        // Mijozdan qaytarib olinadi: ReturnRequested -> kuryer olib ketdi
        Task<ResponseModel<string>> MarkPickedUpFromCustomerAsync(int curierUserId, int rentalId);
    }
}
