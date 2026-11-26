namespace NitroLiquor.API.DTOs.Movements
{
    public class MovementDetailCreateDTO
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal Subtotal { get; set; }
    }
}