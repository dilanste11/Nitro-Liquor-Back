using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using NitroLiquor.API.DTOs.Auth;
using NitroLiquor.API.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace NitroLiquor.API.Services
{
    public class AuthService : IAuthService
    {
        private readonly BusinessManagementNitroContext _context;
        private readonly IConfiguration _configuration;

        public AuthService(BusinessManagementNitroContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        public async Task<bool> RegisterAsync(RegisterRequestDTO dto)
        {
            // Validar si el correo o documento ya existen
            var existingUser = await _context.Users.FirstOrDefaultAsync(u => u.Email == dto.Email || u.Document == dto.Document);
            if (existingUser != null)
                throw new Exception("El correo o documento ya se encuentran registrados.");

            var newUser = new User
            {
                Document = dto.Document,
                Name = dto.Name,
                LastName = dto.LastName,
                Username = dto.Username,
                Email = dto.Email,
                Password = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                PhoneNumber = dto.PhoneNumber,
                RolId = 3, // <-- El ID de tu rol de cliente
                Status = 1
            };

            _context.Users.Add(newUser);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<AuthResponseDTO> LoginAsync(LoginRequestDTO request)
        {
            // 1. Buscar el usuario en la base de datos (incluyendo su Rol para los permisos)
            var user = await _context.Users
                .Include(u => u.Rol)
                .FirstOrDefaultAsync(u => u.Email == request.Email);

            // 2. Validaciones de existencia y estado
            if (user == null)
                return new AuthResponseDTO { Success = false, Message = "Usuario no encontrado." };

            if (user.Status != 1) // Asumiendo que 1 es Activo
                return new AuthResponseDTO { Success = false, Message = "Usuario inactivo o bloqueado." };

            // 3. Verificar contraseña con BCrypt
            bool isPasswordValid = BCrypt.Net.BCrypt.Verify(request.Password, user.Password);
            if (!isPasswordValid)
                return new AuthResponseDTO { Success = false, Message = "Credenciales incorrectas." };

            // 4. Si todo es correcto, generamos el JWT
            var token = GenerateJwtToken(user);

            return new AuthResponseDTO
            {
                Success = true,
                Message = "Login exitoso",
                Token = token
            };
        }

        private string GenerateJwtToken(User user)
        {
            var jwtSettings = _configuration.GetSection("Jwt");
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings["Key"]!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            // Los "Claims" son los datos que viajan dentro del token (cifrados)
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Rol.Code) // Vital para proteger rutas más adelante
            };

            var token = new JwtSecurityToken(
                issuer: jwtSettings["Issuer"],
                audience: jwtSettings["Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddHours(8), // El token dura 8 horas
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}