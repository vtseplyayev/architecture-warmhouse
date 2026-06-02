using Shared.Enums;

namespace Shared.Contracts.DTO
{
    public class BuildingDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = default!;
        public BuildingTypeEnum Type { get; set; }
        public List<ModuleDto> Modules { get; set; } = new List<ModuleDto>();
        public List<DeviceDto> Devices { get; set; } = new List<DeviceDto>();
    }
}
