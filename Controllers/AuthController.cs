using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using LabSystem.Data;
using LabSystem.Models;

namespace LabSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IConfiguration _config;
        private readonly ApiDbContext _context;

        public AuthController(IConfiguration config, ApiDbContext context)
        {
            _config = config;
            _context = context;
        }
/// <summary>
/// Šī funkcija apstrādā lietotāja pieteikšanos. Saņem LoginModel objektu, kas satur lietotāja e-pastu un paroli. Pārbauda, vai šie dati atbilst kādam lietotājam datubāzē (ignorējot lielos/mazos burtus e-pastā). Ja dati ir pareizi vai ja tas ir admins ar iepriekš noteiktu e-pastu un paroli, izveido JWT tokenu, kurā iekļauj lietotāja lomu (Admin vai User). Pēc tam atgriež tokenu un lietotāja vārdu klientam. Ja dati nav pareizi, atgriež Unauthorized statusu ar ziņojumu.
/// </summary>
/// <param name="model"></param>
/// <returns></returns>
        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginModel model)
        {
            // Meklējam lietotāju, ignorējot lielos/mazos burtus e-pastā
            var user = _context.Users.FirstOrDefault(u => u.Email.ToLower() == model.Email.ToLower());

            // Pārbaudām paroli (un pieliekam rezerves variantu adminam)
            bool isValidUser = (user != null && user.PasswordHash == model.Password);
            bool isAdmin = (model.Email.ToLower() == "admin@lab.lv" && model.Password == "Parole123");

            if (isValidUser || isAdmin)
            {
                // Ja tas bija admins bez ieraksta DB, uztaisām pagaidu vārdu
                var userName = user?.FullName ?? "Sistēmas Admins";
                var userEmail = user?.Email ?? model.Email;

                // 1. Izveidojam pamata sarakstu ar datiem (Claims) par lietotāju
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, userEmail)
                };

                // 2. ŠEIT IR MAĢIJA: Pārbaudām, vai šis ir admins, un iedodam attiecīgo lomu
                if (userEmail.ToLower() == "admin@lab.lv")
                {
                    claims.Add(new Claim(ClaimTypes.Role, "Admin"));
                }
                else
                {
                    claims.Add(new Claim(ClaimTypes.Role, "User"));
                }

                var tokenHandler = new JwtSecurityTokenHandler();
                var jwtKey = _config["Jwt:Key"] ?? "ManaSuperSlepenaAtslegaKuraIrLotiGara123!";
                var key = Encoding.ASCII.GetBytes(jwtKey);
                
                var tokenDescriptor = new SecurityTokenDescriptor
                {
                    Subject = new ClaimsIdentity(claims), // Ieliekam mūsu sarakstu ar lomām šeit
                    Expires = DateTime.UtcNow.AddHours(1),
                    SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
                };
                
                var token = tokenHandler.CreateToken(tokenDescriptor);
                return Ok(new { Token = tokenHandler.WriteToken(token), User = userName });
            }

            return Unauthorized("Nepareizs e-pasts vai parole!");
        }
    }

    public class LoginModel {
        public string Email { get; set; } = "";
        public string Password { get; set; } = "";
    }
}