using Microsoft.EntityFrameworkCore;
using _fitnesstrackerApp441.Models;

namespace _fitnesstrackerApp441.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<Activity> Activities { get; set; }
    }
}
