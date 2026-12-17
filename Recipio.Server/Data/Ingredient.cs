namespace Recipio.Server.Data
{
    public class Ingredient
    {
        public int Id { get; set; }
        public int RecipeId { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal? Amount { get; set; }
        public string? Unit { get; set; }
    }
}
