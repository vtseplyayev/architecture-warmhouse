using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.Contracts.Events.Devices
{
    public class DeviceDeletedEvent
    {
        public int DeviceId { get; set; }
    }
}
