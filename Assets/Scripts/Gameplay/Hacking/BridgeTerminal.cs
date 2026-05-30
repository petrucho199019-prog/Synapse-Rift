using UnityEngine;

namespace SynapseRift.Gameplay.Hacking
{
    public class BridgeTerminal : HackingTerminal
    {
        [SerializeField] private GameObject bridgeObject;

        protected override void OnHackCompleted()
        {
            Debug.Log("Bridge Terminal Hacked: Retracting Bridge.");
            if (bridgeObject != null) bridgeObject.SetActive(false);
        }

        protected override void OnTerminalReset()
        {
            Debug.Log("Bridge Terminal Reset: Extending Bridge.");
            if (bridgeObject != null) bridgeObject.SetActive(true);
        }
    }
}
