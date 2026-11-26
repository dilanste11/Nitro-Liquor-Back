namespace NitroLiquor.API.DTOs.PaymentForms
{
    public class PaymentFormCreateDTO
    {
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? Visibility { get; set; }
        public bool? IsActive { get; set; } = true;
    }
}