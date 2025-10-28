using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ReactASPAppGrocery.Server;
using ReactASPAppGrocery.Server.Data;
using ReactASPAppGrocery.Server.Services;

namespace ReactASPAppGrocery.Server.Controllers
{
    public class SaleItemModelsController : Controller
    {
        private readonly ISaleItemService _service;

        public SaleItemModelsController(ISaleItemService service)
        {
            _service = service;
        }

        // GET: SaleItemModels
        public async Task<IActionResult> Index()
        {
            var saleListItems = await _service.GetAllAsync();
            return View(saleListItems);
        }

        // GET: SaleItemModels/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var saleItemModel = await _service.GetByIdAsync((id.GetValueOrDefault()));
            if (saleItemModel == null)
            {
                return NotFound();
            }

            return View(saleItemModel);
        }

        // GET: SaleItemModels/Create
        public IActionResult Create()
        {
            // ViewData["GroceryItemId"] = new SelectList(_service.GetAllAsync(), "Id", "Id");
            return View();
        }

        // POST: SaleItemModels/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,GroceryItemId,OriginalPrice,SalePrice,DiscountPercentage,StartDate,EndDate,SaleDescription,Store")] SaleItemModel saleItemModel)
        {
            if (ModelState.IsValid)
            {
                await _service.CreateAsync(saleItemModel);
                return RedirectToAction(nameof(Index));
            }
            ViewData["GroceryItemId"] = new SelectList(_service.GetGroceryItemsAsync(), "Id", "Id", saleItemModel.GroceryItem!.Id);
            return View(saleItemModel);
        }

        // GET: SaleItemModels/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var saleItemModel = await _service.GetByIdAsync((id.GetValueOrDefault()));
            if (saleItemModel == null)
            {
                return NotFound();
            }
            ViewData["GroceryItemId"] = new SelectList(_service.GetGroceryItemsAsync(), "Id", "Id", saleItemModel.GroceryItem!.Id);
            return View(saleItemModel);
        }

        // POST: SaleItemModels/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,GroceryItemId,OriginalPrice,SalePrice,DiscountPercentage,StartDate,EndDate,SaleDescription,Store")] SaleItemModel saleItemModel)
        {
            if (id != saleItemModel.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    await _service.UpdateAsync(id, saleItemModel);
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!await SaleItemModelExists(saleItemModel.Id))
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
            ViewData["GroceryItemId"] = new SelectList(_service.GetGroceryItemsAsync(), "Id", "Id", saleItemModel.GroceryItem!.Id);
            return View(saleItemModel);
        }

        // GET: SaleItemModels/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var saleItemModel = await _service.GetByIdAsync((id.GetValueOrDefault()));
            if (saleItemModel == null)
            {
                return NotFound();
            }

            return View(saleItemModel);
        }

        // POST: SaleItemModels/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var saleItemModel = await _service.GetByIdAsync(id);
            if (saleItemModel != null)
            {
                await _service.DeleteAsync(id);
            }

            return RedirectToAction(nameof(Index));
        }

        private Task<bool> SaleItemModelExists(int id)
        {
            return _service.ExistsAsync(id);
        }
    }
}
