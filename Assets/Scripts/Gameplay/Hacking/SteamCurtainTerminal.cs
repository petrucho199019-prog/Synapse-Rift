using UnityEngine;

namespace SynapseRift.Gameplay.Hacking
{
    public class SteamCurtainTerminal : HackingTerminal
    {
        [SerializeField] private ParticleSystem steamParticles;

        protected override void OnHackCompleted()
        {
            Debug.Log("Steam Curtain Terminal Hacked: Activating Steam.");
            if (steamParticles != null) steamParticles.Play();
        }

        protected override void OnTerminalReset()
        {
            Debug.Log("Steam Curtain Terminal Reset: Deactivating Steam.");
            if (steamParticles != null) steamParticles.Stop();
        }
    }
}
