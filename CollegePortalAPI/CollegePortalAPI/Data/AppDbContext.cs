using Microsoft.EntityFrameworkCore;
using CollegePortalAPI.Models;

namespace CollegePortalAPI.Data
{
    // This class is the bridge between your code and the database
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        // These lines create the actual tables in the database
        public DbSet<Student> Students { get; set; }
        public DbSet<Attendance> Attendances { get; set; }
        public DbSet<Mark> Marks { get; set; }
    }
}