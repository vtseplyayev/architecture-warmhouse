using Shared.Contracts.DTO;

namespace Shared.Contracts.Responses.Alert
{
    public class GetAllAlertsResponse
    {
        public List<AlertDto> Alerts { get; set; } = new();
    }
}
