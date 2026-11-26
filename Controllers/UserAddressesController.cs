using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NitroLiquor.API.DTOs.UserAddresses;
using NitroLiquor.API.Services;

namespace NitroLiquor.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize] // Protegido, requiere token
    public class UserAddressesController : ControllerBase
    {
        private readonly IUserAddressService _addressService;

        public UserAddressesController(IUserAddressService addressService)
        {
            _addressService = addressService;
        }

        // Obtener la libreta de direcciones de un usuario específico
        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetUserAddresses(int userId)
        {
            return Ok(await _addressService.GetAddressesByUserIdAsync(userId));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetAddress(int id)
        {
            var address = await _addressService.GetAddressByIdAsync(id);
            if (address == null) return NotFound(new { Message = "Dirección no encontrada" });
            return Ok(address);
        }

        [HttpPost]
        public async Task<IActionResult> CreateAddress([FromBody] UserAddressCreateDTO dto)
        {
            var created = await _addressService.CreateAddressAsync(dto);
            return CreatedAtAction(nameof(GetAddress), new { id = created.Id }, created);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateAddress(int id, [FromBody] UserAddressUpdateDTO dto)
        {
            if (id != dto.Id) return BadRequest(new { Message = "Los IDs no coinciden" });
            if (!await _addressService.UpdateAddressAsync(id, dto)) return NotFound();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAddress(int id)
        {
            if (!await _addressService.DeleteAddressAsync(id)) return NotFound();
            return NoContent();
        }
    }
}