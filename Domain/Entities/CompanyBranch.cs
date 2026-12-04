using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class CompanyBranch
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public string PhoneNumber { get; set; }
        public double? Latitude { get; set; }    // kenglik, Toshkent ~41.30
        public double? Longitude { get; set; }   // uzunlik, Toshkent ~69.30
        public int CompanyId { get; set; }

        public Company Company { get; set; }
        public List<Product> Products { get; set; }
        public List<Order> Orders { get; set; }
    }
}
