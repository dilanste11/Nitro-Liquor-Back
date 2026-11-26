namespace NitroLiquor.API.DTOs.Categories
{
    public class CategoryResponseDTO
    {
        // Asegúrate de que los nombres coincidan con los de tu modelo original ProductCategory
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
    }
}