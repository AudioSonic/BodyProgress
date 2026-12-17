using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Recipio.Server.Data;

[Route("api/[controller]")]
[ApiController]
public class ShoppingListController : ControllerBase
{
    private readonly RecipioDbContext _context;
    public ShoppingListController(RecipioDbContext context)
    {
        _context = context;
    }

    // GET: api/ShoppingListItem
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ShoppingListItem>>> GetShoppingListItem()
    {
        return await _context.ShoppingListItems.ToListAsync();
    }

    // GET: api/ShoppingListItem/5
    [HttpGet("{id}")]
    public async Task<ActionResult<ShoppingListItem>> GetShoppingListItem(int id)
    {
        var shoppinglistitem = await _context.ShoppingListItems.FindAsync(id);

        if (shoppinglistitem == null)
        {
            return NotFound();
        }

        return shoppinglistitem;
    }

    // PUT: api/ShoppingListItem/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{id}")]
    public async Task<IActionResult> PutShoppingListItem(int? id, ShoppingListItem shoppinglistitem)
    {
        if (id != shoppinglistitem.Id)
        {
            return BadRequest();
        }

        _context.Entry(shoppinglistitem).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!ShoppingListItemExists(id))
            {
                return NotFound();
            }
            else
            {
                throw;
            }
        }

        return NoContent();
    }

    // POST: api/ShoppingListItem
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    public async Task<ActionResult<ShoppingListItem>> PostShoppingListItem(ShoppingListItem shoppinglistitem)
    {
        _context.ShoppingListItems.Add(shoppinglistitem);
        await _context.SaveChangesAsync();

        return CreatedAtAction("GetShoppingListItem", new { id = shoppinglistitem.Id }, shoppinglistitem);
    }

    // DELETE: api/ShoppingListItem/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteShoppingListItem(int? id)
    {
        var shoppinglistitem = await _context.ShoppingListItems.FindAsync(id);
        if (shoppinglistitem == null)
        {
            return NotFound();
        }

        _context.ShoppingListItems.Remove(shoppinglistitem);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool ShoppingListItemExists(int? id)
    {
        return _context.ShoppingListItems.Any(e => e.Id == id);
    }
}
