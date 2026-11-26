namespace NitroLiquor.API.DTOs.ShippingMethods
{
    public class ShippingMethodCreateDTO
    {
        public string Name { get; set; } = null!;
        public decimal Price { get; set; }
        public bool? IsActive { get; set; }
    }
}
