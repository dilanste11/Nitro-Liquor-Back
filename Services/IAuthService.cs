using NitroLiquor.API.DTOs.Auth;

namespace NitroLiquor.API.Services
{
    public interface IAuthService
    {
        Task<AuthResponseDTO> LoginAsync(LoginRequestDTO request);
        Task<bool> RegisterAsync(RegisterRequestDTO dto);
    }
}