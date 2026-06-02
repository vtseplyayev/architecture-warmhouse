using Shared.Enums;

namespace Shared.Contracts.DTO
{
    public class ModuleDto
    {
        public int Id { get; set; }
        public required string Name { get; set; } = default!;
        public string Description { get; set; } = string.Empty;
        public string SerialNumber { get; set; } = string.Empty;
        public DeviceStatusEnum Status { get; set; } = DeviceStatusEnum.Inactive;
        public List<DeviceDto> Devices { get; set; } = new List<DeviceDto>();
    }
}
