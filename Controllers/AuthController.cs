using Microsoft.AspNetCore.Mvc;
using NitroLiquor.API.DTOs.Auth;
using NitroLiquor.API.Models;
using NitroLiquor.API.Services;
using Microsoft.EntityFrameworkCore;

namespace NitroLiquor.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequestDTO dto)
        {
            try
            {
                await _authService.RegisterAsync(dto);
                return Ok(new { Message = "Cuenta creada exitosamente." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequestDTO request)
        {
            var response = await _authService.LoginAsync(request);

            if (!response.Success)
                return Unauthorized(response); // Retorna 401 si falla

            return Ok(response); // Retorna 200 y el Token si pasa
        }

        [HttpPost("seed-admin")]
        public async Task<IActionResult> SeedAdmin([FromServices] BusinessManagementNitroContext context)
        {
            // 1. Verificamos si ya existe el rol, si no, lo creamos
            var rol = await context.Rols.FirstOrDefaultAsync(r => r.Code == "ADMIN");
            if (rol == null)
            {
                rol = new Rol { Code = "ADMIN", Description = "Administrador del Sistema" };
                context.Rols.Add(rol);
                await context.SaveChangesAsync();
            }

            // 2. Evitamos duplicados
            if (await context.Users.AnyAsync(u => u.Username == "admin"))
                return BadRequest("El usuario administrador ya existe.");

            // 3. Creamos tu usuario con la contraseña encriptada por BCrypt
            var user = new User
            {
                Document = "1000000000",
                Name = "Dilan",
                LastName = "Alzate",
                Username = "admin",
                Email = "admin@nitroliquor.com",
                Password = BCrypt.Net.BCrypt.HashPassword("Admin123!"),
                RolId = rol.Id,
                Status = 1
            };

            context.Users.Add(user);
            await context.SaveChangesAsync();

            return Ok(new { Message = "Usuario administrador creado con éxito.", Username = "admin", Password = "Admin123!" });
        }
    }
}