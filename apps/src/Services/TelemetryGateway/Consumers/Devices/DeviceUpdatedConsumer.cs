using MassTransit;
using Microsoft.EntityFrameworkCore;
using Shared.Contracts.Events.Devices;
using TelemetryGateway.Context;

namespace TelemetryGateway.Consumers.Devices
{
    public class DeviceUpdatedConsumer: IConsumer<DeviceUpdatedEvent>
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly ILogger<DeviceUpdatedConsumer> _logger;
        public DeviceUpdatedConsumer(ApplicationDbContext dbContext, ILogger<DeviceUpdatedConsumer> logger)
        {
            _dbContext = dbContext;
            _logger = logger;
        }

        public async Task Consume(ConsumeContext<DeviceUpdatedEvent> context)
        {
            var device = await _dbContext.GatewayDevices.FirstOrDefaultAsync(x => x.DeviceId == context.Message.DeviceId);
            if (device == null)
            {
                _logger.LogWarning($"[TelemetryGateway] Device not found: ID={context.Message.DeviceId}");
                return;
            }
            device.ChangeName(context.Message.Name);
            device.ChangeUnit(context.Message.Unit);
            device.ChangeStatus(context.Message.Status);

            _dbContext.GatewayDevices.Update(device);
            await _dbContext.SaveChangesAsync();

            _logger.LogInformation($"[TelemetryGateway] Device updated: ID={context.Message.DeviceId} Name={context.Message.Name} Type={context.Message.Type} Unit={context.Message.Unit}");
        }
    }
}
