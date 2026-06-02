using MassTransit;
using Shared.Contracts.Events.Devices;
using TelemetryGateway.Context;
using TelemetryGateway.Entities;

namespace TelemetryGateway.Consumers.Devices
{
    public class DeviceCreatedConsumer : IConsumer<DeviceCreatedEvent>
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly ILogger<DeviceCreatedConsumer> _logger;
        public DeviceCreatedConsumer(ApplicationDbContext dbContext, ILogger<DeviceCreatedConsumer> logger)
        {
            _dbContext = dbContext;
            _logger = logger;
        }

        public async Task Consume(ConsumeContext<DeviceCreatedEvent> context)
        {
            var device = new GatewayDevice
            {
                DeviceId = context.Message.DeviceId,
                Name = context.Message.Name,
                LocationAddress = context.Message.LocationAddress,
                Unit = context.Message.Unit,
                Type = context.Message.Type
            };

            await _dbContext.GatewayDevices.AddAsync(device);
            await _dbContext.SaveChangesAsync();

            _logger.LogInformation($"[GatewayDevice] Device added: ID={context.Message.DeviceId} Name={context.Message.Name} Type={context.Message.Type} Unit={context.Message.Unit} LocationAddress={context.Message.LocationAddress}");
        }
    }
}
