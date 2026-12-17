using Microsoft.EntityFrameworkCore;
using Recipio.Server.Data;
using System.Diagnostics.Metrics;

public class RecipioDbContext : DbContext
{
    public RecipioDbContext(DbContextOptions<RecipioDbContext> options) : base(options)
    {

    }

    public DbSet<Ingredient> Ingredients { get; set; }
    public DbSet<Recipe> Recipes { get; set; }
    public DbSet<ShoppingListItem> ShoppingListItems { get; set; }
}


