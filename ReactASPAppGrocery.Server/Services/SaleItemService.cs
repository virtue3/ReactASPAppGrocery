using Microsoft.EntityFrameworkCore;
using ReactASPAppGrocery.Server;
using ReactASPAppGrocery.Server.Data;
using System.Collections;

namespace ReactASPAppGrocery.Server.Services
{
    public class SaleItemService : ISaleItemService
    {
        private readonly ReactASPAppGroceryServerContext _context;

        public SaleItemService(ReactASPAppGroceryServerContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<SaleItemModel>> GetAllAsync()
        {
            return await _context.SaleItemModel
                .Include(s => s.GroceryItem)
                .ToListAsync();
        }

        public async Task<IEnumerable<SaleItemModel>> GetActiveSalesAsync()
        {
            var now = DateTime.Now;
            return await _context.SaleItemModel
                .Include(s => s.GroceryItem)
                .Where(s => s.StartDate <= now && s.EndDate >= now)
                .ToListAsync();
        }

        public async Task<SaleItemModel?> GetByIdAsync(int id)
        {
            return await _context.SaleItemModel
                .Include(s => s.GroceryItem)
                .FirstOrDefaultAsync(s => s.Id == id);
        }

        public async Task<IEnumerable<SaleItemModel>> GetByGroceryItemIdAsync(int groceryItemId)
        {
            return await _context.SaleItemModel
                .Include(s => s.GroceryItem)
                .Where(s => s.GroceryItemId == groceryItemId)
                .ToListAsync();
        }

        public async Task<SaleItemModel> CreateAsync(SaleItemModel item)
        {
            _context.SaleItemModel.Add(item);
            await _context.SaveChangesAsync();
            return item;
        }

        public async Task<bool> UpdateAsync(int id, SaleItemModel item)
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
            var item = await _context.SaleItemModel.FindAsync(id);
            if (item == null) return false;
            
            _context.SaleItemModel.Remove(item);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.SaleItemModel.AnyAsync(e => e.Id == id);
        }

        public IEnumerable GetGroceryItemsAsync()
        {
            return _context.GroceryItemModel.ToList();
        }
    }
}