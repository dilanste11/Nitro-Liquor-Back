using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NitroLiquor.API.DTOs.Sales;
using NitroLiquor.API.Services;

namespace NitroLiquor.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize] // Protegido con JWT
    public class SalesController : ControllerBase
    {
        private readonly ISaleService _saleService;

        public SalesController(ISaleService saleService)
        {
            _saleService = saleService;
        }

        [HttpPost("pos")]
        public async Task<IActionResult> ProcessPosSale([FromBody] SaleCreateDTO dto)
        {
            try
            {
                if (dto.Details == null || !dto.Details.Any())
                    return BadRequest(new { Message = "La venta debe incluir al menos un producto." });

                var success = await _saleService.ProcessPosSaleAsync(dto);

                if (success)
                    return Ok(new { Message = "Venta procesada y stock actualizado con éxito." });

                return BadRequest(new { Message = "No se pudo procesar la venta." });
            }
            catch (Exception ex)
            {
                // Aquí capturamos los errores de stock insuficiente arrojados por el Rollback
                return BadRequest(new { Message = ex.Message });
            }
        }

        [HttpPost("ecommerce")]
        public async Task<IActionResult> ProcessEcommerceOrder([FromBody] EcommerceOrderCreateDTO dto)
        {
            try
            {
                if (dto.Details == null || !dto.Details.Any())
                    return BadRequest(new { Message = "La orden debe incluir al menos un producto." });

                var success = await _saleService.ProcessEcommerceOrderAsync(dto);

                if (success)
                    return Ok(new { Message = "Orden de eCommerce recibida y stock reservado con éxito." });

                return BadRequest(new { Message = "No se pudo procesar la orden." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
        }
    }
}