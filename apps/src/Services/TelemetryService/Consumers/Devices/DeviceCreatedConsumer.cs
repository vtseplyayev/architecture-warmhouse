using MassTransit;
using Shared.Contracts.Events.Devices;
using TelemetryService.Entities;
using TelemetryService.Context;

namespace TelemetryService.Consumers.Devices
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
            var device = new TelemetryDevice
            {
                DeviceId = context.Message.DeviceId,
                Name = context.Message.Name,
                Unit = context.Message.Unit,
                Status = context.Message.Status,
                MinValue = context.Message.MinValue,
                MaxValue = context.Message.MaxValue,
            };

            await _dbContext.TelemetryDevices.AddAsync(device);
            await _dbContext.SaveChangesAsync();

            _logger.LogInformation($"[TelemetryService] Device added: ID={context.Message.DeviceId} Name={context.Message.Name} Type={context.Message.Type} Unit={context.Message.Unit}");
        }
    }
}
