namespace NitroLiquor.API.Helpers
{
    public class PagedResponse<T>
    {
        public int TotalItems { get; set; }
        public int TotalPages { get; set; }
        public int CurrentPage { get; set; }
        public IEnumerable<T> Data { get; set; } = new List<T>();
    }
}