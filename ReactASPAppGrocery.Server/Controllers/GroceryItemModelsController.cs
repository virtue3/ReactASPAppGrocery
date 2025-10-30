using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ReactASPAppGrocery.Server.Services;

namespace ReactASPAppGrocery.Server.Controllers
{
    public class GroceryItemModelsController : Controller
    {
        private readonly IGroceryItemService _service;

        public GroceryItemModelsController(IGroceryItemService service)
        {
            _service = service;
        }

        // GET: GroceryItemModels
        public async Task<IActionResult> Index()
        {
            return View(await _service.GetAllAsync());
        }

        // GET: GroceryItemModels/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var groceryItemModel = await _service.GetByIdAsync((id.GetValueOrDefault()));
            if (groceryItemModel == null)
            {
                return NotFound();
            }

            return View(groceryItemModel);
        }

        // GET: GroceryItemModels/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: GroceryItemModels/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Name,Brand,UPC,Quantity,Unit,Category")] GroceryItemModel groceryItemModel)
        {
            if (ModelState.IsValid)
            {
                await _service.CreateAsync(groceryItemModel);
                return RedirectToAction(nameof(Index));
            }
            return View(groceryItemModel);
        }

        // GET: GroceryItemModels/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var groceryItemModel = await _service.GetByIdAsync((id.GetValueOrDefault()));
            if (groceryItemModel == null)
            {
                return NotFound();
            }
            return View(groceryItemModel);
        }

        // POST: GroceryItemModels/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Brand,UPC,Quantity,Unit,Category")] GroceryItemModel groceryItemModel)
        {
            if (id != groceryItemModel.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    await _service.UpdateAsync(id, groceryItemModel);
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!await GroceryItemModelExists(groceryItemModel.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(groceryItemModel);
        }

        // GET: GroceryItemModels/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var groceryItemModel = await _service.GetByIdAsync((id.GetValueOrDefault()));
            if (groceryItemModel == null)
            {
                return NotFound();
            }

            return View(groceryItemModel);
        }

        // POST: GroceryItemModels/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var groceryItemModel = await _service.GetByIdAsync(id);
            if (groceryItemModel != null)
            {
                await _service.DeleteAsync(id);
            }

            return RedirectToAction(nameof(Index));
        }

        private Task<bool> GroceryItemModelExists(int id)
        {
            return _service.ExistsAsync(id);
        }
    }
}
