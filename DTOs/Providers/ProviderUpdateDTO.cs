namespace NitroLiquor.API.DTOs.Providers
{
    public class ProviderUpdateDTO
    {
        public int Id { get; set; }
        public string Document { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string? Email { get; set; }
        public string? Phone { get; set; }
    }
}