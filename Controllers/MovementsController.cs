using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NitroLiquor.API.DTOs.Movements;
using NitroLiquor.API.Services.Interfaces;
using System.Security.Claims;

namespace NitroLiquor.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MovementsController : ControllerBase
    {
        private readonly IMovementService _movementService;

        public MovementsController(IMovementService movementService)
        {
            _movementService = movementService;
        }

        public class UpdateStatusDTO
        {
            public int Status { get; set; } // Lo recibimos como int desde Angular
        }

        [Authorize(Roles = "ADMIN")]
        [HttpGet("ecommerce-orders")]
        public async Task<IActionResult> GetEcommerceOrders()
        {
            return Ok(await _movementService.GetEcommerceOrdersAsync());
        }

        [HttpPost]
        public async Task<IActionResult> Create(MovementCreateDTO dto)
        {
            try
            {
                var success = await _movementService.CreateMovementAsync(dto);
                if (success) return Ok(new { message = "Movimiento y stock actualizados correctamente." });

                return BadRequest("No se pudo registrar el movimiento.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetAll() => Ok(await _movementService.GetAllAsync());

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            try { return Ok(await _movementService.GetByIdAsync(id)); }
            catch (Exception ex) { return NotFound(new { message = ex.Message }); }
        }

        [Authorize]
        [HttpGet("my-orders")]
        public async Task<IActionResult> GetMyOrders()
        {
            try
            {
                var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

                if (string.IsNullOrEmpty(userIdClaim))
                {
                    return Unauthorized(new { Message = "No autorizado o token inválido." });
                }

                int userId = int.Parse(userIdClaim);

                // 2. Llamar al servicio que acabamos de crear
                var orders = await _movementService.GetMyOrdersAsync(userId);

                return Ok(orders);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = ex.Message });
            }
        }

        [Authorize(Roles = "ADMIN")]
        [HttpPut("{id}/status")]
        public async Task<IActionResult> UpdateOrderStatus(int id, [FromBody] UpdateStatusDTO request)
        {
            try
            {
                var result = await _movementService.UpdateOrderStatusAsync(id, (byte)request.Status);
                if (!result) return NotFound(new { Message = "Pedido no encontrado." });

                return Ok(new { Message = "Estado actualizado correctamente." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = ex.Message });
            }
        }
    }
}