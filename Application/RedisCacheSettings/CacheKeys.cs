using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.RedisCacheSettings
{
    public  class CacheKeys
    {
        public static string Product(int id) => $"product_{id}";
        public const string ProductsAll = "products_all";

        public static string Category(int id) => $"category_{id}";
        public const string CategoriesAll = "categories_all";

        public static string CompanyBranch(int id) => $"company_branch_{id}";
        public const string CompanyBranchesAll = "company_branches_all";
        public static string Company(int id) => $"company_{id}";
        public const string CompaniesAll = "companies_all";
        public static string CompanyBranchesByCompany(int companyId) => $"company_branches_by_company_{companyId}";

    }
}
