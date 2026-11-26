namespace NitroLiquor.API.DTOs.Sales
{
    public class SaleCreateDTO
    {
        public int ResponsibleId { get; set; } // El usuario (cajero) que hace la venta
        public int? BuyerId { get; set; } // Cliente (opcional)
        public int PaymentFormId { get; set; } // ID del método de pago (ej. 1 = Efectivo)
        public string? Note { get; set; }

        public List<SaleDetailCreateDTO> Details { get; set; } = new List<SaleDetailCreateDTO>();
    }
}