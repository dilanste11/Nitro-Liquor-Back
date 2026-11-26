namespace NitroLiquor.API.DTOs.Categories
{
    public class CategoryUpdateDTO
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
    }
}