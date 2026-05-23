using SV22T1020334.Models.Common;
using SV22T1020334.Models.Partner;

namespace SV22T1020334.DataLayers.Interfaces
{
    public interface ISupplierRepository
    {
        IList<Supplier> List();
        Supplier? Get(int id);
        int Add(Supplier data);
        bool Update(Supplier data);
        bool Delete(int id);

        Task<PagedResult<Supplier>> ListAsync(PaginationSearchInput input);
        Task<Supplier?> GetAsync(int id);
        Task<int> AddAsync(Supplier data);
        Task<bool> UpdateAsync(Supplier data);
        Task<bool> DeleteAsync(int id);

        Task<bool> IsUsedAsync(int id);
        Task<bool> ValidateEmailAsync(string email, int id = 0);
    }
}