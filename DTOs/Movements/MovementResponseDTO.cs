namespace NitroLiquor.API.DTOs.Movements
{
    public class MovementResponseDTO
    {
        public int Id { get; set; }
        public string OrderNumber { get; set; } = string.Empty;
        public DateTime? OrderDate { get; set; }
        public string Type { get; set; } = string.Empty;
        public string? Note { get; set; }
        public decimal Total { get; set; }
        public byte? Status { get; set; } 
        public List<MovementDetailResponseDTO> Details { get; set; } = new List<MovementDetailResponseDTO>();
    }
}