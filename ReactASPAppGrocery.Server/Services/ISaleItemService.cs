using ReactASPAppGrocery.Server;
using System.Collections;

namespace ReactASPAppGrocery.Server.Services
{
    public interface ISaleItemService
    {
        Task<IEnumerable<SaleItemModel>> GetAllAsync();
        Task<IEnumerable<SaleItemModel>> GetActiveSalesAsync();
        Task<SaleItemModel?> GetByIdAsync(int id);
        Task<IEnumerable<SaleItemModel>> GetByGroceryItemIdAsync(int groceryItemId);
        Task<SaleItemModel> CreateAsync(SaleItemModel item);
        Task<bool> UpdateAsync(int id, SaleItemModel item);
        Task<bool> DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
        IEnumerable GetGroceryItemsAsync();
    }
}