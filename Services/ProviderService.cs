using AutoMapper;
using Microsoft.EntityFrameworkCore;
using NitroLiquor.API.DTOs.Providers;
using NitroLiquor.API.Models;

namespace NitroLiquor.API.Services
{
    public class ProviderService : IProviderService
    {
        private readonly BusinessManagementNitroContext _context;
        private readonly IMapper _mapper;

        public ProviderService(BusinessManagementNitroContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<IEnumerable<ProviderResponseDTO>> GetAllProvidersAsync()
        {
            var providers = await _context.Suppliers.ToListAsync();
            return _mapper.Map<IEnumerable<ProviderResponseDTO>>(providers);
        }

        public async Task<ProviderResponseDTO?> GetProviderByIdAsync(int id)
        {
            var provider = await _context.Suppliers.FindAsync(id);
            if (provider == null) return null;
            return _mapper.Map<ProviderResponseDTO>(provider);
        }

        public async Task<ProviderResponseDTO> CreateProviderAsync(ProviderCreateDTO dto)
        {
            var provider = _mapper.Map<Supplier>(dto);
            _context.Suppliers.Add(provider);
            await _context.SaveChangesAsync();
            return _mapper.Map<ProviderResponseDTO>(provider);
        }

        public async Task<bool> UpdateProviderAsync(int id, ProviderUpdateDTO dto)
        {
            var provider = await _context.Suppliers.FindAsync(id);
            if (provider == null) return false;

            _mapper.Map(dto, provider);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteProviderAsync(int id)
        {
            var provider = await _context.Suppliers.FindAsync(id);
            if (provider == null) return false;

            _context.Suppliers.Remove(provider);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}