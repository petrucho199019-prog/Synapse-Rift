namespace SynapseRift.Gameplay.Hacking
{
    public interface IHackable
    {
        bool IsHacked { get; }
        bool IsInCooldown { get; }
        float HackingProgress { get; }
        void StartHacking();
        void StopHacking();
        void CompleteHack();
    }
}
