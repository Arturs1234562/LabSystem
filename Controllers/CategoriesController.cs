using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LabSystem.Data;
using LabSystem.Models;
using Microsoft.AspNetCore.Authorization;

namespace LabSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        private readonly ApiDbContext _context;
        public CategoriesController(ApiDbContext context) { _context = context; }
/// <summary>
/// Šī funkcija atgriež visu kategoriju sarakstu no datubāzes. Katra kategorija satur informāciju par tās nosaukumu un saistītajām iekārtām.
/// </summary>
/// <returns></returns>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Category>>> GetCategories() => await _context.Categories.ToListAsync();
/// <summary>
/// Šī funkcija pievieno jaunu kategoriju datubāzei. Saņem Category objektu, kas satur kategorijas nosaukumu un saistītās iekārtas (ja tādas ir). Pēc veiksmīgas pievienošanas atgriež pievienoto kategoriju. (Tikai administratoriem)
/// </summary>
/// <param name="category"></param>
/// <returns></returns>
        [Authorize(Roles = "Admin")] // Tikai admini var pievienot kategorijas
        [HttpPost]
        public async Task<ActionResult<Category>> PostCategory(Category category)
        {
            _context.Categories.Add(category);
            await _context.SaveChangesAsync();
            return Ok(category);
        }
/// <summary>
        /// Izdzēš kategoriju pēc tās ID numura. (Tikai administratoriem)
        /// </summary>
        [Authorize(Roles = "Admin")] // Tikai admini var dzēst kategorijas
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCategory(int id)
        {
            var category = await _context.Categories.FindAsync(id);
            if (category == null)
            {
                return NotFound("Kategorija nav atrasta.");
            }

            _context.Categories.Remove(category);
            await _context.SaveChangesAsync();

            return NoContent();
        }
/// <summary>
/// Atjaunina esošu kategoriju. (Tikai administratoriem)
/// </summary>
[Authorize(Roles = "Admin")]
[HttpPut("{id}")]
public async Task<IActionResult> PutCategory(int id, Category category)
{
    if (id != category.Id) return BadRequest("ID nesakrīt.");

    _context.Entry(category).State = EntityState.Modified;

    try
    {
        await _context.SaveChangesAsync();
    }
    catch (DbUpdateConcurrencyException)
    {
        if (!_context.Categories.Any(e => e.Id == id)) return NotFound();
        else throw;
    }

    return NoContent();
}
    }
}