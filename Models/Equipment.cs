using System.ComponentModel.DataAnnotations;

namespace LabSystem.Models
{
    public class Equipment
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        public bool IsAvailable { get; set; } = true;

        // Ārējā atslēga uz Kategoriju
        public int CategoryId { get; set; }
        public Category? Category { get; set; }
    }
}