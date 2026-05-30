using UnityEngine;
using SynapseRift.Core;

namespace SynapseRift.Gameplay.Heroes
{
    public class ZeroHero : HeroBase
    {
        [Header("Zero Specifics")]
        public float BonusRange = 0f;
        public bool HasPiercingDamage = false;
        public bool HasDigitalClone = false;
        public bool CritsSlow = false;
        public bool IgnoreArmor = false;
        public bool HasOrbitalStrike = false;
        public bool HasStationaryInvisibility = false;

        private void Awake()
        {
            HeroName = "Zero";
            Attributes = new HeroAttributes(10, 5, 15); // Sync focused
        }

        public void Ability1_Railgun(Vector3 direction)
        {
            Debug.Log($"Zero: Firing Railgun in direction {direction}");
            // Implementation of directional beam
        }

        public void Ability2_Dash(Vector3 targetPosition)
        {
            Debug.Log($"Zero: Dashing to {targetPosition}");
            // Implementation of dash
            if (HasDigitalClone)
            {
                SpawnDigitalClone();
            }
        }

        private void SpawnDigitalClone()
        {
            Debug.Log("Zero: Spawning digital clone decoy.");
        }

        public void ChooseTalent(int level, int choice)
        {
            if (TalentPoints <= 0) return;

            switch (level)
            {
                case 10:
                    if (choice == 1) BonusRange += 200f;
                    else HasPiercingDamage = true;
                    break;
                case 15:
                    if (choice == 1) /* Apply CDR */;
                    else HasDigitalClone = true;
                    break;
                case 20:
                    if (choice == 1) CritsSlow = true;
                    else IgnoreArmor = true;
                    break;
                case 25:
                    if (choice == 1) HasOrbitalStrike = true;
                    else HasStationaryInvisibility = true;
                    break;
            }
            TalentPoints--;
        }
    }
}
