using Shared.Contracts.DTO;

namespace Shared.Contracts.Responses.Telemetry
{
    public class GetTelemetryDeviceLatestReadingResponse
    {
        public TelemetryReadingDto? Reading { get; set; }
    }
}
