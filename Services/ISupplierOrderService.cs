using NitroLiquor.API.DTOs.SupplierOrders;

namespace NitroLiquor.API.Services
{
    public interface ISupplierOrderService
    {
        Task<bool> ProcessSupplierOrderAsync(SupplierOrderCreateDTO dto);
    }
}