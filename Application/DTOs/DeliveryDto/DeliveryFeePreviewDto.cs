using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs.DeliveryDto
{
    public class DeliveryFeePreviewDto
    {
        public bool IsAvailable { get; set; }
        public string? Error { get; set; }
        public decimal ItemsTotal { get; set; }
        public decimal DeliveryFee { get; set; }
        public double DistanceKm { get; set; }
        public decimal GrandTotal { get; set; }
    }
}
