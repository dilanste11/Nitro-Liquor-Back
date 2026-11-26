namespace NitroLiquor.API.DTOs.Movements
{
    public class MyOrderResponseDTO
    {
        public int Id { get; set; }
        public string OrderNumber { get; set; } = null!;
        public DateTime? OrderDate { get; set; }
        public decimal Total { get; set; }
        public int? Status { get; set; } // 1: Pendiente, 2: Empacando, 3: Enviado, 4: Entregado
        public int ItemsCount { get; set; } // Cuántos productos compró en total en esa orden
    }
}
