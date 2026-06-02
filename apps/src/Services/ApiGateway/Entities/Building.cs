using Shared.Entities;
using Shared.Enums;

namespace ApiGateway.Entities
{
    public class Building: BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public BuildingTypeEnum Type { get; set; }

        public ICollection<Module> Modules { get; set; } = new List<Module>();
        public ICollection<Device> Devices { get; set; } = new List<Device>();

        public void ChangeName(string newName)
        {
            Name = newName;
        }

        public void ChangeType(BuildingTypeEnum newType)
        {
            Type = newType;
        }

        public void AddModule(Module module)
        {
            Modules.Add(module);
        }

        public void RemoveModule(Module module)
        {
            Modules.Remove(module);
        }

        public void AddDevice(Device device)
        {
            Devices.Add(device);
        }

        public void RemoveDevice(Device device)
        {
            Devices.Remove(device);
        }
    }
}
