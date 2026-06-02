using Shared.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.Contracts.Events.Devices
{
    public class DeviceCreatedEvent
    {
        public int DeviceId { get; set; }
        public string Name { get; set; } = default!;
        public string LocationAddress { get; set; } = string.Empty;
        public DeviceTypeEnum Type { get; set; }
        public DeviceUnitEnum Unit { get; set; }
        public DeviceStatusEnum Status { get; set; }
        public float MinValue { get; set; }
        public float MaxValue { get; set; }
    }
}
