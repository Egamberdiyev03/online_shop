using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs.CompanyBranch
{
    public class CreateCompanyBranchDto   
    {
        public string Name { get; set; }
        public string? PhoneNumber { get; set; }
        public string Address { get; set; }
        public int CompanyId { get; set; }
        public double? Latitude { get; set; }    // kenglik, Toshkent ~41.30
        public double? Longitude { get; set; }   // uzunlik, Toshkent ~69.30
    }
}
