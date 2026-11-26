using Domain.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs.CurierDto
{
    public class CurierShortDto
    {
        public int Id { get; set; }              // CurierProfile.Id
        public string Name { get; set; } = default!;       // User.Name
        public string PhoneNumber { get; set; } = default!; // User.PhoneNumber
        public TransportType VehicleType { get; set; }
        public string? ProfilePictureUrl { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }

    }
}
