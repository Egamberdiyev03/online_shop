using Application.DTOs.Payment;
using Application.Extentions;
using Application.Interfaces;
using Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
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
            => await _paymentService.CreatePaymentAsync(dto);

        [Authorize(Roles = "SuperAdmin,CompanyAdmin,BranchManager,BranchAdmin")]
        [HttpPost("confirm/{paymentId}")]
        public async Task<ResponseModel<PaymentDto>> ConfirmPayment(int paymentId)
        {
            var adminId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            return  await _paymentService.ConfirmPaymentAsync(paymentId, adminId);
        }
        
        [HttpGet("get-by-order/{orderId}")]
        public async Task<ResponseModel<PaymentDto>> GetPaymentByOrderId(int orderId, [FromQuery] int userId = 0)
             => await _paymentService.GetPaymentByOrderIdAsync(orderId, userId);
        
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
    }
}
