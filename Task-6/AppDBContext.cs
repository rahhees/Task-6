using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Reflection.Emit;
using Task_6.Models;

namespace Task_6
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Student> Students { get; set; }
        public DbSet<Course> Courses { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Optional: Seed some data
            modelBuilder.Entity<Course>().HasData(
                new Course { Id = 1, Name = "Computer Science", Teacher = "Dr. Smith" },
                new Course { Id = 2, Name = "Mathematics", Teacher = "Prof. John" }
            );
        }
    }
}
