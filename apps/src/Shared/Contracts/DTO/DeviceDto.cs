using Shared.Enums;

namespace Shared.Contracts.DTO
{
    public class DeviceDto
    {
        public int Id { get; set; }
        public required string Name { get; set; } = default!;
        public string Description { get; set; } = string.Empty;
        public string SerialNumber { get; set; } = string.Empty;
        public string LocationAddress { get; set; } = string.Empty;
        public DeviceStatusEnum Status { get; set; } = DeviceStatusEnum.Inactive;
        public DeviceModeEnum Mode { get; set; }
        public DeviceTypeEnum Type { get; set; }
        public DeviceUnitEnum Unit { get; set; }
        public float MinValue { get; set; }
        public float MaxValue { get; set; }
    }
}
