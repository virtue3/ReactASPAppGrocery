using Microsoft.AspNetCore.Mvc;
using ReactASPAppGrocery.Server.Services;
using Swashbuckle.AspNetCore.Annotations;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace ReactASPAppGrocery.Server.Controllers
{

        public class GroceryItemCreateDto
    {
        // Name - Apple, Banana, ProteinBar, etc.
        public required string Name { get; set; }

        public required string Brand { get; set; }

        public int UPC { get; set; }

        // Quantity - 1, 2, 3, etc.
        public int Quantity { get; set; }

        // unit - kg, g, lb, oz, etc.
        public required string Unit { get; set; }

        // Category - Vegetable, Fruit, Meat, Dairy, etc.
        public required string Category { get; set; }

        // uri for image
        public string? ImageUri { get; set; }

        // price
        public decimal Price { get; set; }
    }

    [ApiController]
    [Route("api/grocery/items")]
    public class GroceryItemModelsAPIController : ControllerBase
    {
        private readonly IGroceryItemService _service;

        public GroceryItemModelsAPIController(IGroceryItemService service)
        {
            _service = service;
        }

        [HttpGet]
        [SwaggerOperation(OperationId = "GetGroceryItems")]
        public async Task<ActionResult<IEnumerable<GroceryItemModel>>> GetItems()
        {
            var items = await _service.GetAllAsync();
            return Ok(items);
        }

        [HttpGet("{id:int}")]
        [SwaggerOperation(OperationId = "GetGroceryItem")]
        public async Task<ActionResult<GroceryItemModel>> GetItem(int id)
        {
            var item = await _service.GetByIdAsync(id);
            return item == null ? NotFound() : Ok(item);
        }

        [HttpPost]
        [SwaggerOperation(OperationId = "CreateGroceryItem")]
        public async Task<ActionResult<GroceryItemModel>> CreateItem(GroceryItemCreateDto createDto)
        {
            // Map DTO to model
            var item = new GroceryItemModel
            {
                Name = createDto.Name,
                Brand = createDto.Brand,
                UPC = createDto.UPC,
                Quantity = createDto.Quantity,
                Unit = createDto.Unit,
                Category = createDto.Category,
                ImageUri = createDto.ImageUri,
                Price = createDto.Price
            };

            var createdItem = await _service.CreateAsync(item);
            return CreatedAtAction(nameof(GetItem), new { id = createdItem.Id }, createdItem);
        }

        [HttpPut("{id:int}")]
        [SwaggerOperation(OperationId = "UpdateGroceryItem")]
        public async Task<ActionResult> UpdateItem(int id, GroceryItemModel item)
        {
            if (id != item.Id)
            {
                return BadRequest();
            }
            await _service.UpdateAsync(id, item);
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        [SwaggerOperation(OperationId = "DeleteGroceryItem")]
        public async Task<ActionResult> DeleteItem(int id)
        {
            await _service.DeleteAsync(id);
            return NoContent();
        }
    }
}
