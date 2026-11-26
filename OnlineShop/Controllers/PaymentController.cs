using Application.DTOs.CurierDto;
using Application.DTOs.Payment;
using Application.Extentions;
using Application.Interfaces;
using Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics.Contracts;
using System.Security.Claims;

namespace OnlineShop.Controllers
{
    [Authorize]
    public class PaymentController : BaseController
    {
        private readonly IPaymentService _paymentService;
        public PaymentController(IPaymentService paymentService)
        {
            _paymentService = paymentService;
        }

        [HttpPost("create")]
        public async Task<ResponseModel<PaymentDto>> CreatePayment([FromBody] CreatePaymentDto dto)
            => await _paymentService.CreatePaymentAsync(User.GetUserId(),dto);

        [Authorize(Roles = "SuperAdmin,CompanyAdmin,BranchManager,BranchAdmin")]
        [HttpPost("confirm/{paymentId}")]
        public async Task<ResponseModel<PaymentDto>> ConfirmPayment(int paymentId)
        {
            var adminId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            return  await _paymentService.ConfirmPaymentAsync(paymentId, adminId);
        }
        
        [HttpGet("get-by-order/{orderId}")]
        public async Task<ResponseModel<PaymentDto>> GetPaymentByOrderId(int orderId)
        {
            var isStaff = User.IsInRole("SuperAdmin") || User.IsInRole("CompanyAdmin")
               || User.IsInRole("BranchManager");
            return await _paymentService.GetPaymentByOrderIdAsync(orderId, isStaff ? 0 : User.GetUserId());
        }
        
        [Authorize(Roles = "SuperAdmin,CompanyAdmin,BranchManager,BranchAdmin")]
        [HttpGet("get-all")] 
        public async Task<ResponseModel<List<PaymentDto>>> GetAllPayments([FromQuery] PaymentStatus? status, [FromQuery] int? branchId)
             => await _paymentService.GetAllPaymentsAsync(status, branchId);

        [Authorize(Roles = "SuperAdmin,CompanyAdmin,BranchManager,BranchAdmin")]
        [HttpPost("reject")]
        public async Task<ResponseModel<PaymentDto>> RejectPayment(RejectPaymentDto dto)
        {
            var adminId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
             return await _paymentService.RejectPaymentAsync(dto, adminId);
        }
        
        [HttpPost("upload-receipt")]
        public async Task<ResponseModel<string>> UploadReceipt(IFormFile file)
             => await _paymentService.UploadReceiptAsync(file);

        [HttpGet("get-by-user")]
        public async Task<ResponseModel<PagedResult<PaymentDto>>> GetPaymentsByUserId([FromQuery] PagedQuery filter)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            return  await _paymentService.GetPaymentsByUserId(userId, filter);
        }

        [Authorize(Roles = "Curier")]
        [HttpPut("orders/{orderId}/collect-cash")]
        public async Task<ResponseModel<bool>> CollectCash(int orderId)
             => await _paymentService.CurierCollectCashAsync(User.GetUserId(), orderId);

        // Kuryer o'z qarzini ko'radi
        [Authorize(Roles = "Curier")]
        [HttpGet("cash/my-summary")]
        public async Task<ResponseModel<CurierCashSummaryDto>> MySummary([FromQuery] int? branchId)
            => await _paymentService.GetMySummary(User.GetUserId(), branchId);

        // Admin: kuryer qarzi
        [Authorize(Roles = "SuperAdmin,BranchManager")]
        [HttpGet("cash/{curierProfileId}/summary")]
        public async Task<ResponseModel<CurierCashSummaryDto>> Summary(int curierProfileId, [FromQuery] int? branchId)
            => await _paymentService.GetSummary(curierProfileId, branchId);

        // Admin/mudir: kuryerdan pul qabul qilish
        [Authorize(Roles = "SuperAdmin,BranchManager")]
        [HttpPost("cash/handover")]
        public async Task<ResponseModel<bool>> HandOver(HandOverCashDto dto)
            => await _paymentService.HandOverCash(User.GetUserId(), dto);
    }
}
