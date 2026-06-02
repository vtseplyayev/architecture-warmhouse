using ApiGateway.Entities;
using Microsoft.EntityFrameworkCore;
using Shared.Entities;

namespace ApiGateway.Context
{
    public class ApplicationDbContext : BaseDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Building> Buildings { get; set; }
        public DbSet<Device> Devices { get; set; }
        public DbSet<Module> Modules { get; set; }
    }
}
