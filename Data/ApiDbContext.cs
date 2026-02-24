using Microsoft.EntityFrameworkCore;
using LabSystem.Models;

namespace LabSystem.Data
{
    // Svarīgi: jābūt 'public'
    public class ApiDbContext : DbContext
    {
        public ApiDbContext(DbContextOptions<ApiDbContext> options) : base(options) { }

        public DbSet<Category> Categories { get; set; }
        public DbSet<Equipment> Equipments { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Loan> Loans { get; set; }
    }
}