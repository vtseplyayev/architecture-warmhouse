using Shared.Entities;

namespace AlertService.Entities
{
    public class Alert : BaseEntity
    {
        public int DeviceId { get; set; }
        public float Value { get; set; }
        public float MinValue { get; set; }
        public float MaxValue { get; set; }
    }
}
