using AutoMapper;
using Microsoft.EntityFrameworkCore;
using NitroLiquor.API.DTOs.Roles;
using NitroLiquor.API.Models;
using NitroLiquor.API.Services.Interfaces;

namespace NitroLiquor.API.Services
{
    public class RoleService : IRoleService
    {
        private readonly BusinessManagementNitroContext _context;
        private readonly IMapper _mapper;

        public RoleService(BusinessManagementNitroContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<IEnumerable<RoleResponseDTO>> GetAllRolesAsync()
        {
            var roles = await _context.Rols.ToListAsync(); // Cambia 'Rols' por el DbSet de tu contexto
            return _mapper.Map<IEnumerable<RoleResponseDTO>>(roles);
        }

        public async Task<RoleResponseDTO> GetRoleByIdAsync(int id)
        {
            var role = await _context.Rols.FindAsync(id);
            if (role == null) throw new Exception("Rol no encontrado");
            return _mapper.Map<RoleResponseDTO>(role);
        }

        public async Task<RoleResponseDTO> CreateRoleAsync(RoleCreateDTO dto)
        {
            var role = _mapper.Map<Rol>(dto);
            _context.Rols.Add(role);
            await _context.SaveChangesAsync();
            return _mapper.Map<RoleResponseDTO>(role);
        }

        public async Task<bool> UpdateRoleAsync(int id, RoleCreateDTO dto)
        {
            var role = await _context.Rols.FindAsync(id);
            if (role == null) return false;

            _mapper.Map(dto, role);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteRoleAsync(int id)
        {
            var role = await _context.Rols.FindAsync(id);
            if (role == null) return false;

            _context.Rols.Remove(role);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}