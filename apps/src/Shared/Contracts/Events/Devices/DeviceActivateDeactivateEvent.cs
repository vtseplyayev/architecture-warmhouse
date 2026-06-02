using Shared.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.Contracts.Events.Devices
{
    public class DeviceActivateDeactivateEvent
    {
        public int DeviceId { get; set; }
        public DeviceStatusEnum Status { get; set; }
    }
}
