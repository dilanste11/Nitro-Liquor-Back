using NitroLiquor.API.DTOs.ProductTaxes;

namespace NitroLiquor.API.Services
{
    public interface IProductTaxService
    {
        Task<IEnumerable<ProductTaxResponseDTO>> GetAllProductTaxesAsync();
        Task<ProductTaxResponseDTO?> GetProductTaxByIdAsync(int id);
        Task<ProductTaxResponseDTO> CreateProductTaxAsync(ProductTaxCreateDTO dto);
        Task<bool> UpdateProductTaxAsync(int id, ProductTaxUpdateDTO dto);
        Task<bool> DeleteProductTaxAsync(int id);
    }
}