using Microsoft.AspNetCore.Mvc;
using ReactASPAppGrocery.Server.Services;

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

            ViewBag.SaleItems = saleItems;
            ViewBag.BannerItems = bannerItems;

            return View(groceryItems);
        }
    }
}