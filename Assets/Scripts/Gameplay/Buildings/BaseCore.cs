using UnityEngine;
using SynapseRift.Core;

namespace SynapseRift.Gameplay.Buildings
{
    public class BaseCore : MonoBehaviour
    {
        private HealthSystem healthSystem;

        private void Start()
        {
            healthSystem = GetComponent<HealthSystem>();
            if (healthSystem != null)
            {
                healthSystem.OnDeath += HandleGameOver;
            }
        }

        private void HandleGameOver(GameObject attacker)
        {
            Debug.Log($"GAME OVER! Base {gameObject.name} was destroyed by {attacker?.name}");
            // Trigger game end sequence, UI, etc.
        }
    }
}
