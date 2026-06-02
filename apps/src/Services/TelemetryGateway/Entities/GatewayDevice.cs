using Microsoft.EntityFrameworkCore.Query.Internal;
using Shared.Entities;
using Shared.Enums;

namespace TelemetryGateway.Entities
{
    public class GatewayDevice: BaseEntity
    {
        public int DeviceId { get; set; }
        public string Name { get; set; } = default!;
        // IP etc
        public string LocationAddress { get; set; } = string.Empty;
        public DeviceTypeEnum Type { get; set; }
        public DeviceUnitEnum Unit { get; set; }
        public DeviceStatusEnum Status { get; set; }

        public void ChangeName(string newName)
        {
            Name = newName;
        }

        public void ChangeLocationAddress(string newLocationAddress)
        {
            LocationAddress = newLocationAddress;
        }

        public void ChangeType(DeviceTypeEnum newType)
        {
            Type = newType;
        }

        public void ChangeUnit(DeviceUnitEnum newUnit)
        {
            Unit = newUnit;
        }

        public void ChangeStatus(DeviceStatusEnum newStatus)
        {
            Status = newStatus;
        }
    }
}
