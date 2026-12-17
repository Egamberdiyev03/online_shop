using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Application.Services.PaymentService;

namespace Application.DTOs.RentalDTOs
{
    public class RentalRequestDto
    {
        public int CompanyBranchId { get; set; }
        public DateTime StartAt { get; set; }      // UTC
        public DateTime EndAt { get; set; }        // UTC
        public List<RentalItemRequestDto> Items { get; set; } = new();

        public string? DeliveryAddress { get; set; }
        public double? DeliveryLatitude { get; set; }
        public double? DeliveryLongitude { get; set; }
        public string? Notes { get; set; }
        public PaymentMethods? PaymentMethod { get; set; }   // sizdagi mavjud enum nomiga moslang
    }
}
