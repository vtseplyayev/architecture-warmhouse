namespace Shared.Contracts
{
    public interface IHasDates
    {
        DateTime CreatedAt { get; }
        DateTime LastUpdated { get; }
        void OnCreate(DateTime now);
        void OnUpdate(DateTime now);
    }
}
