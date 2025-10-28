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
    public class BannerGroceryItemsModelsController : Controller
    {
        private readonly IBannerGroceryItemsService _service;

        public BannerGroceryItemsModelsController(IBannerGroceryItemsService service)
        {
            _service = service;
        }

        // GET: BannerGroceryItemsModels
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            return View(await _service.GetAllAsync());
        }

        // GET: BannerGroceryItemsModels/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var bannerGroceryItemsModel = await _service.GetByIdAsync(id.GetValueOrDefault());
            if (bannerGroceryItemsModel == null)
            {
                return NotFound();
            }

            return View(bannerGroceryItemsModel);
        }

        // GET: BannerGroceryItemsModels/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: BannerGroceryItemsModels/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,BannerTitle,BannerDescription,BannerImageUri,BannerStartDate,BannerEndDate")] BannerGroceryItemsModel bannerGroceryItemsModel)
        {
            if (ModelState.IsValid)
            {
                await _service.CreateAsync(bannerGroceryItemsModel);
                return RedirectToAction(nameof(Index));
            }
            return View(bannerGroceryItemsModel);
        }

        // GET: BannerGroceryItemsModels/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var bannerGroceryItemsModel = await _service.GetByIdAsync(id.GetValueOrDefault());
            if (bannerGroceryItemsModel == null)
            {
                return NotFound();
            }
            return View(bannerGroceryItemsModel);
        }

        // POST: BannerGroceryItemsModels/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,BannerTitle,BannerDescription,BannerImageUri,BannerStartDate,BannerEndDate")] BannerGroceryItemsModel bannerGroceryItemsModel)
        {
            if (id != bannerGroceryItemsModel.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    await _service.UpdateAsync(id, bannerGroceryItemsModel);
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!await BannerGroceryItemsModelExists(bannerGroceryItemsModel.Id))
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
            return View(bannerGroceryItemsModel);
        }

        // GET: BannerGroceryItemsModels/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var bannerGroceryItemsModel = await _service.GetByIdAsync(id.GetValueOrDefault());
            if (bannerGroceryItemsModel == null)
            {
                return NotFound();
            }

            return View(bannerGroceryItemsModel);
        }

        // POST: BannerGroceryItemsModels/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var bannerGroceryItemsModel = await _service.GetByIdAsync(id);
            if (bannerGroceryItemsModel != null)
            {
                await _service.DeleteAsync(id);
            }

            return RedirectToAction(nameof(Index));
        }

        private async Task<bool> BannerGroceryItemsModelExists(int id)
        {
            return await _service.ExistsAsync(id);
        }
    }
}
