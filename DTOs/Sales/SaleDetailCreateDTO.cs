namespace NitroLiquor.API.DTOs.Sales
{
    public class SaleDetailCreateDTO
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
    }
}