using Microsoft.AspNetCore.Mvc;
using ReactASPAppGrocery.Server;
using ReactASPAppGrocery.Server.Services;
using Swashbuckle.AspNetCore.Annotations;

namespace ReactASPAppGrocery.Server.Controllers
{
    // DTO used for create/update requests to avoid requiring full GroceryItem payload
    public record SaleItemUpsertDto
    {
        public int GroceryItemId { get; init; }
        public decimal DiscountPercentage { get; init; }
        public DateTime StartDate { get; init; }
        public DateTime EndDate { get; init; }
        public string? SaleDescription { get; init; }
    }

    [ApiController]
    [Route("api/sale/items")]
    public class SaleItemsAPIController : ControllerBase
    {
        private readonly ISaleItemService _service;

        public SaleItemsAPIController(ISaleItemService service)
        {
            _service = service;
        }

        // GET: api/sale/items
        [HttpGet]
        [SwaggerOperation(OperationId = "GetSaleItems")]
        public async Task<ActionResult<IEnumerable<SaleItemModel>>> GetItems()
        {
            var items = await _service.GetAllAsync();
            return Ok(items);
        }

        // GET: api/sale/items/active
        [HttpGet("active")]
        [SwaggerOperation(OperationId = "GetActiveSaleItems")]
        public async Task<ActionResult<IEnumerable<SaleItemModel>>> GetActiveItems()
        {
            var items = await _service.GetActiveSalesAsync();
            return Ok(items);
        }

        // GET: api/sale/items/5
        [HttpGet("{id:int}")]
        [SwaggerOperation(OperationId = "GetSaleItem")]
        public async Task<ActionResult<SaleItemModel>> GetItem(int id)
        {
            var item = await _service.GetByIdAsync(id);
            return item == null ? NotFound() : Ok(item);
        }

        // GET: api/sale/items/grocery/5
        [HttpGet("grocery/{groceryItemId:int}")]
        [SwaggerOperation(OperationId = "GetSaleItemsByGroceryId")]
        public async Task<ActionResult<IEnumerable<SaleItemModel>>> GetItemsByGroceryId(int groceryItemId)
        {
            var items = await _service.GetByGroceryItemIdAsync(groceryItemId);
            return Ok(items);
        }

        // POST: api/sale/items
        [HttpPost]
        [SwaggerOperation(OperationId = "CreateSaleItem")]
        public async Task<ActionResult<SaleItemModel>> CreateItem([FromBody] SaleItemUpsertDto dto)
        {
            var model = new SaleItemModel
            {
                GroceryItemId = dto.GroceryItemId,
                DiscountPercentage = dto.DiscountPercentage,
                StartDate = dto.StartDate,
                EndDate = dto.EndDate,
                SaleDescription = dto.SaleDescription ?? string.Empty,
            };
            var created = await _service.CreateAsync(model);
            return CreatedAtAction(nameof(GetItem), new { id = created.Id }, created);
        }

        // PUT: api/sale/items/5
        [HttpPut("{id:int}")]
        [SwaggerOperation(OperationId = "UpdateSaleItem")]
        public async Task<IActionResult> UpdateItem(int id, [FromBody] SaleItemUpsertDto dto)
        {
            var model = new SaleItemModel
            {
                Id = id,
                GroceryItemId = dto.GroceryItemId,
                DiscountPercentage = dto.DiscountPercentage,
                StartDate = dto.StartDate,
                EndDate = dto.EndDate,
                SaleDescription = dto.SaleDescription ?? string.Empty
            };
            var success = await _service.UpdateAsync(id, model);
            return success ? NoContent() : BadRequest();
        }

        // DELETE: api/sale/items/5
        [HttpDelete("{id:int}")]
        [SwaggerOperation(OperationId = "DeleteSaleItem")]
        public async Task<IActionResult> DeleteItem(int id)
        {
            var success = await _service.DeleteAsync(id);
            return success ? NoContent() : NotFound();
        }
    }
}