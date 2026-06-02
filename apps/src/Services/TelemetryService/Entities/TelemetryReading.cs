using Shared.Entities;

namespace TelemetryService.Entities
{
    //Показания устройств - температура, влажность, давление и т.д.
    public class TelemetryReading : BaseEntity
    {
        public int DeviceId { get; set; }
        public TelemetryDevice? Device { get; set; }
        public float Value { get; set; }
    }
}
