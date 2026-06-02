using MassTransit;
using Shared.Contracts.Events.Alert;
using Shared.Contracts.Events.Telemetry;
using TelemetryService.Context;
using TelemetryService.Entities;

namespace TelemetryService.Consumers.Telemetry
{
    public class TelemetrySimulationReceivedConsumer : IConsumer<TelemetrySimulationReceivedEvent>
    {
        private readonly IPublishEndpoint _publishEndpoint;
        private readonly ILogger<TelemetrySimulationReceivedConsumer> _logger;

        public TelemetrySimulationReceivedConsumer(IPublishEndpoint publishEndpoint, ILogger<TelemetrySimulationReceivedConsumer> logger)
        {
            _publishEndpoint = publishEndpoint;
            _logger = logger;
        }

        public async Task Consume(ConsumeContext<TelemetrySimulationReceivedEvent> context)
        {
            var message = context.Message;

            if (Math.Clamp(context.Message.Value, context.Message.MinValue, context.Message.MaxValue) != context.Message.Value)
            {
                _logger.LogWarning(
                    "[TelemetryService - Simulation] Received telemetry value {Value} for device {DeviceId} is out of range ({MinValue}-{MaxValue})",
                    message.Value,
                    message.DeviceId,
                    message.MinValue,
                    message.MaxValue);

                // Публикуем сообщение о том, что значение вышло за пределы допустимого диапазона
                var outOfRangeEvent = new TelemetryOutOfRangeEvent
                {
                    DeviceId = message.DeviceId,
                    Value = message.Value,
                    MinValue = message.MinValue,
                    MaxValue = message.MaxValue
                };

                await _publishEndpoint.Publish(outOfRangeEvent);
            }

            _logger.LogInformation($"[TelemetryService - Simulation] Telemetry received: ID={message.DeviceId} Device={message.DeviceName} Value={message.Value} Unit={message.Unit} Type={message.Type} MinValue={message.MinValue} MaxValue={message.MaxValue}");
        }
    }
}
