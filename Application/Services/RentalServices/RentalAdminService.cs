using Application.DTOs.RentalDTOs;
using Application.Extentions;
using Application.Interfaces.IRentalInterfaces;
using DataAccess.Filter;
using DataAccess.Repositories;
using Domain.Entities;
using Domain.Enums;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Net;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services.RentalServices
{
    public class RentalAdminService : IRentalAdminService
    {
        private readonly IRepository<RentalOrder> _rentalOrderRepository;
        private readonly IRepository<Product> _productRepository;
        public RentalAdminService(IRepository<RentalOrder> rentalOrderRepository, IRepository<Product> productRepository)
        {
            _rentalOrderRepository = rentalOrderRepository;
            _productRepository = productRepository;
        }

        public async Task<ResponseModel<PagedResult<RentalDto>>> GetByBranchAsync(int branchId,  PagedQuery q,RentalStatus? status = null)
        {
            var query = _rentalOrderRepository.GetAsQueryable()
                .Where(o => o.CompanyBranchId==branchId);

            if (status.HasValue)
            {
                query = query.Where(o => o.Status == status.Value);
            }
            var result =await query
                .OrderByDescending(o => o.CreatedAt)
                .ThenByDescending(o => o.Id)
                .Select(ToDto)
                .ToPagedListAsync(q.PageNumber, q.PageSize);

            return new ("Success", HttpStatusCode.OK, result);
        }


        public Task<ResponseModel<string>> AssignCurierAsync(int rentalId, int curierProfileId)
        {
            throw new NotImplementedException();
        }

        public Task<ResponseModel<string>> CloseAndRefundDepositAsync(int rentalId)
        {
            throw new NotImplementedException();
        }

        public Task<ResponseModel<string>> ConfirmAsync(int rentalId)
        {
            throw new NotImplementedException();
        }

        public async Task<ResponseModel<ProductRentalSettingsDto>> GetProductRentalSettingsAsync(int productId)
        {
            var settings = await _productRepository.GetAsQueryable()
            .AsNoTracking()
            .Where(p => p.Id == productId)
            .Select(p => new ProductRentalSettingsDto
            {
                IsRentable = p.IsRentable,
                RentableQuantity = p.RentableQuantity,
                RentPrice = p.RentPrice,
                RentUnit = p.RentUnit,
                MinRentPeriod = p.MinRentPeriod,
                MaxRentPeriod = p.MaxRentPeriod,
                DepositAmount = p.DepositAmount
            })
             .FirstOrDefaultAsync();

            if (settings == null)
                return new("Mahsulot topilmadi", HttpStatusCode.NotFound);

            return new("Success", HttpStatusCode.OK, settings);
        }

        public async Task<ResponseModel<string>> MarkReturnedAsync(int rentalId, ReturnRentalDto dto)
        {
            var rental = await _rentalOrderRepository.GetByIdAsync(rentalId);

            if (rental == null)
                return new("Ijara topilmadi", HttpStatusCode.NotFound);

            // Faqat mijozda turgan (Active) yoki qaytarish so'ralgan ijarani qabul qilish mumkin
            if (rental.Status is not (RentalStatus.Active or RentalStatus.ReturnRequested))
                return new($"{rental.Status} holatidagi ijarani qaytarilgan deb belgilab bo'lmaydi",
                           HttpStatusCode.BadRequest);

            var damageFee = dto?.DamageFee ?? 0;

            if (damageFee < 0)
                return new("Shikast summasi manfiy bo'lmasligi kerak", HttpStatusCode.BadRequest);

            // Shikast haqi garovdan oshib ketmasligi kerak (garovdan ko'p ushlab bo'lmaydi)
            if (damageFee > rental.DepositTotal)
                return new($"Shikast summasi garovdan ({rental.DepositTotal:N0} so'm) oshmasligi kerak",
                           HttpStatusCode.BadRequest);

            rental.Status = RentalStatus.Returned;
            rental.ReturnedAt = DateTime.UtcNow;
            rental.DamageFee = damageFee;
            rental.ReturnCondition = dto?.Condition;
            rental.UpdatedAt = DateTime.UtcNow;

            await _rentalOrderRepository.SaveChangesAsync();

            return new("Success", HttpStatusCode.OK, "Ijara qaytarilgan deb belgilandi");
        }

        public Task<ResponseModel<string>> RejectAsync(int rentalId, string reason)
        {
            throw new NotImplementedException();
        }

        public Task<ResponseModel<string>> SetProductRentalSettingsAsync(int productId, ProductRentalSettingsDto dto)
        {
            throw new NotImplementedException();
        }

        private static readonly Expression<Func<RentalOrder, RentalDto>> ToDto = o => new RentalDto
        {
            Id = o.Id,
            UserId = o.UserId,
            CompanyBranchId = o.CompanyBranchId,
            Status = o.Status,
            StartAt = o.StartAt,
            EndAt = o.EndAt,
            ReturnedAt = o.ReturnedAt,
            IsOverdue = o.Status == RentalStatus.Active && o.EndAt < DateTime.UtcNow,
            RentTotal = o.RentTotal,
            DepositTotal = o.DepositTotal,
            DeliveryFee = o.DeliveryFee,
            DistanceKm = o.DistanceKm,
            DeliveryAddress = o.DeliveryAddress,
            DeliveryLatitude = o.DeliveryLatitude,
            DeliveryLongitude = o.DeliveryLongitude,
            Notes = o.Notes,
            CurierProfileId = o.CurierProfileId,
            CreatedAt = o.CreatedAt,
            Items = o.RentalItems.Select(ri => new RentalItemDto
            {
                ProductId = ri.ProductId,
                ProductName = ri.Product.Name,
                Quantity = ri.Quantity,
                UnitPrice = ri.UnitPrice,
                Unit = ri.Unit,
                Periods = ri.Periods,
                DepositPerUnit = ri.DepositPerUnit,
                Subtotal = ri.Subtotal
            }).ToList()
        };

    }
}
