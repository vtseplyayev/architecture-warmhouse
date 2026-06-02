using AlertService.Context;
using AlertService.Entities;
using MassTransit;
using Microsoft.Extensions.Logging;
using Shared.Contracts.Events.Alert;

namespace AlertService.Consumers
{
    public class TelemetryOutOfRangeConsumer : IConsumer<TelemetryOutOfRangeEvent>
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly ILogger<TelemetryOutOfRangeConsumer> _logger;

        public TelemetryOutOfRangeConsumer(ApplicationDbContext dbContext, ILogger<TelemetryOutOfRangeConsumer> logger)
        {
            _dbContext = dbContext;
            _logger = logger;
        }

        public async Task Consume(ConsumeContext<TelemetryOutOfRangeEvent> context)
        {
            var message = context.Message;

            var alert = new Alert
            {
                DeviceId = message.DeviceId,
                Value = message.Value,
                MinValue = message.MinValue,
                MaxValue = message.MaxValue,
            };

            await _dbContext.Alerts.AddAsync(alert);
            await _dbContext.SaveChangesAsync();

            // - отправка email/SMS прочее

            _logger.LogWarning(
                "[AlertService] Device {DeviceId} reported out-of-range value {Value} (allowed {MinValue}-{MaxValue})",
                message.DeviceId,
                message.Value,
                message.MinValue,
                message.MaxValue);
        }
    }
}
