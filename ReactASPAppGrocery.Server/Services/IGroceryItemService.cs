using ReactASPAppGrocery.Server;

namespace ReactASPAppGrocery.Server.Services
{
    public interface IGroceryItemService
    {
        Task<IEnumerable<GroceryItemModel>> GetAllAsync();
        Task<GroceryItemModel?> GetByIdAsync(int id);
        Task<GroceryItemModel> CreateAsync(GroceryItemModel item);
        Task<bool> UpdateAsync(int id, GroceryItemModel item);
        Task<bool> DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
    }
}