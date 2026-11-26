using Microsoft.AspNetCore.Http;

namespace NitroLiquor.API.DTOs.Products
{
    public class ProductUpdateDTO
    {
        public int Id { get; set; }
        public string Reference { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public decimal? PricePurchase { get; set; }
        public decimal PriceSale { get; set; }
        public int? Quantity { get; set; }
        public int? StockMinimum { get; set; }
        public int? StockMaximum { get; set; }
        public int ProductCategoryId { get; set; }
        public int SupplierId { get; set; }
        public int ProductTaxId { get; set; }

        // Archivo físico que enviaremos desde el frontend
        public IFormFile? Image { get; set; }
    }
}