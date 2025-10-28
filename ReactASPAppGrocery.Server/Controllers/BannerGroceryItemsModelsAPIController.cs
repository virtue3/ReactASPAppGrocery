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
using Swashbuckle.AspNetCore.Annotations;

namespace ReactASPAppGrocery.Server.Controllers
{    
    public record BannerItemUpsertDto
    {
        public required string BannerTitle { get; set; }

        public required  string BannerDescription { get; set; }

        public string? BannerImageUri { get; set; }

        public DateTime BannerStartDate { get; set; }

        public DateTime BannerEndDate { get; set; }
        public int[] GroceryItemIds { get; init; } = [];
    }

    [ApiController]
    [Route("api/banner/items")]
    public class BannerGroceryItemsModelsAPIController : Controller
    {

            // DTO used for create/update requests to avoid requiring full GroceryItem payload

        private readonly IBannerGroceryItemsService _service;

        public BannerGroceryItemsModelsAPIController(IBannerGroceryItemsService service)
        {
            _service = service;
        }

        // GET: BannerGroceryItemsModels
        [HttpGet]
        [SwaggerOperation(OperationId = "GetAllBannerGroceryItems")]
        public async Task<ActionResult<IEnumerable<BannerGroceryItemsModel>>> GetAll()
        {
            var items = await _service.GetAllAsync();
            return Ok(items);
        }

        // GET: BannerGroceryItemsModels/GetItem/5
        [HttpGet("{id:int}")]
        [SwaggerOperation(OperationId = "GetBannerGroceryItemById")]
        public async Task<ActionResult<BannerGroceryItemsModel>> GetItem(int? id)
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

            return Ok(bannerGroceryItemsModel);
        }

        // POST: BannerGroceryItemsModels/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [SwaggerOperation(OperationId = "CreateBannerGroceryItem")]
        public async Task<ActionResult<BannerGroceryItemsModel>> Create([FromBody] BannerItemUpsertDto dto)
        {

            var groceryItems = await _service.GetByGroceryItemIdsAsync(dto.GroceryItemIds);

            if (groceryItems.Count() != dto.GroceryItemIds.Length)
            {
                return BadRequest("One or more grocery items not found");
            }

            var model = new BannerGroceryItemsModel
            {
                BannerTitle = dto.BannerTitle,
                BannerDescription = dto.BannerDescription,
                BannerImageUri = dto.BannerImageUri,
                BannerStartDate = dto.BannerStartDate,
                BannerEndDate = dto.BannerEndDate,
                GroceryItemIds = dto.GroceryItemIds
            };
            var created = await _service.CreateAsync(model);
            return CreatedAtAction(nameof(GetItem), new { id = created.Id }, created);
        }


        // PUT: api/banner/items/{id}
        [HttpPut("{id:int}")]
        [SwaggerOperation(OperationId = "UpdateBannerGroceryItem")]
        public async Task<ActionResult<BannerGroceryItemsModel>> Edit(int id, [FromBody] BannerItemUpsertDto dto)
        {   
            var groceryItems = await _service.GetByGroceryItemIdsAsync(dto.GroceryItemIds);

            if (groceryItems.Count() != dto.GroceryItemIds.Length)
            {
                return BadRequest("One or more grocery items not found");
            }

            var bannerGroceryItemsModel = new BannerGroceryItemsModel
            {
                BannerTitle = dto.BannerTitle,
                BannerDescription = dto.BannerDescription,
                BannerImageUri = dto.BannerImageUri,
                BannerStartDate = dto.BannerStartDate,
                BannerEndDate = dto.BannerEndDate,
                GroceryItemIds = dto.GroceryItemIds
            };
            return Ok(await _service.UpdateAsync(id, bannerGroceryItemsModel));
        }


        // DELETE: api/banner/items/{id}
        [HttpDelete("{id:int}")]
        [SwaggerOperation(OperationId = "DeleteBannerGroceryItem")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var bannerGroceryItemsModel = await _service.GetByIdAsync(id);
            if (bannerGroceryItemsModel != null)
            {
                await _service.DeleteAsync(id);
            }

            return Ok();
        }

        private bool BannerGroceryItemsModelExists(int id)
        {
            return _service.ExistsAsync(id).Result;
        }
    }
}
