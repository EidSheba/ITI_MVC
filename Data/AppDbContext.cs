// AppDbContext.cs
using Microsoft.EntityFrameworkCore;
using ThirdTask.Models;

namespace ThirdTask.Data
{
    public class AppDbContext : DbContext
    {
        // Constructor - injects DbContextOptions
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        // Database tables
        public DbSet<Course> Courses { get; set; }
        public DbSet<Instructor> Instructors { get; set; }

        // t API configurations
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

           
        }
    }
}
