using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class CurierProfile
    {
        public int Id { get; set; }
        public int UserId { get; set; } 
        public TransportType VehicleType { get; set; } // Kuryer transport turi (masalan: Avtomobil, Mototsikl, Velosiped)
        public string? License { get; set; } // Kuryer haydovchilik guvohnomasi raqami
        public string? ProfilePictureUrl { get; set; } // Kuryer profil rasmi URL manzili
        public double? Latitude { get; set; }        // "Location" stringi o'rniga
        public double? Longitude { get; set; }
        public bool IsActive { get; set; } // Kuryer faol yoki faol emasligini belgilovchi maydon
        public bool IsOnline { get; set; }
        public CurierStatus Status { get; set; } = CurierStatus.Pending;
        public DateTime CreatedAt { get; set; } // Kuryer profilining yaratilgan vaqti
        public  int   CompanyId { get; set; }
        public int CompanyBranchId { get; set; }
        public User User { get; set; } // Kuryer foydalanuvchi ma'lumotlari
        public List<Order> Orders { get; set; } = new(); // Kuryerga biriktirilgan buyurtmalar ro'yxati
        public List<Payment> Payments { get; set; } = new(); // Kuryer to'lovlar ro'yxati
        public List<CurierCashHandover> CashHandovers { get; set; } = new();
        // public List<CurierRating> Ratings { get; set; } = new(); // Kuryer reytinglar ro'yxati

    }
}
