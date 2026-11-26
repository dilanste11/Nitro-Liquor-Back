using AutoMapper;
using Microsoft.EntityFrameworkCore;
using NitroLiquor.API.DTOs.PaymentForms;
using NitroLiquor.API.Models;
using NitroLiquor.API.Services.Interfaces;

namespace NitroLiquor.API.Services
{
    public class PaymentFormService : IPaymentFormService
    {
        private readonly BusinessManagementNitroContext _context;
        private readonly IMapper _mapper;

        public PaymentFormService(BusinessManagementNitroContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<IEnumerable<PaymentFormResponseDTO>> GetAllAsync()
        {
            var forms = await _context.PaymentForms.ToListAsync();
            return _mapper.Map<IEnumerable<PaymentFormResponseDTO>>(forms);
        }

        public async Task<PaymentFormResponseDTO> GetByIdAsync(int id)
        {
            var form = await _context.PaymentForms.FindAsync(id);
            if (form == null) throw new Exception("Forma de pago no encontrada");
            return _mapper.Map<PaymentFormResponseDTO>(form);
        }

        public async Task<PaymentFormResponseDTO> CreateAsync(PaymentFormCreateDTO dto)
        {
            var form = _mapper.Map<PaymentForm>(dto);
            _context.PaymentForms.Add(form);
            await _context.SaveChangesAsync();
            return _mapper.Map<PaymentFormResponseDTO>(form);
        }

        public async Task<bool> UpdateAsync(int id, PaymentFormCreateDTO dto)
        {
            var form = await _context.PaymentForms.FindAsync(id);
            if (form == null) return false;

            _mapper.Map(dto, form);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var form = await _context.PaymentForms.FindAsync(id);
            if (form == null) return false;

            _context.PaymentForms.Remove(form);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}