namespace Shared.Contracts.DTO
{
    public class AlertDto
    {
        public int Id { get; set; }
        public int DeviceId { get; set; }
        public float Value { get; set; }
        public float MinValue { get; set; }
        public float MaxValue { get; set; }
    }
}