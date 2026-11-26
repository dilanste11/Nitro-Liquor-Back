using NitroLiquor.API.DTOs.Roles;

namespace NitroLiquor.API.Services.Interfaces
{
    public interface IRoleService
    {
        Task<IEnumerable<RoleResponseDTO>> GetAllRolesAsync();
        Task<RoleResponseDTO> GetRoleByIdAsync(int id);
        Task<RoleResponseDTO> CreateRoleAsync(RoleCreateDTO dto);
        Task<bool> UpdateRoleAsync(int id, RoleCreateDTO dto);
        Task<bool> DeleteRoleAsync(int id);
    }
}