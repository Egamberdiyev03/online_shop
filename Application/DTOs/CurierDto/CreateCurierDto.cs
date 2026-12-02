using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs.CurierDto
{
    public class CreateCurierDto
    {
        public TransportType VehicleType { get; set; } // Kuryer transport turi (masalan: Avtomobil, Mototsikl, Velosiped)
        public string? License { get; set; } // Kuryer haydovchilik guvohnomasi raqami
        public string ProfilePictureUrl { get; set; } // Kuryer profil rasmi URL manzili
        public int CompanyId { get; set; } // Kuryer kompaniya identifikatori
        public int CompanyBranchId { get; set; } // Kuryer kompaniya filial identifikatori
    }
}
