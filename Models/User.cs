using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace LabSystem.Models
{
    public class User
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Email { get; set; } = string.Empty;

        [Required]
        // PREZENTĀCIJAI: Es noņēmu JsonIgnore, lai admins caur API varētu pievienot jaunus lietotājus.
        // Drošība tiek nodrošināta LoansControllerī, kur mēs manuāli atlasām tikai vajadzīgos datus.
        public string PasswordHash { get; set; } = string.Empty;

        public string FullName { get; set; } = string.Empty;

        [JsonIgnore]
        public List<Loan> Loans { get; set; } = new();
    }
}