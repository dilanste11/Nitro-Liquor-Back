using AutoMapper;
using Microsoft.EntityFrameworkCore;
using NitroLiquor.API.DTOs.Users;
using NitroLiquor.API.Models;

namespace NitroLiquor.API.Services
{
    public class UserService : IUserService
    {
        private readonly BusinessManagementNitroContext _context;
        private readonly IMapper _mapper;

        public UserService(BusinessManagementNitroContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<bool> UpdateMyProfileAsync(int id, UserUpdateDTO dto)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null) return false;

            // Actualizamos manualmente SOLO lo permitido (evitamos que AutoMapper meta un RolId = 0)
            user.Document = dto.Document ?? user.Document;
            user.Name = dto.Name ?? user.Name;
            user.LastName = dto.LastName ?? user.LastName;
            user.Username = dto.Username ?? user.Username;
            user.Email = dto.Email ?? user.Email;
            user.PhoneNumber = dto.PhoneNumber ?? user.PhoneNumber;

            if (dto.BirthDate != default)
            {
                user.BirthDate = dto.BirthDate;
            }

            // Si escribió una contraseña nueva, se encripta y se guarda
            if (!string.IsNullOrEmpty(dto.Password))
            {
                user.Password = BCrypt.Net.BCrypt.HashPassword(dto.Password);
            }

            _context.Users.Update(user);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<UserResponseDTO>> GetAllUsersAsync()
        {
            var users = await _context.Users.ToListAsync();
            return _mapper.Map<IEnumerable<UserResponseDTO>>(users);
        }

        public async Task<UserResponseDTO?> GetUserByIdAsync(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null) return null;
            return _mapper.Map<UserResponseDTO>(user);
        }

        public async Task<UserResponseDTO> CreateUserAsync(UserCreateDTO dto)
        {
            var user = _mapper.Map<User>(dto);

            // LA MAGIA: Encriptamos la contraseña antes de guardarla
            user.Password = BCrypt.Net.BCrypt.HashPassword(dto.Password);

            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            return _mapper.Map<UserResponseDTO>(user);
        }

        public async Task<bool> UpdateUserAsync(int id, UserUpdateDTO dto)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null) return false;

            // Actualizamos los datos básicos (AutoMapper ignora lo que no está en el DTO, como el Password)
            _mapper.Map(dto, user);

            if (dto.RolId > 0)
            {
                user.RolId = dto.RolId;
            }
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteUserAsync(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null) return false;

            // En un sistema real de inventarios, no solemos hacer DELETE físico, 
            // sino que cambiamos el Status = 0 (Borrado lógico), pero por ahora lo haremos físico.
            _context.Users.Remove(user);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}