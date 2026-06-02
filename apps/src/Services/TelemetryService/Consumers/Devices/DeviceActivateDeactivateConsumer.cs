using MassTransit;
using Microsoft.EntityFrameworkCore;
using Shared.Contracts.Events.Devices;
using TelemetryService.Context;

namespace TelemetryService.Consumers.Devices
{
    public class DeviceActivateDeactivateConsumer : IConsumer<DeviceActivateDeactivateEvent>
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly ILogger _logger;

        public DeviceActivateDeactivateConsumer(ApplicationDbContext dbContext, ILogger<DeviceCreatedConsumer> logger)
        {
            _dbContext = dbContext;
            _logger = logger;
        }

        public async Task Consume(ConsumeContext<DeviceActivateDeactivateEvent> context)
        {
            var device = await _dbContext.TelemetryDevices.FirstOrDefaultAsync(x => x.DeviceId == context.Message.DeviceId);
            if (device == null)
            {
                _logger.LogWarning($"[TelemetryService] Device not found: ID={context.Message.DeviceId}");
                return;
            }
            device.ChangeStatus(context.Message.Status);

            _dbContext.TelemetryDevices.Update(device);
            await _dbContext.SaveChangesAsync();

            _logger.LogInformation($"[TelemetryService] Device status updated: ID={context.Message.DeviceId} Status={context.Message.Status}");
        }
    }
}
