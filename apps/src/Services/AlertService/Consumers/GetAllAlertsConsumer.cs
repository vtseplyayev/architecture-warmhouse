using AlertService.Context;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using Shared.Contracts.DTO;
using Shared.Contracts.Requests.Alert;
using Shared.Contracts.Responses.Alert;

namespace AlertService.Consumers
{
    public class GetAllAlertsConsumer : IConsumer<GetAllAlertsRequest>
    {
        private readonly ApplicationDbContext _dbContext;
        public GetAllAlertsConsumer(ApplicationDbContext dbContext) => _dbContext = dbContext;
        public async Task Consume(ConsumeContext<GetAllAlertsRequest> context)
        {
            var alerts = await _dbContext.Alerts.Select(a => new AlertDto
            {
                Id = a.Id,
                DeviceId = a.DeviceId,
                Value = a.Value,
                MinValue = a.MinValue,
                MaxValue = a.MaxValue
            }).ToListAsync();
            await context.RespondAsync(new GetAllAlertsResponse { Alerts = alerts });
        }
    }
}
