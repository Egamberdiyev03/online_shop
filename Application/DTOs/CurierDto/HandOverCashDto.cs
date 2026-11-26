using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs.CurierDto
{
    public class HandOverCashDto
    {
        [Range(1, int.MaxValue)] public int CurierProfileId { get; set; }
        [Range(1, int.MaxValue)] public int CompanyBranchId { get; set; }
        [Range(0.01, 1_000_000_000)] public decimal Amount { get; set; }
        [StringLength(300)] public string? Note { get; set; }
    }

    public class CurierCashSummaryDto
    {
        public decimal Collected { get; set; }
        public decimal HandedOver { get; set; }
        public decimal Debt => Collected - HandedOver;
    }
}
