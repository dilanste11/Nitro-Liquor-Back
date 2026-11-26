using NitroLiquor.API.DTOs.Inventory;

namespace NitroLiquor.API.Services
{
    public interface IInventoryService
    {
        Task<IEnumerable<SuggestedOrderItemDTO>> GetSuggestedOrderAsync();
    }
}