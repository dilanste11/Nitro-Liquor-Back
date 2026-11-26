using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NitroLiquor.API.DTOs.Products;
using NitroLiquor.API.Services;

namespace NitroLiquor.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize] // Exige token, puedes limitarlo con (Roles = "ADMIN") si deseas
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _productService;

        public ProductsController(IProductService productService)
        {
            _productService = productService;
        }

        [HttpGet]
        public async Task<IActionResult> GetProducts()
        {
            return Ok(await _productService.GetAllProductsAsync());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetProduct(int id)
        {
            var product = await _productService.GetProductByIdAsync(id);
            if (product == null) return NotFound(new { Message = "Producto no encontrado" });
            return Ok(product);
        }

        // CAMBIO CLAVE: Usamos [FromForm] en lugar de [FromBody]
        [HttpPost]
        public async Task<IActionResult> CreateProduct([FromForm] ProductCreateDTO dto)
        {
            var created = await _productService.CreateProductAsync(dto);
            return CreatedAtAction(nameof(GetProduct), new { id = created.Id }, created);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateProduct(int id, [FromForm] ProductUpdateDTO dto)
        {
            if (id != dto.Id) return BadRequest(new { Message = "IDs no coinciden" });
            if (!await _productService.UpdateProductAsync(id, dto)) return NotFound();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            if (!await _productService.DeleteProductAsync(id)) return NotFound();
            return NoContent();
        }

        [HttpGet("paged")]
        [AllowAnonymous] // Si es para el eCommerce público, quitamos el requisito del Token
        public async Task<IActionResult> GetProductsPaged([FromQuery] ProductFilterDTO filter)
        {
            var result = await _productService.GetProductsPagedAsync(filter);
            return Ok(result);
        }
    }
}