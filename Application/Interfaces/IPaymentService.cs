using Application.DTOs.CurierDto;
using Application.DTOs.Payment;
using Application.Extentions;
using Domain.Enums;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces
{
    public interface IPaymentService
    {
        Task<ResponseModel<PaymentDto>> CreatePaymentAsync(int userId, CreatePaymentDto dto);
        Task<ResponseModel<PaymentDto>> ConfirmPaymentAsync(int paymentId, int adminId);
        Task<ResponseModel<PaymentDto>> GetPaymentByOrderIdAsync(int orderId, int userId = 0);
        Task<ResponseModel<List<PaymentDto>>> GetAllPaymentsAsync(PaymentStatus? status, int? branchId);
        Task<ResponseModel<PaymentDto>> RejectPaymentAsync(RejectPaymentDto dto, int adminId);
        Task<ResponseModel<PagedResult<PaymentDto>>> GetPaymentsByUserId(int userId, PagedQuery filter);
        Task<ResponseModel<string>> UploadReceiptAsync(IFormFile file);

        Task<ResponseModel<bool>> CurierCollectCashAsync(int userId, int orderId);

        Task<ResponseModel<CurierCashSummaryDto>> GetSummary(int curierProfileId, int? branchId);
        Task<ResponseModel<bool>> HandOverCash(int receiverUserId, HandOverCashDto dto);
        Task<ResponseModel<CurierCashSummaryDto>> GetMySummary(int userId, int? branchId);

        // Task<ResponseModel<CurierCashSummaryDto>> GetCurierCashSummaryAsync(int curierProfileId);
        // Task<ResponseModel<bool>> HandOverCashAsync(int adminUserId, HandOverCashDto dto);
    }
}
