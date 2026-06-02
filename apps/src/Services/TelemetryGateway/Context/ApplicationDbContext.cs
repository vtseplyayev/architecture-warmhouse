using Microsoft.EntityFrameworkCore;
using TelemetryGateway.Entities;
using Shared.Entities;

namespace TelemetryGateway.Context
{
    public class ApplicationDbContext : BaseDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<GatewayDevice> GatewayDevices { get; set; }
    }
}
