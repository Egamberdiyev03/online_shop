using Application.DTOs.RentalDTOs;
using Application.Extentions;
using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces.IRentalInterfaces
{
    public interface IRentalAdminService
    {
        Task<ResponseModel<PagedResult<RentalDto>>> GetByBranchAsync(int branchId, PagedQuery q , RentalStatus? status = null);

        // Pending -> Confirmed
        Task<ResponseModel<string>> ConfirmAsync(int rentalId);
        Task<ResponseModel<string>> RejectAsync(int rentalId, string reason);

        // Kuryer biriktirish (yetkazish uchun)
        Task<ResponseModel<string>> AssignCurierAsync(int rentalId, int curierProfileId);

        // Qaytgan mahsulotni qabul qilish: Returned
        Task<ResponseModel<string>> MarkReturnedAsync(int rentalId, ReturnRentalDto dto);

        // Garovni qaytarib (yoki shikast ushlab) yopish: Closed
        Task<ResponseModel<string>> CloseAndRefundDepositAsync(int rentalId);

        // Mahsulotga ijara sozlamalarini berish
        Task<ResponseModel<string>> SetProductRentalSettingsAsync(int productId, ProductRentalSettingsDto dto);
        Task<ResponseModel<ProductRentalSettingsDto>> GetProductRentalSettingsAsync(int productId);
    }
}
