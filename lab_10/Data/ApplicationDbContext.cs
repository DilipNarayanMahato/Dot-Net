// Data/ApplicationDbContext.cs
using lab_10.Models;
using Microsoft.EntityFrameworkCore;

namespace lab_10.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Student> Students { get; set; }
    }
}