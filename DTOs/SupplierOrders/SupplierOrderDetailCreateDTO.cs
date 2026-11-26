namespace NitroLiquor.API.DTOs.SupplierOrders
{
    public class SupplierOrderDetailCreateDTO
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        // Solicitamos el costo unitario para que el backend calcule el subtotal
        public decimal UnitCost { get; set; }
    }
}