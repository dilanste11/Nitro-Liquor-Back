using NitroLiquor.API.DTOs.Products;
using NitroLiquor.API.Helpers;

namespace NitroLiquor.API.Services
{
    public interface IProductService
    {
        Task<PagedResponse<ProductResponseDTO>> GetProductsPagedAsync(ProductFilterDTO filter);
        Task<IEnumerable<ProductResponseDTO>> GetAllProductsAsync();
        Task<ProductResponseDTO?> GetProductByIdAsync(int id);
        Task<ProductResponseDTO> CreateProductAsync(ProductCreateDTO dto);
        Task<bool> UpdateProductAsync(int id, ProductUpdateDTO dto);
        Task<bool> DeleteProductAsync(int id);
    }
}