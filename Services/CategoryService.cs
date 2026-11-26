using AutoMapper;
using Microsoft.EntityFrameworkCore;
using NitroLiquor.API.DTOs.Categories;
using NitroLiquor.API.Models;

namespace NitroLiquor.API.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly BusinessManagementNitroContext _context;
        private readonly IMapper _mapper;

        public CategoryService(BusinessManagementNitroContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<IEnumerable<CategoryResponseDTO>> GetAllCategoriesAsync()
        {
            var categories = await _context.ProductCategories.ToListAsync();
            return _mapper.Map<IEnumerable<CategoryResponseDTO>>(categories);
        }

        public async Task<CategoryResponseDTO?> GetCategoryByIdAsync(int id)
        {
            var category = await _context.ProductCategories.FindAsync(id);
            if (category == null) return null;
            return _mapper.Map<CategoryResponseDTO>(category);
        }

        public async Task<CategoryResponseDTO> CreateCategoryAsync(CategoryCreateDTO dto)
        {
            var category = _mapper.Map<ProductCategory>(dto);
            _context.ProductCategories.Add(category);
            await _context.SaveChangesAsync();
            return _mapper.Map<CategoryResponseDTO>(category);
        }

        public async Task<bool> UpdateCategoryAsync(int id, CategoryUpdateDTO dto)
        {
            var category = await _context.ProductCategories.FindAsync(id);
            if (category == null) return false;

            // AutoMapper actualiza las propiedades del modelo existente basándose en el DTO
            _mapper.Map(dto, category);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteCategoryAsync(int id)
        {
            var category = await _context.ProductCategories.FindAsync(id);
            if (category == null) return false;

            _context.ProductCategories.Remove(category);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}