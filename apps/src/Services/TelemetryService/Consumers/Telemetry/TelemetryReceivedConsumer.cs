using MassTransit;
using Shared.Contracts.Events.Alert;
using TelemetryService.Entities;
using TelemetryService.Context;
using Microsoft.EntityFrameworkCore;
using Shared.Contracts.Events.Telemetry;

namespace TelemetryService.Consumers.Telemetry
{
    public class TelemetryReceivedConsumer : IConsumer<TelemetryReceivedEvent>
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly ILogger<TelemetryReceivedConsumer> _logger;
        private readonly IPublishEndpoint _publishEndpoint;

        public TelemetryReceivedConsumer(ApplicationDbContext dbContext, IPublishEndpoint publishEndpoint, ILogger<TelemetryReceivedConsumer> logger)
        {
            _dbContext = dbContext;
            _publishEndpoint = publishEndpoint;
            _logger = logger;
        }

        public async Task Consume(ConsumeContext<TelemetryReceivedEvent> context)
        {
            // лучше всего закешировать устройства в памяти, чтобы не делать запрос к БД на каждое телеметрическое событие
            var telemetryDevice = await _dbContext.TelemetryDevices.FirstOrDefaultAsync(d => d.DeviceId == context.Message.DeviceId);

            if (telemetryDevice == null)
            {
                _logger.LogInformation("[TelemetryService] Received telemetry for unknown device with ID {DeviceId}", context.Message.DeviceId);
                return;
            }

            var telemetryReading = new TelemetryReading
            {
                DeviceId = context.Message.DeviceId,
                Value = context.Message.Value,
            };

            await _dbContext.TelemetryReadings.AddAsync(telemetryReading);
            await _dbContext.SaveChangesAsync();

            if (Math.Clamp(context.Message.Value, telemetryDevice.MinValue, telemetryDevice.MaxValue) != context.Message.Value)
            {
                _logger.LogInformation(
                    "[TelemetryService] Received telemetry value {Value} for device {DeviceId} is out of range ({MinValue}-{MaxValue})",
                    context.Message.Value,
                    context.Message.DeviceId,
                    telemetryDevice.MinValue,
                    telemetryDevice.MaxValue);

                // Публикуем событие выхода за пределы
                var outOfRangeEvent = new TelemetryOutOfRangeEvent
                {
                    DeviceId = context.Message.DeviceId,
                    Value = context.Message.Value,
                    MinValue = telemetryDevice.MinValue,
                    MaxValue = telemetryDevice.MaxValue
                };

                await _publishEndpoint.Publish(outOfRangeEvent);
            }

            _logger.LogInformation("[TelemetryService] Saved telemetry reading for device {DeviceId} with value {Value}", context.Message.DeviceId, context.Message.Value);
        }
    }
}
