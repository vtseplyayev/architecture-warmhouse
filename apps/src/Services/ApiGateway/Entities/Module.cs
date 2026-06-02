using Shared.Entities;
using Shared.Enums;

namespace ApiGateway.Entities
{
    public class Module: BaseEntity
    {
        public required string Name { get; set; } = default!;
        public string Description { get; set; } = string.Empty;
        public string SerialNumber { get; set; } = string.Empty;
        public DeviceStatusEnum Status { get; set; }

        public Building? Building { get; set; }
        public ICollection<Device> Devices { get; set; } = new List<Device>();

        public void ChangeName(string newName)
        {
            Name = newName;
        }

        public void ChangeDescription(string newDescription)
        {
            Description = newDescription;
        }

        public void ChangeSerialNumber(string newSerialNumber)
        {
            SerialNumber = newSerialNumber;
        }

        public void ChangeStatus(DeviceStatusEnum status)
        {
            Status = status;
            foreach (var device in Devices)
            {
                device.ChangeStatus(status);
            }
        }

        public void AddDevice(Device device)
        {
            Devices.Add(device);
        }

        public void RemoveDevice(Device device)
        {
            Devices.Remove(device);
        }

        public void ClearDevices()
        {
            Devices.Clear();
        }
    }
}
