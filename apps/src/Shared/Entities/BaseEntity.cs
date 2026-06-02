using Shared.Contracts;

namespace Shared.Entities
{
    public class BaseEntity : IHasDates
    {
        public int Id { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public DateTime LastUpdated { get; private set; }

        public void OnCreate(DateTime now)
        {
            CreatedAt = now;
        }

        public void OnUpdate(DateTime now)
        {
            LastUpdated = now;
        }
    }
}
