using Shared.Enums;

namespace Shared.Contracts.Events.Telemetry
{
    public class TelemetrySimulationReceivedEvent
    {
        public int DeviceId { get; set; }
        public string DeviceName { get; set; } = default!;
        public DeviceTypeEnum Type { get; set; }
        public DeviceUnitEnum Unit { get; set; }
        public float Value { get; set; }
        public float MinValue { get; set; }
        public float MaxValue { get; set; }
    }
}