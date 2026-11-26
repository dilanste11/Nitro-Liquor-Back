namespace NitroLiquor.API.DTOs.ShippingMethods
{
    public class ShippingMethodResponseDTO
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public decimal Price { get; set; }
        public bool? IsActive { get; set; }
    }
}
