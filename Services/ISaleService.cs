using NitroLiquor.API.DTOs.Sales;

namespace NitroLiquor.API.Services
{
    public interface ISaleService
    {
        Task<bool> ProcessPosSaleAsync(SaleCreateDTO saleDto);
        Task<bool> ProcessEcommerceOrderAsync(EcommerceOrderCreateDTO orderDto); // Nuevo método
    }
}