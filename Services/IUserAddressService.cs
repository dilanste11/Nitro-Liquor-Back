using NitroLiquor.API.DTOs.UserAddresses;

namespace NitroLiquor.API.Services
{
    public interface IUserAddressService
    {
        Task<IEnumerable<UserAddressResponseDTO>> GetAddressesByUserIdAsync(int userId);
        Task<UserAddressResponseDTO?> GetAddressByIdAsync(int id);
        Task<UserAddressResponseDTO> CreateAddressAsync(UserAddressCreateDTO dto);
        Task<bool> UpdateAddressAsync(int id, UserAddressUpdateDTO dto);
        Task<bool> DeleteAddressAsync(int id);
    }
}