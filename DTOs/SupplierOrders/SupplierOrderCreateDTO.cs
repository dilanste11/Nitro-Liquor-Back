namespace NitroLiquor.API.DTOs.SupplierOrders
{
    public class SupplierOrderCreateDTO
    {
        public int SupplierId { get; set; }
        public int ResponsibleId { get; set; } // El usuario (almacenista) que recibe el pedido
        public string? OrderType { get; set; } // Ej: "COMPRA DIRECTA", "REPOSICIÓN"
        public string? Observation { get; set; }

        public List<SupplierOrderDetailCreateDTO> Details { get; set; } = new List<SupplierOrderDetailCreateDTO>();
    }
}