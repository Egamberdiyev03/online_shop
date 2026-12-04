using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.PortableExecutable;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class Order
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int CompanyBranchId { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public  int  ProductCount { get; set; }
        public decimal TotalPrice { get; set; }
        public OrderStatus Status { get; set; }

        public string? DeliveryAddress { get; set; }   // Matnli manzil (ko'cha, uy, xonadon)
        public double? DeliveryLatitude { get; set; }  // GPS kenglik
        public double? DeliveryLongitude { get; set; } // GPS uzunlik
        public string? DeliveryNotes { get; set; }     // Mijoz izohi (masalan: 3-podyezd, domofon 45)
        public DateTime? AssignedAt { get; set; }      // Kuryerga biriktirilgan vaqt
        public DateTime? PickedUpAt { get; set; }      // Filialdan olingan vaqt
        public DateTime? DeliveredAt { get; set; }     // Yetkazilgan vaqt
        public decimal DeliveryFee { get; set; }
        public double DistanceKm { get; set; }

        public int? CurierProfileId { get; set; }          
        public CurierProfile? CurierProfile { get; set; }


        public List<OrderItem> OrderItems { get; set; } = new();
        public User User { get; set; }
        public Payment Payment { get; set; }
        public CompanyBranch CompanyBranch { get; set; }
    }
}
