namespace Shared.Contracts.DTO 
{
    public class TelemetryDeviceDto
    {
        public int DeviceId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string DeviceAddress { get; set; } = string.Empty;
        public int Unit { get; set; }
        public int Status { get; set; }
        public float MinValue { get; set; }
        public float MaxValue { get; set; }
    }
}