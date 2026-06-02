using MassTransit;
using Microsoft.EntityFrameworkCore;
using Shared.Contracts.Events.Devices;
using TelemetryGateway.Context;

namespace TelemetryGateway.Consumers.Devices
{
    public class DeviceActivateDeactivateConsumer : IConsumer<DeviceActivateDeactivateEvent>
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly ILogger<DeviceActivateDeactivateConsumer> _logger;

        public DeviceActivateDeactivateConsumer(ApplicationDbContext dbContext, ILogger<DeviceActivateDeactivateConsumer> logger)
        {
            _dbContext = dbContext;
            _logger = logger;
        }

        public async Task Consume(ConsumeContext<DeviceActivateDeactivateEvent> context)
        {
            var device = await _dbContext.GatewayDevices.FirstOrDefaultAsync(x => x.DeviceId == context.Message.DeviceId);
            if (device == null)
            {
                _logger.LogWarning($"[TelemetryGateway] Device not found: ID={context.Message.DeviceId}");
                return;
            }
            device.ChangeStatus(context.Message.Status);

            _dbContext.GatewayDevices.Update(device);
            await _dbContext.SaveChangesAsync();

            _logger.LogInformation($"[TelemetryGateway] Device status updated: ID={context.Message.DeviceId} Status={context.Message.Status}");
        }
    }
}
