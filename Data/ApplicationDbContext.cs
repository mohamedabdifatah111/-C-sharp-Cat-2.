using Microsoft.EntityFrameworkCore; // Crucial for DbContext 
using StudentApplication.Models;      // Crucial to see the Student class 

namespace StudentApplication.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Student> Students { get; set; } // This is your table [cite: 271]
    }
}