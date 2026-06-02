using Shared.Enums;

namespace Shared.Contracts.Events.Telemetry
{
    public class TelemetryReceivedEvent
    {
        public int DeviceId { get; set; }
        public string DeviceName { get; set; } = default!;
        public DeviceTypeEnum Type { get; set; }
        public DeviceUnitEnum Unit { get; set; }
        public float Value { get; set; }
    }
}