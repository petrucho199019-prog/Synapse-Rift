using UnityEngine;

namespace SynapseRift.Gameplay.Economy
{
    public class EconomyManager : MonoBehaviour
    {
        public static EconomyManager Instance { get; private set; }

        [Header("Player Gold")]
        public int ReliableGold;
        public int UnreliableGold;

        public int TotalGold => ReliableGold + UnreliableGold;

        private void Awake()
        {
            if (Instance == null) Instance = this;
            else Destroy(gameObject);
        }

        public void AddGold(int amount, bool isReliable = false)
        {
            if (isReliable) ReliableGold += amount;
            else UnreliableGold += amount;

            Debug.Log($"Added {amount} gold. Total: {TotalGold}");
        }

        public bool SpendGold(int amount)
        {
            if (TotalGold < amount) return false;

            // Spend unreliable gold first
            int fromUnreliable = Mathf.Min(UnreliableGold, amount);
            UnreliableGold -= fromUnreliable;

            int remaining = amount - fromUnreliable;
            ReliableGold -= remaining;

            return true;
        }

        public void OnPlayerDeath()
        {
            // Lose 20% of unreliable gold on death
            int lost = Mathf.RoundToInt(UnreliableGold * 0.2f);
            UnreliableGold -= lost;
            Debug.Log($"Player died and lost {lost} unreliable gold.");
        }
    }
}
