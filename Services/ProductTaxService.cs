using AutoMapper;
using Microsoft.EntityFrameworkCore;
using NitroLiquor.API.DTOs.ProductTaxes;
using NitroLiquor.API.Models;

namespace NitroLiquor.API.Services
{
    public class ProductTaxService : IProductTaxService
    {
        private readonly BusinessManagementNitroContext _context;
        private readonly IMapper _mapper;

        public ProductTaxService(BusinessManagementNitroContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<IEnumerable<ProductTaxResponseDTO>> GetAllProductTaxesAsync()
        {
            var taxes = await _context.ProductTaxes.ToListAsync();
            return _mapper.Map<IEnumerable<ProductTaxResponseDTO>>(taxes);
        }

        public async Task<ProductTaxResponseDTO?> GetProductTaxByIdAsync(int id)
        {
            var tax = await _context.ProductTaxes.FindAsync(id);
            if (tax == null) return null;
            return _mapper.Map<ProductTaxResponseDTO>(tax);
        }

        public async Task<ProductTaxResponseDTO> CreateProductTaxAsync(ProductTaxCreateDTO dto)
        {
            var tax = _mapper.Map<ProductTax>(dto);
            _context.ProductTaxes.Add(tax);
            await _context.SaveChangesAsync();
            return _mapper.Map<ProductTaxResponseDTO>(tax);
        }

        public async Task<bool> UpdateProductTaxAsync(int id, ProductTaxUpdateDTO dto)
        {
            var tax = await _context.ProductTaxes.FindAsync(id);
            if (tax == null) return false;

            _mapper.Map(dto, tax);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteProductTaxAsync(int id)
        {
            var tax = await _context.ProductTaxes.FindAsync(id);
            if (tax == null) return false;

            _context.ProductTaxes.Remove(tax);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}