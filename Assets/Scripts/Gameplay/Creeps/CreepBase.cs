using UnityEngine;
using SynapseRift.Core;
using SynapseRift.Gameplay.Economy;

namespace SynapseRift.Gameplay.Creeps
{
    public class CreepBase : MonoBehaviour
    {
        public enum Team { NeuroGen, SteelSyndicate, Neutral }

        [Header("Creep Settings")]
        public Team CreepTeam;
        public int GoldReward = 40;
        public int XPReward = 50;

        private HealthSystem healthSystem;

        private void Start()
        {
            healthSystem = GetComponent<HealthSystem>();
            if (healthSystem != null)
            {
                healthSystem.OnDeath += HandleDeath;
            }
        }

        private void HandleDeath(GameObject attacker)
        {
            if (attacker == null) return;

            // Check if attacker is on the same team (Deny)
            // Note: For simplicity, we assume player-controlled objects have a way to identify their team
            bool isDeny = CheckIfSameTeam(attacker);

            if (isDeny)
            {
                Debug.Log($"{gameObject.name} was DENIED by {attacker.name}!");
                // No gold for enemy, half XP for ally maybe?
            }
            else
            {
                Debug.Log($"{gameObject.name} LAST HIT by {attacker.name}!");
                if (EconomyManager.Instance != null)
                {
                    EconomyManager.Instance.AddGold(GoldReward);
                }
            }

            Destroy(gameObject, 0.5f);
        }

        private bool CheckIfSameTeam(GameObject attacker)
        {
            // Implementation would depend on how teams are assigned to players/units
            // Placeholder: Assume attacker tag matches team name
            return attacker.CompareTag(CreepTeam.ToString());
        }
    }
}
