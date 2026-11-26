using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NitroLiquor.API.DTOs.Checkout;
using NitroLiquor.API.Services;
using System.Security.Claims;

namespace NitroLiquor.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize] // Protegido, requiere JWT
    public class CheckoutController : ControllerBase
    {
        private readonly ICheckoutService _checkoutService;

        public CheckoutController(ICheckoutService checkoutService)
        {
            _checkoutService = checkoutService;
        }

        private int GetUserIdFromToken()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier) ?? User.FindFirst("nameid");
            if (userIdClaim == null) throw new UnauthorizedAccessException("Token inválido.");
            return int.Parse(userIdClaim.Value);
        }

        [HttpPost("process")]
        public async Task<IActionResult> ProcessCheckout([FromBody] CheckoutRequestDTO request)
        {
            try
            {
                int userId = GetUserIdFromToken();
                int orderId = await _checkoutService.ProcessCheckoutAsync(userId, request);
                await _checkoutService.ProcessCheckoutAsync(userId, request);

                return Ok(new { Message = "Pedido creado exitosamente.", OrderId = orderId });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
        }
    }
}