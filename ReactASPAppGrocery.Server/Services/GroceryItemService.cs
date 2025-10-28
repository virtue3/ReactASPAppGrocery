using Microsoft.EntityFrameworkCore;
using ReactASPAppGrocery.Server;
using ReactASPAppGrocery.Server.Data;

namespace ReactASPAppGrocery.Server.Services
{
    public class GroceryItemService : IGroceryItemService
    {
        private readonly ReactASPAppGroceryServerContext _context;

        public GroceryItemService(ReactASPAppGroceryServerContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<GroceryItemModel>> GetAllAsync()
        {
            return await _context.GroceryItemModel.ToListAsync();
        }

        public async Task<GroceryItemModel?> GetByIdAsync(int id)
        {
            return await _context.GroceryItemModel.FindAsync(id);
        }

        public async Task<GroceryItemModel> CreateAsync(GroceryItemModel item)
        {
            _context.GroceryItemModel.Add(item);
            await _context.SaveChangesAsync();
            return item;
        }

        public async Task<bool> UpdateAsync(int id, GroceryItemModel item)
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

        public async Task<bool> DeleteAsync(int id)
        {
            var item = await _context.GroceryItemModel.FindAsync(id);
            if (item == null) return false;
            
            _context.GroceryItemModel.Remove(item);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.GroceryItemModel.AnyAsync(e => e.Id == id);
        }
    }
}