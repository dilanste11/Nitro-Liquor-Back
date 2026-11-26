using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NitroLiquor.API.DTOs.Providers;
using NitroLiquor.API.Services;

namespace NitroLiquor.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "ADMIN")]
    public class ProvidersController : ControllerBase
    {
        private readonly IProviderService _providerService;

        public ProvidersController(IProviderService providerService)
        {
            _providerService = providerService;
        }

        [HttpGet]
        public async Task<IActionResult> GetProviders()
        {
            return Ok(await _providerService.GetAllProvidersAsync());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetProvider(int id)
        {
            var provider = await _providerService.GetProviderByIdAsync(id);
            if (provider == null) return NotFound(new { Message = "Proveedor no encontrado" });
            return Ok(provider);
        }

        [HttpPost]
        public async Task<IActionResult> CreateProvider([FromBody] ProviderCreateDTO dto)
        {
            var created = await _providerService.CreateProviderAsync(dto);
            return CreatedAtAction(nameof(GetProvider), new { id = created.Id }, created);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateProvider(int id, [FromBody] ProviderUpdateDTO dto)
        {
            if (id != dto.Id) return BadRequest(new { Message = "IDs no coinciden" });
            if (!await _providerService.UpdateProviderAsync(id, dto)) return NotFound();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProvider(int id)
        {
            if (!await _providerService.DeleteProviderAsync(id)) return NotFound();
            return NoContent();
        }
    }
}