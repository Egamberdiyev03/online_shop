using Application.DTOs.RentalDTOs;
using Application.Extentions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces.IRentalInterfaces
{
    internal interface IRentalService
    {
        // Narx va bandlikni oldindan ko'rsatish (hech narsa saqlanmaydi)
        Task<ResponseModel<RentalQuoteDto>> GetQuoteAsync(RentalRequestDto dto);

        // Buyurtma yaratish (tranzaksiya ichida bandlikni qayta tekshiradi)
        Task<ResponseModel<RentalDto>> CreateRentalAsync(int userId, RentalRequestDto dto);

        Task<ResponseModel<List<RentalDto>>> GetMyRentalsAsync(int userId);
        Task<ResponseModel<RentalDto>> GetByIdAsync(int userId, int rentalId);

        // Faqat Pending/Confirmed holatda bekor qilinadi
        Task<ResponseModel<string>> CancelAsync(int userId, int rentalId);
    }
}
