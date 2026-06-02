using Shared.Entities;
using Shared.Enums;

namespace ApiGateway.Entities
{
    public class Device: BaseEntity
    {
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

        public Module? Module { get; set; }
        public Building? Building { get; set; }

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

        public void ChangeLocationAddress(string newLocationAddress)
        {
            LocationAddress = newLocationAddress;
        }

        public void ChangeStatus(DeviceStatusEnum status)
        {
            Status = status;
        }

        public void ChangeMode(DeviceModeEnum newMode)
        {
            Mode = newMode;
        }

        public void ChangeType(DeviceTypeEnum newType)
        {
            Type = newType;
        }

        public void ChangeUnit(DeviceUnitEnum newUnit)
        {
            Unit = newUnit;
        }

        public void ChangeMinValue(float newMinValue)
        {
            MinValue = newMinValue;
        }
        public void ChangeMaxValue(float newMaxValue)
        {
            MaxValue = newMaxValue;
        }
    }
}
