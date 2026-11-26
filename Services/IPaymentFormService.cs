using NitroLiquor.API.DTOs.PaymentForms;

namespace NitroLiquor.API.Services.Interfaces
{
    public interface IPaymentFormService
    {
        Task<IEnumerable<PaymentFormResponseDTO>> GetAllAsync();
        Task<PaymentFormResponseDTO> GetByIdAsync(int id);
        Task<PaymentFormResponseDTO> CreateAsync(PaymentFormCreateDTO dto);
        Task<bool> UpdateAsync(int id, PaymentFormCreateDTO dto);
        Task<bool> DeleteAsync(int id);
    }
}