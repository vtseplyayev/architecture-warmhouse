using MassTransit;
using Microsoft.EntityFrameworkCore;
using Shared.Contracts.DTO;
using Shared.Contracts.Requests.Telemetry;
using Shared.Contracts.Responses.Telemetry;
using TelemetryService.Context;

namespace TelemetryService.Consumers.Telemetry
{
    public class GetAllTelemetryDevicesConsumer : IConsumer<GetAllTelemetryDevicesRequest>
    {
        private readonly ApplicationDbContext _dbContext;
        public GetAllTelemetryDevicesConsumer(ApplicationDbContext dbContext) => _dbContext = dbContext;
        public async Task Consume(ConsumeContext<GetAllTelemetryDevicesRequest> context)
        {
            var devices = await _dbContext.TelemetryDevices.Select(d => new TelemetryDeviceDto
            {
                DeviceId = d.DeviceId,
                Name = d.Name,
                DeviceAddress = d.DeviceAddress,
                Unit = (int)d.Unit,
                Status = (int)d.Status,
                MinValue = d.MinValue,
                MaxValue = d.MaxValue
            }).ToListAsync();
            await context.RespondAsync(new GetAllTelemetryDevicesResponse { Devices = devices });
        }
    }

    public class GetTelemetryDeviceReadingsConsumer : IConsumer<GetTelemetryDeviceReadingsRequest>
    {
        private readonly ApplicationDbContext _dbContext;
        public GetTelemetryDeviceReadingsConsumer(ApplicationDbContext dbContext) => _dbContext = dbContext;
        public async Task Consume(ConsumeContext<GetTelemetryDeviceReadingsRequest> context)
        {
            var readings = await _dbContext.TelemetryReadings
                .Where(r => r.DeviceId == context.Message.DeviceId)
                .Select(r => new TelemetryReadingDto
                {
                    DeviceId = r.DeviceId,
                    Value = r.Value
                }).ToListAsync();
            await context.RespondAsync(new GetTelemetryDeviceReadingsResponse { Readings = readings });
        }
    }

    public class GetTelemetryDeviceLatestReadingConsumer : IConsumer<GetTelemetryDeviceLatestReadingRequest>
    {
        private readonly ApplicationDbContext _dbContext;
        public GetTelemetryDeviceLatestReadingConsumer(ApplicationDbContext dbContext) => _dbContext = dbContext;
        public async Task Consume(ConsumeContext<GetTelemetryDeviceLatestReadingRequest> context)
        {
            var reading = await _dbContext.TelemetryReadings
                .Where(r => r.DeviceId == context.Message.DeviceId)
                .OrderByDescending(r => r.Id)
                .Select(r => new TelemetryReadingDto
                {
                    DeviceId = r.DeviceId,
                    Value = r.Value
                })
                .FirstOrDefaultAsync();
            await context.RespondAsync(new GetTelemetryDeviceLatestReadingResponse { Reading = reading });
        }
    }
}
