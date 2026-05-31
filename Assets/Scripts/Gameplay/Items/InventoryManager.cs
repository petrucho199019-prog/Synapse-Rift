using UnityEngine;
using System.Collections.Generic;
using SynapseRift.Gameplay.Economy;

namespace SynapseRift.Gameplay.Items
{
    public class InventoryManager : MonoBehaviour
    {
        public List<ItemData> Items = new List<ItemData>();
        public int MaxSlots = 6;

        public bool AddItem(ItemData item)
        {
            if (Items.Count >= MaxSlots) return false;

            if (EconomyManager.Instance != null && EconomyManager.Instance.SpendGold(item.Cost))
            {
                Items.Add(item);
                ApplyItemStats(item);
                CheckForUpgrades();
                return true;
            }
            return false;
        }

        private void ApplyItemStats(ItemData item)
        {
            // Implementation would apply bonuses to the HeroAttributes component
            Debug.Log($"Applied stats from {item.ItemName}");
        }

        private void CheckForUpgrades()
        {
            // Logic to automatically combine items based on recipes
            Debug.Log("Checking for item upgrades...");
        }
    }
}
