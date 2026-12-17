namespace Recipio.Server.Data
{
    public class ShoppingListItem
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal? Amount { get; set; }
        public string? Unit { get; set; }
        public bool IsComplete { get; set; }
        public int? RecipeId { get; set; }
    }
}