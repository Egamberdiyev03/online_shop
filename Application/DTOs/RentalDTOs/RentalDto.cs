using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs.RentalDTOs
{
    public class RentalDto
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int CompanyBranchId { get; set; }
        public RentalStatus Status { get; set; }

        public DateTime StartAt { get; set; }
        public DateTime EndAt { get; set; }
        public DateTime? ReturnedAt { get; set; }
        public bool IsOverdue { get; set; }             // hisoblanadi: Active va EndAt o'tib ketgan

        public decimal RentTotal { get; set; }
        public decimal DepositTotal { get; set; }
        public decimal DeliveryFee { get; set; }
        public double DistanceKm { get; set; }
        public decimal GrandTotal => RentTotal + DepositTotal + DeliveryFee;

        public string? DeliveryAddress { get; set; }
        public double? DeliveryLatitude { get; set; }
        public double? DeliveryLongitude { get; set; }
        public string? Notes { get; set; }

        public int? CurierProfileId { get; set; }
        public DateTime CreatedAt { get; set; }
        public List<RentalItemDto> Items { get; set; } = new();
    }
}
