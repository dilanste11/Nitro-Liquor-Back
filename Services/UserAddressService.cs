using AutoMapper;
using Microsoft.EntityFrameworkCore;
using NitroLiquor.API.DTOs.UserAddresses;
using NitroLiquor.API.Models;

namespace NitroLiquor.API.Services
{
    public class UserAddressService : IUserAddressService
    {
        private readonly BusinessManagementNitroContext _context;
        private readonly IMapper _mapper;

        public UserAddressService(BusinessManagementNitroContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<IEnumerable<UserAddressResponseDTO>> GetAddressesByUserIdAsync(int userId)
        {
            // Filtramos solo las direcciones que le pertenecen al cliente
            var addresses = await _context.UserAddresses
                                          .Where(a => a.UserId == userId)
                                          .ToListAsync();

            return _mapper.Map<IEnumerable<UserAddressResponseDTO>>(addresses);
        }

        public async Task<UserAddressResponseDTO?> GetAddressByIdAsync(int id)
        {
            var address = await _context.UserAddresses.FindAsync(id);
            if (address == null) return null;
            return _mapper.Map<UserAddressResponseDTO>(address);
        }

        public async Task<UserAddressResponseDTO> CreateAddressAsync(UserAddressCreateDTO dto)
        {
            var address = _mapper.Map<UserAddress>(dto);
            _context.UserAddresses.Add(address);
            await _context.SaveChangesAsync();
            return _mapper.Map<UserAddressResponseDTO>(address);
        }

        public async Task<bool> UpdateAddressAsync(int id, UserAddressUpdateDTO dto)
        {
            var address = await _context.UserAddresses.FindAsync(id);
            if (address == null) return false;

            _mapper.Map(dto, address);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAddressAsync(int id)
        {
            var address = await _context.UserAddresses.FindAsync(id);
            if (address == null) return false;

            _context.UserAddresses.Remove(address);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}