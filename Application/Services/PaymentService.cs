using Application.DTOs.CurierDto;
using Application.DTOs.Order;
using Application.DTOs.OrderItem;
using Application.DTOs.Payment;
using Application.Extentions;
using Application.Interfaces;
using AutoMapper;
using DataAccess.Filter;
using DataAccess.Repositories;
using Domain.Entities;
using Domain.Enums;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly IRepository<Payment> _payRepo;
        private readonly IRepository<Order> _orderRepo;
        private readonly IRepository<User> _userRepo;
        private readonly IRepository<Product> _prodRepo;
        private readonly INotificationService _notifyService;
        private readonly IRepository<CurierCashHandover> _handoverRepo;
        private readonly IRepository<CurierProfile> _curierRepo;
        private readonly IMapper _mapper;

        public PaymentService(
            IRepository<Payment> payRepo,
            IRepository<Order> orderRepo,
            IRepository<User> userRepo,
            IRepository<Product> prodRepo,
            IMapper mapper,
            IRepository<CurierCashHandover> handoverRepo,
            IRepository<CurierProfile> curierRepo,
        INotificationService notifyService)
        {
            _payRepo = payRepo;
            _orderRepo = orderRepo;
            _userRepo = userRepo;
            _prodRepo = prodRepo;
            _handoverRepo = handoverRepo;
            _curierRepo = curierRepo;
            _mapper = mapper;
            _notifyService = notifyService;
        }
        public async Task<ResponseModel<PaymentDto>> CreatePaymentAsync(int userId,CreatePaymentDto dto)
        {
            var order = await _orderRepo.GetByIdAsync(dto.OrderId);

            if (order == null)
                return new("sizda faol buyurtma mavjud emas", HttpStatusCode.NotFound);

            if (order.UserId != userId)
                return new("Bu buyurtma sizga tegishli emas", HttpStatusCode.Forbidden);

            if (order.Status is not (OrderStatus.Pending or OrderStatus.Confirmed))
                return new("Bu holatdagi buyurtmaga to'lov yaratib bo'lmaydi", HttpStatusCode.BadRequest);

            if (dto.PaymentMethod != PaymentMethods.Cash && dto.PaymentMethod != PaymentMethods.CardTransfer)
                return new("To'lov usuli noto'g'ri", HttpStatusCode.BadRequest);

            if (dto.PaymentMethod == PaymentMethods.CardTransfer && string.IsNullOrWhiteSpace(dto.ChekUrl))
                return new("Karta orqali to'lovda chek yuklash shart", HttpStatusCode.BadRequest);

            var hasActive = await _payRepo.GetAsQueryable()
               .AnyAsync(p => p.OrderId == order.Id && (p.Status == PaymentStatus.Pending || p.Status == PaymentStatus.Completed));

            if (hasActive)
                return new("Bu buyurtma uchun to'lov allaqachon mavjud", HttpStatusCode.BadRequest);

            var payment = new Payment
            {
                OrderId = order.Id,
                Amount = order.TotalPrice + order.DeliveryFee,
                PaymentMethod = dto.PaymentMethod,
                ChekUrl = dto.ChekUrl,
                TransactionNote = dto.TransactionNote,
                Status = PaymentStatus.Pending,
                CreatedAt = DateTime.UtcNow
            };

            await _payRepo.AddAsync(payment);
            await _payRepo.SaveChangesAsync();

            if (payment.PaymentMethod == PaymentMethods.CardTransfer)
            {
                try
                {
                    // Adminlarga (SuperAdmin va shu filial mudirlariga) chek kelgani haqida xabar yuborish
                    var adminUsers = await _userRepo.GetAsQueryable()
                        .Where(u => u.Role == Role.SuperAdmin || (u.Role == Role.BranchManager && u.CompanyBranchId == order.CompanyBranchId))
                        .Select(u => u.Id)
                        .ToListAsync();

                    if (adminUsers.Any())
                    {
                        await _notifyService.SendToUsersAsync(adminUsers, NotificationFactory.PaymentReceiptPending(order.Id, order.CompanyBranchId));
                    }
                }
                catch { }
            }
            
            return new("To'lov muvaffaqiyatli amalga oshirildi", HttpStatusCode.OK, _mapper.Map<PaymentDto>(payment));
        }

        public async Task<ResponseModel<PaymentDto>> ConfirmPaymentAsync(int paymentId, int adminId)
        {
            var payment = await _payRepo.GetAsQueryable()
                .Include(p => p.Order)
                .FirstOrDefaultAsync(p => p.Id == paymentId);

            if (payment == null)
                return new("To'lov topilmadi", HttpStatusCode.NotFound);

            if (payment.Status != PaymentStatus.Pending)
                return new("Faqat kutilayotgan tolovni tasdiqlash mumkin", HttpStatusCode.BadRequest);

            if (payment.PaymentMethod == PaymentMethods.Cash)
                return new("Naqd to'lovni kuryer tasdiqlaydi", HttpStatusCode.BadRequest);

            if (payment.Status == PaymentStatus.Completed)
                return new("To'lov allaqachon tasdiqlangan", HttpStatusCode.BadRequest);

            if (payment.Status == PaymentStatus.Cancelled)
                return new("To`lov rad etilgan", HttpStatusCode.BadRequest);

            if (payment.Order != null && payment.Order.Status == OrderStatus.Cancelled)
                return new("Bu buyurtma bekor qilingan", HttpStatusCode.BadRequest);

            payment.Status = PaymentStatus.Completed;
            payment.ConfirmedByUserId = adminId;
            payment.ConfirmedAt = DateTime.UtcNow;

            if (payment.Order.Status == OrderStatus.Pending)
                payment.Order.Status = OrderStatus.Confirmed;

            await _payRepo.SaveChangesAsync();

            try
            {
                if (payment.Order != null)
                {
                    await _notifyService.SendAsync(payment.Order.UserId, NotificationFactory.PaymentSucceeded(payment.Order.Id, adminId));
                }
            }
            catch { }

            return new("To'lov muvaffaqiyatli tasdiqlandi", HttpStatusCode.OK, _mapper.Map<PaymentDto>(payment));
        }

        public async Task<ResponseModel<List<PaymentDto>>> GetAllPaymentsAsync(PaymentStatus? status, int? branchId)
        {
            var payments = await _payRepo.GetAsQueryable()
                .AsNoTracking()
                .Include(p => p.Order)
                .Where(p => (!status.HasValue || p.Status == status) && (!branchId.HasValue || p.Order.CompanyBranchId == branchId))
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();

            var paymentdtos = _mapper.Map<List<PaymentDto>>(payments);

            return new("To'lovlar muvaffaqiyatli olindi", HttpStatusCode.OK, paymentdtos);
        }

        public async Task<ResponseModel<PaymentDto>> GetPaymentByOrderIdAsync(int orderId, int userId = 0)
        {
            var query = _payRepo.GetAsQueryable()
                .AsNoTracking()
                .Include(p => p.Order)
                .Where(p => p.OrderId == orderId);

            if (userId > 0)
            {
                query = query.Where(p => p.Order.UserId == userId);
            }

            var payment = await query.FirstOrDefaultAsync();

            if (payment == null)
                return new("To'lov topilmadi", HttpStatusCode.NotFound);

            return new("To'lov muvaffaqiyatli olindi", HttpStatusCode.OK, _mapper.Map<PaymentDto>(payment));
        }

        public async Task<ResponseModel<PaymentDto>> RejectPaymentAsync(RejectPaymentDto dto, int adminId)
        {
            var payment = await _payRepo.GetAsQueryable()
                .Include(p => p.Order)
                .ThenInclude(p=>p.OrderItems)
                .FirstOrDefaultAsync(d => d.Id == dto.PaymentId);

            if (payment == null)
                return new("To'lov topilmadi", HttpStatusCode.NotFound);

            if (payment.Status != PaymentStatus.Pending)
                return new("Faqat kutilayotgan to'lovni rad etish mumkin", HttpStatusCode.BadRequest);

            if (string.IsNullOrWhiteSpace(dto.Reason))
                return new("Rad etish sababini kiriting", HttpStatusCode.BadRequest);

            payment.Status = PaymentStatus.Failed;
            payment.ConfirmedByUserId = adminId;
            payment.RejectionReason = dto.Reason;
            payment.ConfirmedAt = DateTime.UtcNow;

            if (payment.Order != null && payment.Order.Status == OrderStatus.Pending)
            {
                payment.Order.CurierProfileId = null;
                payment.Order.Status = OrderStatus.Cancelled;

                if (payment.Order.OrderItems != null && payment.Order.OrderItems.Any())
                {
                    var productIds = payment.Order.OrderItems.Select(i => i.ProductId).ToList();
                    var products = await _prodRepo.GetAsQueryable()
                        .Where(p => productIds.Contains(p.Id))
                        .ToListAsync();
                    foreach (var item in payment.Order.OrderItems)
                    {
                        var product = products.FirstOrDefault(p => p.Id == item.ProductId);
                        if (product != null)
                        {
                            product.Quantity += item.Quantity; // Omborga qaytaramiz
                            await _prodRepo.UpdateAsync(product);
                        }
                    }
                }
            }

            await _payRepo.SaveChangesAsync();
            try
            {
                if (payment.Order != null)
                {
                    await _notifyService.SendAsync(
                        payment.Order.UserId,
                        NotificationFactory.CancelledForCustomer(
                            payment.Order.Id,
                            payment.Order.CompanyBranchId,
                            $"To'lov rad etildi: {dto.Reason}"
                        )
                    );
                }
            }
            catch { }
            return new("To'lov rad etildi", HttpStatusCode.OK, _mapper.Map<PaymentDto>(payment));
        }

        public async Task<ResponseModel<string>> UploadReceiptAsync(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return new("Fayl topilmadi", HttpStatusCode.BadRequest);

            if (file.Length > 5 * 1024 * 1024)
                return new("Fayl hajmi 5MB dan oshmasligi kerak", HttpStatusCode.BadRequest);

            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".pdf" };

            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();

            if (!allowedExtensions.Contains(extension))
                return new("Faqat .jpg, .jpeg, .png, .pdf fayllar qabul qilinadi", HttpStatusCode.BadRequest);

            var receipsfolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Receipts");

            if (!Directory.Exists(receipsfolder))
                Directory.CreateDirectory(receipsfolder);

            var uniqueFileName = $"{Guid.NewGuid()}{extension}";

            using (var stream = new FileStream(Path.Combine(receipsfolder, uniqueFileName), FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            var fileUrl = $"/Receipts/{uniqueFileName}";

            return new("Fayl muvaffaqiyatli yuklandi", HttpStatusCode.OK, fileUrl);
        }

        public async Task<ResponseModel<PagedResult<PaymentDto>>> GetPaymentsByUserId(int userId, PagedQuery filter)
        {
            var query = _payRepo.GetAsQueryable()
                .AsNoTracking()
                .Where(p => p.Order.UserId == userId);

            if(filter.Filters != null && filter.Filters.Any())
            {
                query = query.ApplyFilters(filter.Filters);
            }

            if(!string.IsNullOrWhiteSpace(filter.SortBy))
            {
                query = query.ApplySorting(filter.SortBy, filter.IsDescending);
            }
            else
            {
                query = query.OrderByDescending(p => p.CreatedAt).ThenByDescending(p => p.Id);
            }

            var payments = await query
                .Select(s=> new PaymentDto
                {
                    Id = s.Id,
                    OrderId = s.OrderId,
                    Amount = s.Amount,
                    Status = s.Status,
                    ChekUrl = s.ChekUrl,
                    PaymentMethod = s.PaymentMethod,
                    TransactionNote = s.TransactionNote,
                    CreatedAt = s.CreatedAt,
                    ConfirmedAt = s.ConfirmedAt,
                    RejectionReason = s.RejectionReason,
                    ConfirmedByUserId = s.ConfirmedByUserId,
                    BranchName = s.Order.CompanyBranch.Name,
                    OrderCreatedAt = s.Order.CreatedAt
                }).ToPagedListAsync(filter.PageNumber, filter.PageSize);

            return new("Muvaffaqiyatli", HttpStatusCode.OK, payments);
        }

        public async Task<ResponseModel<bool>> CurierCollectCashAsync(int userId, int orderId)
        {
            var order = await _orderRepo.GetAsQueryable()
                .Include(o => o.CurierProfile)
                .FirstOrDefaultAsync(o => o.Id == orderId);

            if (order == null)
                return new("Buyurtma topilmadi", HttpStatusCode.NotFound);

            // Faqat shu buyurtmaning kuryeri
            if (order.CurierProfile == null || order.CurierProfile.UserId != userId)
                return new("Bu buyurtma sizga biriktirilmagan", HttpStatusCode.Forbidden);

            // Faqat yo'ldagi buyurtma
            if (order.Status != OrderStatus.Shipped)
                return new("Buyurtma Shipped holatida bo'lishi kerak", HttpStatusCode.BadRequest);

            var payment = await _payRepo.GetAsQueryable()
                .FirstOrDefaultAsync(p => p.OrderId == orderId && p.Status != PaymentStatus.Failed);

            if (payment != null)
            {
                if (!string.Equals(payment.PaymentMethod, "Cash", StringComparison.OrdinalIgnoreCase))
                    return new("Bu buyurtma naqd to'lov emas", HttpStatusCode.BadRequest);

                if (payment.Status == PaymentStatus.Completed)
                    return new("To'lov allaqachon tasdiqlangan", HttpStatusCode.BadRequest);
            }

            await using var tx = await _payRepo.BeginTransactionAsync();
            try
            {
                if (payment == null)
                {
                    payment = new Payment
                    {
                        OrderId = order.Id,
                        PaymentMethod = "Cash",
                        CreatedAt = DateTime.UtcNow
                    };
                    await _payRepo.AddAsync(payment);
                }

                payment.Amount = order.TotalPrice+order.DeliveryFee;              
                payment.Status = PaymentStatus.Completed;
                payment.CurierProfileId = order.CurierProfileId;
                payment.ConfirmedByUserId = userId;
                payment.ConfirmedAt = DateTime.UtcNow;

                order.Status = OrderStatus.Delivered;

                await _payRepo.SaveChangesAsync();
                await tx.CommitAsync();
            }
            catch
            {
                await tx.RollbackAsync();
                throw;
            }

            try
            {
                await _notifyService.SendAsync(order.UserId,
                    NotificationFactory.Completed(order.Id, order.CompanyBranchId, false));
            }
            catch { }

            return new(true);
        }

        public async Task<ResponseModel<CurierCashSummaryDto>> GetSummary(int curierProfileId, int? branchId)
        {
            var collected = await _payRepo.GetAsQueryable().AsNoTracking()
                .Where(p => p.CurierProfileId == curierProfileId
                && p.PaymentMethod == PaymentMethods.Cash
                && p.Status == PaymentStatus.Completed
                && (branchId == null || p.Order.CompanyBranchId == branchId))
                .SumAsync(p => (decimal?)p.Amount) ?? 0;

            var handedOver = await _handoverRepo.GetAsQueryable().AsNoTracking()
                .Where(h => h.CurierProfileId == curierProfileId
                         && (branchId == null || h.CompanyBranchId == branchId))
                .SumAsync(h => (decimal?)h.Amount) ?? 0;

            return new("Muvaffaqiyatli", HttpStatusCode.OK,
                new CurierCashSummaryDto { Collected = collected, HandedOver = handedOver });
        }

        public async Task<ResponseModel<bool>> HandOverCash(int receiverUserId, HandOverCashDto dto)
        {

            var receiver = await _userRepo.GetByIdAsync(receiverUserId);
            if (receiver == null)
                return new("Foydalanuvchi topilmadi", HttpStatusCode.NotFound);

            // Faqat SuperAdmin yoki shu filial mudiri qabul qila oladi
            if (receiver.Role != Role.SuperAdmin &&
                !(receiver.Role == Role.BranchManager && receiver.CompanyBranchId == dto.CompanyBranchId))
                return new("Siz bu filial uchun pul qabul qila olmaysiz", HttpStatusCode.Forbidden);

            var summary = (await GetSummary(dto.CurierProfileId, dto.CompanyBranchId)).result!;

            if (dto.Amount > summary.Debt)
                return new($"Kuryer qarzi {summary.Debt} so'm, undan ko'p qabul qilib bo'lmaydi", HttpStatusCode.BadRequest);

            await _handoverRepo.AddAsync(new CurierCashHandover
            {
                CurierProfileId = dto.CurierProfileId,
                CompanyBranchId = dto.CompanyBranchId,
                Amount = dto.Amount,
                HandedOverAt = DateTime.UtcNow,
                ReceivedByUserId = receiverUserId,
                Note = dto.Note
            });
            await _handoverRepo.SaveChangesAsync();

            return new(true);
        }

        public async Task<ResponseModel<CurierCashSummaryDto>> GetMySummary(int userId, int? branchId)
        {
            var curierId = await _curierRepo.GetAsQueryable()
                .Where(c => c.UserId == userId)
                .Select(c => (int?)c.Id)
                .FirstOrDefaultAsync();

            if (curierId == null)
                return new("Kuryer profili topilmadi", HttpStatusCode.NotFound);

            return await GetSummary(curierId.Value, branchId);
        }

        public static class PaymentMethods
        {
            public const string Cash = "Cash";
            public const string CardTransfer = "CardTransfer";
        }
    }
}
