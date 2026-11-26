using Microsoft.EntityFrameworkCore;
using NitroLiquor.API.DTOs.ShippingMethods;
using NitroLiquor.API.Models;

namespace NitroLiquor.API.Services
{
    public interface IShippingMethodService
    {
        Task<IEnumerable<ShippingMethodResponseDTO>> GetAllAsync();
        Task<IEnumerable<ShippingMethodResponseDTO>> GetActiveAsync();
        Task<ShippingMethodResponseDTO?> GetByIdAsync(int id);
        Task<ShippingMethodResponseDTO> CreateAsync(ShippingMethodCreateDTO dto);
        Task<bool> UpdateAsync(int id, ShippingMethodUpdateDTO dto);
        Task<bool> DeleteAsync(int id);
    }

    public class ShippingMethodService : IShippingMethodService
    {
        private readonly BusinessManagementNitroContext _context; // Usa el nombre real de tu DbContext

        public ShippingMethodService(BusinessManagementNitroContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<ShippingMethodResponseDTO>> GetAllAsync()
        {
            return await _context.ShippingMethods
                .Select(sm => new ShippingMethodResponseDTO
                {
                    Id = sm.Id,
                    Name = sm.Name,
                    Price = sm.Price,
                    IsActive = sm.IsActive
                }).ToListAsync();
        }

        public async Task<IEnumerable<ShippingMethodResponseDTO>> GetActiveAsync()
        {
            // Filtra donde is_active sea 1 (true)
            return await _context.ShippingMethods
                .Where(sm => sm.IsActive == true)
                .Select(sm => new ShippingMethodResponseDTO
                {
                    Id = sm.Id,
                    Name = sm.Name,
                    Price = sm.Price,
                    IsActive = sm.IsActive
                }).ToListAsync();
        }

        public async Task<ShippingMethodResponseDTO?> GetByIdAsync(int id)
        {
            var sm = await _context.ShippingMethods.FindAsync(id);
            if (sm == null) return null;

            return new ShippingMethodResponseDTO
            {
                Id = sm.Id,
                Name = sm.Name,
                Price = sm.Price,
                IsActive = sm.IsActive
            };
        }

        public async Task<ShippingMethodResponseDTO> CreateAsync(ShippingMethodCreateDTO dto)
        {
            var shippingMethod = new ShippingMethod
            {
                Name = dto.Name,
                Price = dto.Price,
                IsActive = dto.IsActive ?? true // Si envían null, por defecto lo activamos
            };

            _context.ShippingMethods.Add(shippingMethod);
            await _context.SaveChangesAsync();

            return new ShippingMethodResponseDTO
            {
                Id = shippingMethod.Id,
                Name = shippingMethod.Name,
                Price = shippingMethod.Price,
                IsActive = shippingMethod.IsActive
            };
        }

        public async Task<bool> UpdateAsync(int id, ShippingMethodUpdateDTO dto)
        {
            var shippingMethod = await _context.ShippingMethods.FindAsync(id);
            if (shippingMethod == null) return false;

            shippingMethod.Name = dto.Name;
            shippingMethod.Price = dto.Price;
            shippingMethod.IsActive = dto.IsActive;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var shippingMethod = await _context.ShippingMethods.FindAsync(id);
            if (shippingMethod == null) return false;

            _context.ShippingMethods.Remove(shippingMethod);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}