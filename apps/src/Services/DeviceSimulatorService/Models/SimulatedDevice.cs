using Shared.Enums;

namespace DeviceSimulatorService.Models
{
    public class SimulatedDevice
    {
        public int Id { get; set; }
        public string Name { get; set; } = default!;
        public DeviceTypeEnum Type { get; set; }
        public DeviceUnitEnum Unit { get; set; }
        public float Value { get; set; }
        public float MinValue { get; set; }
        public float MaxValue { get; set; }
    }
}
