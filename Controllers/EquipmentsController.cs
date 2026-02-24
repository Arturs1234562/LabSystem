using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LabSystem.Data;
using LabSystem.Models;
using Microsoft.AspNetCore.Authorization;

namespace LabSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EquipmentsController : ControllerBase
    {
        private readonly ApiDbContext _context;
        public EquipmentsController(ApiDbContext context) { _context = context; }
/// <summary>
/// Šī funkcija atgriež visu iekārtu sarakstu no datubāzes, iekļaujot katras iekārtas kategoriju. Katra iekārta satur informāciju par tās nosaukumu, pieejamību un saistīto kategoriju.
/// </summary>
/// <returns></returns>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Equipment>>> GetEquipments()
        {
            
            return await _context.Equipments
                .Include(e => e.Category)
                .ToListAsync();
        }
/// <summary>
/// Šī funkcija pievieno jaunu iekārtu datubāzei. Saņem Equipment objektu, kas satur iekārtas nosaukumu, pieejamības statusu un saistīto kategoriju (ja tāda ir). Pēc veiksmīgas pievienošanas atgriež pievienoto iekārtu. (Tikai administratoriem)
/// </summary>
/// <param name="equipment"></param>
/// <returns></returns>
       
        [Authorize(Roles = "Admin")] // Tikai admini var pievienot iekārtas
        [HttpPost]
        public async Task<ActionResult<Equipment>> PostEquipment(Equipment equipment)
        {
            _context.Equipments.Add(equipment);
            await _context.SaveChangesAsync();
            return Ok(equipment);
        }
/// <summary>
        /// Izdzēš iekārtu pēc tās ID numura. (Tikai administratoriem)
        /// </summary>
        [Authorize(Roles = "Admin")] // Tikai admini var dzēst iekārtas
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEquipment(int id)
        {
            var equipment = await _context.Equipments.FindAsync(id);
            if (equipment == null)
            {
                return NotFound("Iekārta nav atrasta.");
            }

            _context.Equipments.Remove(equipment);
            await _context.SaveChangesAsync();

            return NoContent(); // 204 No Content ir standarts veiksmīgai dzēšanai
        }
/// <summary>
/// Atjaunina informāciju par esošu iekārtu. (Tikai administratoriem)
/// </summary>
[Authorize(Roles = "Admin")]
[HttpPut("{id}")]
public async Task<IActionResult> PutEquipment(int id, Equipment equipment)
{
    if (id != equipment.Id) return BadRequest();

    _context.Entry(equipment).State = EntityState.Modified;

    try {
        await _context.SaveChangesAsync();
    }
    catch (DbUpdateConcurrencyException) {
        if (!_context.Equipments.Any(e => e.Id == id)) return NotFound();
        else throw;
    }
    return NoContent();
}
    }
}