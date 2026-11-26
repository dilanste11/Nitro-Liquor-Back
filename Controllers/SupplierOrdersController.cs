using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NitroLiquor.API.DTOs.SupplierOrders;
using NitroLiquor.API.Services;

namespace NitroLiquor.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "ADMIN")] // Solo administradores/almacenistas pueden ingresar compras
    public class SupplierOrdersController : ControllerBase
    {
        private readonly ISupplierOrderService _supplierOrderService;

        public SupplierOrdersController(ISupplierOrderService supplierOrderService)
        {
            _supplierOrderService = supplierOrderService;
        }

        [HttpPost]
        public async Task<IActionResult> ProcessOrder([FromBody] SupplierOrderCreateDTO dto)
        {
            try
            {
                if (dto.Details == null || !dto.Details.Any())
                    return BadRequest(new { Message = "La orden debe incluir al menos un producto." });

                var success = await _supplierOrderService.ProcessSupplierOrderAsync(dto);

                if (success)
                    return Ok(new { Message = "Orden de compra procesada y stock ingresado con éxito." });

                return BadRequest(new { Message = "No se pudo procesar la orden de compra." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
        }
    }
}