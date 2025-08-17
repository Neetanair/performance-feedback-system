using Microsoft.EntityFrameworkCore;
using PerformanceFeedbackSystem.Models;

namespace PerformanceFeedbackSystem.Data
{

    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        public DbSet<Employee> Employees { get; set; }
        public DbSet<Feedback> Feedbacks { get; set; }
    }
}

