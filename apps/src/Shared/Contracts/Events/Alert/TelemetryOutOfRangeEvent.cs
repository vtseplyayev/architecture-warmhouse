namespace Shared.Contracts.Events.Alert
{
    public class TelemetryOutOfRangeEvent
    {
        public int DeviceId { get; set; }
        public float Value { get; set; }
        public float MinValue { get; set; }
        public float MaxValue { get; set; }
    }
}
