using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NitroLiquor.API.Services;

namespace NitroLiquor.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "ADMIN")] // Solo el admin debería ver qué comprar
    public class InventoryController : ControllerBase
    {
        private readonly IInventoryService _inventoryService;

        public InventoryController(IInventoryService inventoryService)
        {
            _inventoryService = inventoryService;
        }

        [HttpGet("suggested-order")]
        public async Task<IActionResult> GetSuggestedOrder()
        {
            var suggestedItems = await _inventoryService.GetSuggestedOrderAsync();
            return Ok(suggestedItems);
        }
    }
}