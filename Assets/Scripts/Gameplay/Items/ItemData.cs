using UnityEngine;
using System.Collections.Generic;

namespace SynapseRift.Gameplay.Items
{
    [CreateAssetMenu(fileName = "NewItem", menuName = "SynapseRift/Item")]
    public class ItemData : ScriptableObject
    {
        public string ItemName;
        public int Cost;

        [Header("Stats")]
        public int BonusProcessing;
        public int BonusIntegrity;
        public int BonusSync;

        [Header("Recipe")]
        public List<ItemData> Components;
        public bool IsRecipeOnly; // If true, requires components to be built
    }
}
