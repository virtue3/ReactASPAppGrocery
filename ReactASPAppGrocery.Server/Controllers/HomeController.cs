using Microsoft.AspNetCore.Mvc;
using ReactASPAppGrocery.Server.Services;
using ReactASPAppGrocery.Server.ViewModels;

namespace ReactASPAppGrocery.Server.Controllers
{
    public class HomeController : Controller
    {
        private readonly IGroceryItemService _groceryItemService;
        private readonly ISaleItemService _saleItemService;
        private readonly IBannerGroceryItemsService _bannerService;

        public HomeController(
            IGroceryItemService groceryItemService,
            ISaleItemService saleItemService,
            IBannerGroceryItemsService bannerService)
        {
            _groceryItemService = groceryItemService;
            _saleItemService = saleItemService;
            _bannerService = bannerService;
        }

        public async Task<IActionResult> Index()
        {
            var groceryItems = await _groceryItemService.GetAllAsync();
            var saleItems = await _saleItemService.GetAllAsync();
            var bannerItems = await _bannerService.GetAllAsync();

            // Create a lookup dictionary for active sales by GroceryItemId (O(m) operation)
            var activeSalesLookup = saleItems
                .Where(s => s.IsActive)
                .ToDictionary(s => s.GroceryItemId);

            // Map grocery items to display view models with their associated sales (O(n) operation)
            var displayItems = groceryItems.Select(item => new GroceryItemDisplayViewModel
            {
                GroceryItem = item,
                ActiveSale = activeSalesLookup.TryGetValue(item.Id, out var sale) ? sale : null
            }).ToList();

            ViewBag.SaleItems = saleItems;
            ViewBag.BannerItems = bannerItems;

            return View(displayItems);
        }
    }
}