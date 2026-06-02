using AlertService.Entities;
using Microsoft.EntityFrameworkCore;
using Shared.Entities;

namespace AlertService.Context
{
    public class ApplicationDbContext : BaseDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Alert> Alerts { get; set; }
    }
}
