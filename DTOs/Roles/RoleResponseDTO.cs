namespace NitroLiquor.API.DTOs.Roles
{
    public class RoleResponseDTO
    {
        public int Id { get; set; }
        public string Code { get; set; } = string.Empty;
        public string? Description { get; set; }
    }
}