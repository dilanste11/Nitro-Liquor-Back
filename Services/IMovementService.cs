using NitroLiquor.API.DTOs.Movements;

namespace NitroLiquor.API.Services.Interfaces
{
    public interface IMovementService
    {
        Task<bool> CreateMovementAsync(MovementCreateDTO dto);
        Task<IEnumerable<MovementResponseDTO>> GetAllAsync();
        Task<MovementResponseDTO> GetByIdAsync(int id);
        Task<IEnumerable<MyOrderResponseDTO>> GetMyOrdersAsync(int userId);
        Task<bool> UpdateOrderStatusAsync(int orderId, byte newStatus);
        Task<IEnumerable<MovementResponseDTO>> GetEcommerceOrdersAsync();
    }
}