using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public  class RentalOrder
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int CompanyBranchId { get; set; }

        public DateTime StartAt { get; set; }   // ijara boshlanishi (UTC)
        public DateTime EndAt { get; set; }     // ijara tugashi (UTC)
        public DateTime? ReturnedAt { get; set; }

        public RentalStatus Status { get; set; } = RentalStatus.Pending;

        public decimal RentTotal { get; set; }      // ijara summasi
        public decimal DepositTotal { get; set; }   // garov summasi
        public decimal DeliveryFee { get; set; }    // yetkazish haqi
        public double DistanceKm { get; set; }
        public decimal DamageFee { get; set; }       // shikast uchun garovdan ushlab qolingan summa
        public string? ReturnCondition { get; set; } // qaytgandagi holat izohi
        // Mijoz to'laydigan umumiy summa = RentTotal + DepositTotal + DeliveryFee
        // Garov alohida ko'rsatiladi, chunki qaytariladi.

        public string? DeliveryAddress { get; set; }
        public double? DeliveryLatitude { get; set; }
        public double? DeliveryLongitude { get; set; }
        public string? Notes { get; set; }

        public int? CurierProfileId { get; set; }
        public CurierProfile? CurierProfile { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        public User User { get; set; }
        public CompanyBranch CompanyBranch { get; set; }
        public List<RentalItem> RentalItems { get; set; } = new();
    }
}
