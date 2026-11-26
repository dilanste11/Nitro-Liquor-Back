namespace NitroLiquor.API.DTOs.Providers
{
    public class ProviderResponseDTO
    {
        public int Id { get; set; }
        public string Document { get; set; } = string.Empty; // NIT o Cédula
        public string Name { get; set; } = string.Empty;
        public string? Email { get; set; }
        public string? Phone { get; set; }
    }
}