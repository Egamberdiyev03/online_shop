using Application.DTOs.RentalDTOs;
using Application.Extentions;
using Application.Interfaces.IRentalInterfaces;
using DataAccess.Repositories;
using Domain.Entities;
using Domain.Enums;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services.RentalServices
{
    public class RentalAvailabilityService : IRentalAvailabilityService
    {
        private readonly IRepository<RentalOrder> _rentalOrderRepository;
        private readonly IRepository<Product> _productRepository;
        public RentalAvailabilityService(IRepository<RentalOrder> rentalOrderRepository, IRepository<Product> productRepository)
        {
            _rentalOrderRepository = rentalOrderRepository;
            _productRepository = productRepository;
        }
        private static readonly RentalStatus[] BlockingStatuses =
        {
         RentalStatus.Pending,
         RentalStatus.Confirmed,
         RentalStatus.OutForDelivery,
         RentalStatus.Active,
         RentalStatus.ReturnRequested
        };
        public async Task<ResponseModel<List<RentalBusyPeriodDto>>> GetBusyPeriodsAsync(int productId, DateTime fromUtc, DateTime toUtc)
        {
            var busyPeriods = await _rentalOrderRepository.GetAsQueryable()
             .AsNoTracking()
             .Where(o => BlockingStatuses.Contains(o.Status)
              && o.StartAt < toUtc
              && o.EndAt > fromUtc)
             .SelectMany(o => o.RentalItems
             .Where(ri => ri.ProductId == productId)
             .Select(ri => new RentalBusyPeriodDto
             {
                 StartAt = o.StartAt,
                 EndAt = o.EndAt,
                 Quantity = ri.Quantity
             })).OrderBy(p => p.StartAt)
                 .ToListAsync();
            return new ("Success",HttpStatusCode.OK,busyPeriods);
        }

        public async Task<ResponseModel<int>> GetFreeQuantityAsync(
     int productId, DateTime startUtc, DateTime endUtc, int? excludeOrderId = null)
        {
            if (endUtc <= startUtc)
                return new("Sana oralig'i noto'g'ri", HttpStatusCode.BadRequest);

            // 1) Ijara uchun jami nechta dona ajratilgan
            var rentable = await _productRepository.GetAsQueryable()
                .AsNoTracking()
                .Where(p => p.Id == productId )
                .Select(p => (int?)p.RentableQuantity)
                .FirstOrDefaultAsync();

            if (rentable == null)
                return new("Mahsulot topilmadi yoki ijaraga berilmaydi", HttpStatusCode.NotFound);

            // 2) Shu davrda nechta dona band
            var busy = await _rentalOrderRepository.GetAsQueryable()
                .AsNoTracking()
                .Where(o => BlockingStatuses.Contains(o.Status)
                         && o.StartAt < endUtc
                         && o.EndAt > startUtc
                         && (!excludeOrderId.HasValue || o.Id != excludeOrderId.Value))
                .SelectMany(o => o.RentalItems)
                .Where(ri => ri.ProductId == productId)
                .SumAsync(ri => (int?)ri.Quantity) ?? 0;

            // 3) Bo'sh = jami - band (manfiy bo'lmasin)
            var free = Math.Max(0, rentable.Value - busy);
            return new("Success", HttpStatusCode.OK, free);
        }
    }
}
