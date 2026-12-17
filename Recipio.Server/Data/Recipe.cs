namespace Recipio.Server.Data
{
    public class Recipe
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? ImageUrl { get; set; }
        public RecipeCategory Category { get; set; }
        public string? SourceUrl { get; set; }
        public string Instructions { get; set; } = string.Empty;
    }
}
