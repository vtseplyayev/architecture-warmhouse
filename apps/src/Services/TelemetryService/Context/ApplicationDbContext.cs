using Microsoft.EntityFrameworkCore;
using TelemetryService.Entities;
using Shared.Entities;

namespace TelemetryService.Context
{
    public class ApplicationDbContext : BaseDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<TelemetryDevice> TelemetryDevices { get; set; }
        public DbSet<TelemetryReading> TelemetryReadings { get; set; }
    }
}
