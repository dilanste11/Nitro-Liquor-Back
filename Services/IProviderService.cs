using NitroLiquor.API.DTOs.Providers;

namespace NitroLiquor.API.Services
{
    public interface IProviderService
    {
        Task<IEnumerable<ProviderResponseDTO>> GetAllProvidersAsync();
        Task<ProviderResponseDTO?> GetProviderByIdAsync(int id);
        Task<ProviderResponseDTO> CreateProviderAsync(ProviderCreateDTO dto);
        Task<bool> UpdateProviderAsync(int id, ProviderUpdateDTO dto);
        Task<bool> DeleteProviderAsync(int id);
    }
}