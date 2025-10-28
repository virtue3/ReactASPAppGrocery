
using ReactASPAppGrocery.Server;

namespace ReactASPAppGrocery.Server.Services
{
    public interface IBannerGroceryItemsService
    {
        Task<IEnumerable<BannerGroceryItemsModel>> GetAllAsync();
        Task<BannerGroceryItemsModel?> GetByIdAsync(int id);
        Task<IEnumerable<GroceryItemModel>> GetByGroceryItemIdsAsync(int[] groceryItemIds);
        Task<BannerGroceryItemsModel> CreateAsync(BannerGroceryItemsModel item);
        Task<bool> UpdateAsync(int id, BannerGroceryItemsModel item);
        Task<bool> DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
    }
}