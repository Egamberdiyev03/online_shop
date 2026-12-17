using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.RedisCacheSettings
{
    public class CacheSettings
    {
        public int CompanyBranchMinutes { get; set; } = 60;
        public int CompanyBranchListMinutes { get; set; } = 60;
        public int ProductMinutes { get; set; } = 1;
        public int ProductListMinutes { get; set; } = 1;

        public int CategoryMinutes { get; set; } = 60;
        public int CategoryListMinutes { get; set; } = 60;
    }
}
