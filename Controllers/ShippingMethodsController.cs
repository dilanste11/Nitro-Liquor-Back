using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NitroLiquor.API.DTOs.ShippingMethods;
using NitroLiquor.API.Services;

namespace NitroLiquor.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize] // En tu app, el checkout exige login, así que todo puede estar protegido
    public class ShippingMethodsController : ControllerBase
    {
        private readonly IShippingMethodService _shippingMethodService;

        public ShippingMethodsController(IShippingMethodService shippingMethodService)
        {
            _shippingMethodService = shippingMethodService;
        }

        // Endpoint para el Admin (ve todos, activos e inactivos)
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                return Ok(await _shippingMethodService.GetAllAsync());
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = ex.Message });
            }
        }

        // Endpoint para el Carrito (ve SOLO activos)
        [HttpGet("active")]
        public async Task<IActionResult> GetActive()
        {
            try
            {
                return Ok(await _shippingMethodService.GetActiveAsync());
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = ex.Message });
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _shippingMethodService.GetByIdAsync(id);
            if (result == null) return NotFound(new { Message = "Método de envío no encontrado." });
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] ShippingMethodCreateDTO dto)
        {
            try
            {
                var result = await _shippingMethodService.CreateAsync(dto);
                return Ok(new { Message = "Método de envío creado correctamente.", Data = result });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = ex.Message });
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] ShippingMethodUpdateDTO dto)
        {
            try
            {
                var success = await _shippingMethodService.UpdateAsync(id, dto);
                if (!success) return NotFound(new { Message = "Método de envío no encontrado." });

                return Ok(new { Message = "Método de envío actualizado." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var success = await _shippingMethodService.DeleteAsync(id);
                if (!success) return NotFound(new { Message = "Método de envío no encontrado." });

                return Ok(new { Message = "Método de envío eliminado." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = ex.Message });
            }
        }
    }
}