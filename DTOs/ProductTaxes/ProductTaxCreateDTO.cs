namespace NitroLiquor.API.DTOs.ProductTaxes
{
    public class ProductTaxCreateDTO
    {
        public string Name { get; set; } = string.Empty;
        public decimal Percentage { get; set; }
    }
}