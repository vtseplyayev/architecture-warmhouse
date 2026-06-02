using Shared.Contracts.DTO;

namespace Shared.Contracts.Responses.Telemetry
{
    public class GetAllTelemetryDevicesResponse
    {
        public List<TelemetryDeviceDto> Devices { get; set; } = new();
    }
}
