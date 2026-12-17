using Application.DTOs.RentalDTOs;
using Application.Extentions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces.IRentalInterfaces
{
    public interface IRentalAvailabilityService
    {
        Task<ResponseModel<int>> GetFreeQuantityAsync(int productId, DateTime startUtc, DateTime endUtc, int? excludeOrderId = null);
        Task<ResponseModel<List<RentalBusyPeriodDto>>> GetBusyPeriodsAsync(int productId, DateTime fromUtc, DateTime toUtc);
    }
}
