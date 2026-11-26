namespace NitroLiquor.API.DTOs.Users
{
    public class UserResponseDTO
    {
        public int Id { get; set; }
        public string Document { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public int Status { get; set; }
        public int RolId { get; set; }
    }
}