using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NitroLiquor.API.DTOs.ProductTaxes;
using NitroLiquor.API.Services;

namespace NitroLiquor.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "ADMIN")]
    public class ProductTaxesController : ControllerBase
    {
        private readonly IProductTaxService _productTaxService;

        public ProductTaxesController(IProductTaxService productTaxService)
        {
            _productTaxService = productTaxService;
        }

        [HttpGet]
        public async Task<IActionResult> GetProductTaxes()
        {
            return Ok(await _productTaxService.GetAllProductTaxesAsync());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetProductTax(int id)
        {
            var tax = await _productTaxService.GetProductTaxByIdAsync(id);
            if (tax == null) return NotFound(new { Message = "Impuesto no encontrado" });
            return Ok(tax);
        }

        [HttpPost]
        public async Task<IActionResult> CreateProductTax([FromBody] ProductTaxCreateDTO dto)
        {
            var created = await _productTaxService.CreateProductTaxAsync(dto);
            return CreatedAtAction(nameof(GetProductTax), new { id = created.Id }, created);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateProductTax(int id, [FromBody] ProductTaxUpdateDTO dto)
        {
            if (id != dto.Id) return BadRequest(new { Message = "Los IDs no coinciden" });
            if (!await _productTaxService.UpdateProductTaxAsync(id, dto)) return NotFound();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProductTax(int id)
        {
            if (!await _productTaxService.DeleteProductTaxAsync(id)) return NotFound();
            return NoContent();
        }
    }
}