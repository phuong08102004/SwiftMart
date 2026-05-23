using SV22T1020334.Models.Catalog;
using SV22T1020334.Models.Partner;
using SV22T1020334.Models.Common;

namespace SV22T1020334.BusinessLayers
{
    public static class CommonDataService
    {
        public static List<Category> ListOfCategories(string searchValue = "")
        {
            return CatalogDataService.ListCategoriesAsync(new PaginationSearchInput 
            { 
                Page = 1, 
                PageSize = 0, 
                SearchValue = searchValue 
            }).Result.DataItems;
        }

        public static List<Supplier> ListOfSuppliers(string searchValue = "")
        {
            return PartnerDataService.ListSuppliersAsync(new PaginationSearchInput 
            { 
                Page = 1, 
                PageSize = 100, 
                SearchValue = searchValue 
            }).Result.DataItems;
        }
    }
}