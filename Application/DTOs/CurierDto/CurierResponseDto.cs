using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs.CurierDto
{
    public class CurierResponseDto
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string Name { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string PhoneNumber { get; set; } = default!;
        public TransportType VehicleType { get; set; }
        public string? License { get; set; }
        public string? ProfilePictureUrl { get; set; }
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }
        public bool IsActive { get; set; }
        public bool IsOnline { get; set; }
        public CurierStatus Status { get; set; }
        public int CompanyId { get; set; }
        public int CompanyBranchId { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
