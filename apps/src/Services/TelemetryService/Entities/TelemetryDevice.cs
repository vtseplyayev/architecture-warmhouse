using Shared.Entities;
using Shared.Enums;

namespace TelemetryService.Entities
{
    public class TelemetryDevice: BaseEntity
    {
        public int DeviceId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string DeviceAddress { get; set; } = string.Empty;
        public DeviceUnitEnum Unit { get; set; }
        public DeviceStatusEnum Status { get; set; }
        public float MinValue { get; set; }
        public float MaxValue { get; set; }
        public ICollection<TelemetryReading> Readings { get; set; } = new List<TelemetryReading>();

        public void ChangeName(string newName)
        {
            Name = newName;
        }

        public void ChangeAddress(string address)
        {
            DeviceAddress = address;
        }

        public void ChangeUnit(DeviceUnitEnum unit)
        {
            Unit = unit;
        }

        public void ChangeStatus(DeviceStatusEnum status)
        {
            Status = status;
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
