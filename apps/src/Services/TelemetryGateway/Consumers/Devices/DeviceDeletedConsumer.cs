using MassTransit;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Shared.Contracts.Events.Devices;
using TelemetryGateway.Context;

namespace TelemetryGateway.Consumers.Devices
{
    public class DeviceDeletedConsumer: IConsumer<DeviceDeletedEvent>
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly ILogger<DeviceDeletedConsumer> _logger;
        public DeviceDeletedConsumer(ApplicationDbContext dbContext, ILogger<DeviceDeletedConsumer> logger)
        {
            _dbContext = dbContext;
            _logger = logger;
        }

        public async Task Consume(ConsumeContext<DeviceDeletedEvent> context)
        {
            var device = await _dbContext.GatewayDevices.FirstOrDefaultAsync(x => x.DeviceId == context.Message.DeviceId);
            if (device == null)
            {
                _logger.LogWarning($"[TelemetryGateway] Device not found: ID={context.Message.DeviceId}");
                return;
            }

            _dbContext.GatewayDevices.Remove(device);
            await _dbContext.SaveChangesAsync();

            _logger.LogInformation($"[TelemetryGateway] Device deleted: ID={context.Message.DeviceId}");
        }
    }
}
