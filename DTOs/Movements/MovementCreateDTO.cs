namespace NitroLiquor.API.DTOs.Movements
{
    public class MovementCreateDTO
    {
        public string OrderNumber { get; set; } = string.Empty;
        public DateTime? OrderDate { get; set; }
        public DateTime? PaymentDate { get; set; }

        // Aquí enviaremos "AJUSTE", "VENTA" o "COMPRA"
        public string Type { get; set; } = string.Empty;

        public string? Note { get; set; }
        public decimal Total { get; set; }
        public int? BuyerId { get; set; }

        // Obligatorios según tu BD
        public int ResponsibleId { get; set; }
        public int PaymentFormId { get; set; }

        public int? ShippingMethodId { get; set; }
        public byte? Status { get; set; }

        // Lista de productos afectados en este movimiento
        public List<MovementDetailCreateDTO> Details { get; set; } = new List<MovementDetailCreateDTO>();
    }
}