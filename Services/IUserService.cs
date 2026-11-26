using NitroLiquor.API.DTOs.Users;

namespace NitroLiquor.API.Services
{
    public interface IUserService
    {
        Task<IEnumerable<UserResponseDTO>> GetAllUsersAsync();
        Task<UserResponseDTO?> GetUserByIdAsync(int id);
        Task<UserResponseDTO> CreateUserAsync(UserCreateDTO dto);
        Task<bool> UpdateUserAsync(int id, UserUpdateDTO dto);
        Task<bool> DeleteUserAsync(int id);
        Task<bool> UpdateMyProfileAsync(int id, UserUpdateDTO dto);
    }
}