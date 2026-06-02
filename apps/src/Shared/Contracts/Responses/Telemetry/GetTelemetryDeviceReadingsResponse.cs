using Shared.Contracts.DTO;

namespace Shared.Contracts.Responses.Telemetry
{
    public class GetTelemetryDeviceReadingsResponse
    {
        public List<TelemetryReadingDto> Readings { get; set; } = new();
    }
}
