namespace NitroLiquor.API.DTOs.ProductTaxes
{
    public class ProductTaxResponseDTO
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Percentage { get; set; }
    }
}