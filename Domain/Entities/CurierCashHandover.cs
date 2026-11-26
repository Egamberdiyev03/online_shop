using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class CurierCashHandover
    {
        public int Id { get; set; }
        public int CurierProfileId { get; set; }
        public int CompanyBranchId { get; set; }
        public decimal Amount { get; set; }
        public DateTime HandedOverAt { get; set; }
        public int? ReceivedByUserId { get; set; }   // qabul qilgan admin/kassir
        public string? Note { get; set; }

        public CurierProfile CurierProfile { get; set; } = default!;
    }
}
