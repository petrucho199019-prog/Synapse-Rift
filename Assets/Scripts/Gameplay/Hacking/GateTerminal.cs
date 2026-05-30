using UnityEngine;

namespace SynapseRift.Gameplay.Hacking
{
    public class GateTerminal : HackingTerminal
    {
        [SerializeField] private GameObject gateObject;

        protected override void OnHackCompleted()
        {
            Debug.Log("Gate Terminal Hacked: Closing Gate.");
            if (gateObject != null) gateObject.SetActive(true);
        }

        protected override void OnTerminalReset()
        {
            Debug.Log("Gate Terminal Reset: Opening Gate.");
            if (gateObject != null) gateObject.SetActive(false);
        }
    }
}
