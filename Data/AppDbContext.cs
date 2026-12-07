using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Course_Management_System.Models;

namespace Course_Management_System.Data
{
  
    /// Database context
    public class AppDbContext : IdentityDbContext<ApplicationUser>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        // Task items table
        public DbSet<TaskItem> TaskItems { get; set; }

        /// Seed initial data
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Seed sample task
            modelBuilder.Entity<TaskItem>().HasData(
                new TaskItem
                {
                    Id = 1,
                    Title = "Review project requirements",
                    Description = "Check the assignment requirements before the next meeting.",
                    CreatedByEmail = "admin@example.com",
                    AssignedToEmail = "student@example.com",
                    CreatedAtUtc = new DateTime(2026, 1, 1, 12, 0, 0, DateTimeKind.Utc),
                    DueDateUtc = new DateTime(2026, 12, 31, 12, 0, 0, DateTimeKind.Utc),
                    Priority = "High",
                    Status = "Pending"
                }
            );
        }
    }
}