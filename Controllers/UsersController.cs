using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LabSystem.Data;
using LabSystem.Models;
using Microsoft.AspNetCore.Authorization; // ŠĪ RINDIŅA IR KRITISKA!

namespace LabSystem.Controllers

{
/// <summary>
/// Šis kontrolieris pārvalda lietotājus. Tas ļauj skatīt visu lietotāju sarakstu un pievienot jaunus lietotājus. Tomērtagad viss kontrolieris ir aizslēgts tikai adminiem, kas nozīmē, ka tikai sistēmas administratori var piekļūt šīm funkcijām. Šī ir svarīgi, jo mēs nevēlamies, lai parastie lietotāji varētu redzēt vai pievienot citus lietotājus sistēmā. (Tikai administratoriem)
/// </summary>   
    [Authorize(Roles = "Admin")] // Tagad viss kontrolieris ir aizslēgts tikai adminiem
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly ApiDbContext _context;
        public UsersController(ApiDbContext context) { _context = context; }

        /// <summary>
        /// Atgriež visu lietotāju sarakstu.
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<User>>> GetUsers() => await _context.Users.ToListAsync();

        /// <summary>
        /// Pievieno jaunu lietotāju. (Tikai administratoriem)
        /// </summary>
        [Authorize(Roles = "Admin")] 
        [HttpPost]
        public async Task<ActionResult<User>> PostUser(User user)
        {
            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            return Ok(user);
        }
/// <summary>
/// Izdzēš lietotāju. (Tikai administratoriem)
/// </summary>
[Authorize(Roles = "Admin")] // ŠĪ RINDIŅA IR KRITISKA, LAI ŠĪ FUNKCIJA BŪTU PIEEJAMA TIKAI ADMINISTRATORIEM
[HttpDelete("{id}")]
public async Task<IActionResult> DeleteUser(int id)
{
    var user = await _context.Users.FindAsync(id);
    if (user == null)
    {
        return NotFound("Lietotājs nav atrasts.");
    }

    _context.Users.Remove(user);
    await _context.SaveChangesAsync();

    return NoContent(); // Atgriež 204 kodu
}
    }
}