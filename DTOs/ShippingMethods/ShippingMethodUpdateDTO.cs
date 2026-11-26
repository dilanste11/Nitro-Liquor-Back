namespace NitroLiquor.API.DTOs.ShippingMethods
{
    public class ShippingMethodUpdateDTO
    {
        public string Name { get; set; } = null!;
        public decimal Price { get; set; }
        public bool? IsActive { get; set; }
    }
}
