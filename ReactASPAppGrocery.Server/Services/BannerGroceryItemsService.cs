using Microsoft.EntityFrameworkCore;
using ReactASPAppGrocery.Server;
using ReactASPAppGrocery.Server.Data;

namespace ReactASPAppGrocery.Server.Services
{
    public class BannerGroceryItemsService : IBannerGroceryItemsService
    {
        private readonly ReactASPAppGroceryServerContext _context;

        public BannerGroceryItemsService(ReactASPAppGroceryServerContext context)
        {
            _context = context;
        }

        public async Task<BannerGroceryItemsModel> CreateAsync(BannerGroceryItemsModel item)
        {
            _context.BannerGroceryItemsModel.Add(item);
            await _context.SaveChangesAsync();
            return item;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var item = await _context.BannerGroceryItemsModel.FindAsync(id);
            if (item == null) return false;
            
            _context.BannerGroceryItemsModel.Remove(item);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.BannerGroceryItemsModel.AnyAsync(e => e.Id == id);
        }

        public async Task<IEnumerable<BannerGroceryItemsModel>> GetAllAsync()
        {
            return await _context.BannerGroceryItemsModel.ToListAsync();
        }

        public async Task<BannerGroceryItemsModel?> GetByIdAsync(int id)
        {
            return await _context.BannerGroceryItemsModel.FindAsync(id);
        }

        public async Task<IEnumerable<GroceryItemModel>> GetByGroceryItemIdsAsync(int[] groceryItemIds)
        {
            return await _context.GroceryItemModel.Where(b => groceryItemIds.Contains(b.Id)).ToListAsync();
        }

        public async Task<bool> UpdateAsync(int id, BannerGroceryItemsModel item)
        {
            if (id != item.Id) return false;
            
            _context.Entry(item).State = EntityState.Modified;
            
            try
            {
                await _context.SaveChangesAsync();
                return true;
            }
            catch (DbUpdateConcurrencyException)
            {
                return await ExistsAsync(id);
            }
        }
    }
}