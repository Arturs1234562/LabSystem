using System.ComponentModel.DataAnnotations;

namespace LabSystem.Models
{
    public class Loan
    {
        [Key]
        public int Id { get; set; }

        public int EquipmentId { get; set; }
        public Equipment? Equipment { get; set; }

        public int UserId { get; set; }
        public User? User { get; set; }

        public DateTime BorrowedAt { get; set; } = DateTime.Now;
    }
}