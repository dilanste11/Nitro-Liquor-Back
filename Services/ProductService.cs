using AutoMapper;
using Microsoft.EntityFrameworkCore;
using NitroLiquor.API.DTOs.Products;
using NitroLiquor.API.Models;
using NitroLiquor.API.Helpers;

namespace NitroLiquor.API.Services
{
    public class ProductService : IProductService
    {
        private readonly BusinessManagementNitroContext _context;
        private readonly IMapper _mapper;
        private readonly IImageService _imageService;

        // Inyectamos el contexto, el mapper y nuestro servicio de Cloudinary
        public ProductService(BusinessManagementNitroContext context, IMapper mapper, IImageService imageService)
        {
            _context = context;
            _mapper = mapper;
            _imageService = imageService;
        }

        public async Task<IEnumerable<ProductResponseDTO>> GetAllProductsAsync()
        {
            var products = await _context.Products.ToListAsync();
            return _mapper.Map<IEnumerable<ProductResponseDTO>>(products);
        }

        public async Task<ProductResponseDTO?> GetProductByIdAsync(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null) return null;
            return _mapper.Map<ProductResponseDTO>(product);
        }

        public async Task<ProductResponseDTO> CreateProductAsync(ProductCreateDTO dto)
        {
            var product = _mapper.Map<Product>(dto);

            // 1. Validaciones de negocio: El stock mínimo no puede ser mayor al máximo
            if (dto.StockMinimum > dto.StockMaximum)
                throw new Exception("El stock mínimo no puede ser mayor al stock máximo.");

            // 2. Si viene una imagen, la subimos a Cloudinary
            if (dto.Image != null)
            {
                var imageUrl = await _imageService.UploadImageAsync(dto.Image, "NitroProducts");
                product.ImageUrl = imageUrl;
            }

            _context.Products.Add(product);
            await _context.SaveChangesAsync();
            return _mapper.Map<ProductResponseDTO>(product);
        }

        public async Task<bool> UpdateProductAsync(int id, ProductUpdateDTO dto)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null) return false;

            if (dto.StockMinimum > dto.StockMaximum)
                throw new Exception("El stock mínimo no puede ser mayor al stock máximo.");

            _mapper.Map(dto, product);

            // Si el usuario subió una imagen nueva, la reemplazamos
            if (dto.Image != null)
            {
                var imageUrl = await _imageService.UploadImageAsync(dto.Image, "NitroProducts");
                product.ImageUrl = imageUrl;
            }

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteProductAsync(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null) return false;

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();
            return true;
        }

        // Añade este método a tu ProductService
        public async Task<PagedResponse<ProductResponseDTO>> GetProductsPagedAsync(ProductFilterDTO filter)
        {
            // 1. Iniciamos la consulta sin ejecutarla todavía
            var query = _context.Products.AsQueryable();

            // 2. Aplicamos filtros si vienen en la petición
            if (!string.IsNullOrWhiteSpace(filter.SearchTerm))
            {
                query = query.Where(p => p.Name.Contains(filter.SearchTerm));
            }

            if (filter.CategoryId.HasValue)
            {
                query = query.Where(p => p.ProductCategoryId == filter.CategoryId);
            }

            // 3. Contamos el total de registros que coinciden con los filtros
            var totalItems = await query.CountAsync();

            // 4. Aplicamos la paginación (Skip y Take) y ejecutamos la consulta
            var products = await query
                .Skip((filter.PageNumber - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .ToListAsync();

            // 5. Retornamos el objeto formateado
            return new PagedResponse<ProductResponseDTO>
            {
                TotalItems = totalItems,
                TotalPages = (int)Math.Ceiling(totalItems / (double)filter.PageSize),
                CurrentPage = filter.PageNumber,
                Data = _mapper.Map<IEnumerable<ProductResponseDTO>>(products)
            };
        }
    }
}