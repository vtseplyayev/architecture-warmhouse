using Shared.Enums;

namespace Shared.Contracts.DTO
{
    public class TelemetryDto
    {
        public int DeviceId { get; set; }
        public string Name { get; set; } = default!;
        // IP etc
        public string LocationAddress { get; set; } = string.Empty;
        public DeviceTypeEnum Type { get; set; }
        public DeviceUnitEnum Unit { get; set; }
        public DeviceStatusEnum Status { get; set; }
        public float Value { get; set; }
        public float MinValue { get; set; }
        public float MaxValue { get; set; }
    }
}
