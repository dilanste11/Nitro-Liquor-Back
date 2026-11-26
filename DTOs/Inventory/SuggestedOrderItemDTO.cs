namespace NitroLiquor.API.DTOs.Inventory
{
    public class SuggestedOrderItemDTO
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string ProviderName { get; set; } = string.Empty;
        public int CurrentStock { get; set; }
        public int MinStock { get; set; }
        public int MaxStock { get; set; }

        // El cálculo de cuántas botellas pedir
        public int QuantityToOrder { get; set; }
    }
}