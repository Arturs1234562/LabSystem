using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LabSystem.Data;
using LabSystem.Models;
using System.Security.Claims;

namespace LabSystem.Controllers
{
    [Route("api/[controller]")]
    [Authorize]
    [ApiController]
    public class LoansController : ControllerBase
    {
        private readonly ApiDbContext _context;
        public LoansController(ApiDbContext context) { _context = context; }

        /// <summary>
        /// Parāda visus aktīvos aizdevumus. Dati ir projicēti, lai nerādītu sensitīvu informāciju.
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<object>>> GetLoans()
        {
            var activeLoans = await _context.Loans
                .Include(l => l.User)
                .Include(l => l.Equipment)
                .Where(l => l.Equipment != null && !l.Equipment.IsAvailable)
                // PREZENTĀCIJAI: Izmantoju anonīmo objektu projekciju (.Select), lai API 
                // nekad nesūtītu lietotāju paroļu hešus un citu lieku informāciju.
                .Select(l => new 
                {
                    LoanId = l.Id,
                    EquipmentName = l.Equipment!.Name,
                    BorrowedBy = l.User!.FullName,
                    UserEmail = l.User.Email,
                    BorrowedAt = l.BorrowedAt
                })
                .ToListAsync();

            return Ok(activeLoans);
        }

        /// <summary>
        /// Iekārtas iznomāšana. Automātiski piesaista ielogotajam lietotājam.
        /// </summary>
        [HttpPost("borrow/{equipmentId}")]
        public async Task<IActionResult> BorrowEquipment(int equipmentId)
        {
            // PREZENTĀCIJAI: Identitāte tiek ņemta tieši no JWT Tokena (User.Identity.Name),
            // nevis no lietotāja ievades, garantējot, ka neviens nevar aizņemties cita vārdā.
            var currentUserEmail = User.Identity?.Name;

            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == currentUserEmail);
            if (user == null) return Unauthorized("Lietotājs nav atrasts sistēmā.");

            var equipment = await _context.Equipments.FindAsync(equipmentId);
            
            if (equipment == null || !equipment.IsAvailable)
                return BadRequest("Iekārta nav pieejama vai neeksistē.");

            var loan = new Loan
            {
                EquipmentId = equipmentId,
                UserId = user.Id,
                BorrowedAt = DateTime.Now
            };

            equipment.IsAvailable = false;
            _context.Loans.Add(loan);
            await _context.SaveChangesAsync();

            return Ok($"Iekārta '{equipment.Name}' sekmīgi iznomāta lietotājam {user.FullName}!");
        }

        /// <summary>
        /// Iekārtas atgriešana. Pārbauda, vai ielogotais lietotājs ir tas, kurš iznomāja iekārtu, vai arī vai viņam ir admin tiesības.
        /// </summary>
        [HttpPost("return/{equipmentId}")]
        public async Task<IActionResult> ReturnEquipment(int equipmentId)
        {
            var loan = await _context.Loans
                .Include(l => l.User)
                .FirstOrDefaultAsync(l => l.EquipmentId == equipmentId);

            if (loan == null)
                return NotFound("Šai iekārtu nav reģistrēta aktīva aizdevuma.");

            var currentUserEmail = User.Identity?.Name;
            var isAdmin = User.IsInRole("Admin");

            // PREZENTĀCIJAI: Dubulta pārbaude – iekārtu var atgriezt tikai tās īpašnieks vai administrators.
            if (loan.User?.Email != currentUserEmail && !isAdmin)
            {
                return Forbid("Tu nevari atgriezt iekārtu cita lietotāja vārdā!");
            }

            var equipment = await _context.Equipments.FindAsync(equipmentId);
            if (equipment != null)
            {
                equipment.IsAvailable = true;
            }

            _context.Loans.Remove(loan);
            await _context.SaveChangesAsync();

            return Ok($"Iekārta sekmīgi atgriezta!");
        }
    }
}