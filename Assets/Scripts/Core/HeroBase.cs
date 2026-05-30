using UnityEngine;
using SynapseRift.Gameplay.Heroes;

namespace SynapseRift.Core
{
    public abstract class HeroBase : MonoBehaviour
    {
        [Header("Hero Info")]
        public string HeroName;
        public int Level = 1;
        public const int MaxLevel = 25;
        public bool IsOverlord => Level >= MaxLevel;

        [Header("Attributes")]
        public HeroAttributes Attributes;

        [Header("Progression")]
        public int SkillPoints = 0;
        public int TalentPoints = 0;

        public virtual void LevelUp()
        {
            if (Level < MaxLevel)
            {
                Level++;
                SkillPoints++;

                if (Level == 10 || Level == 15 || Level == 20 || Level == 25)
                {
                    TalentPoints++;
                }

                if (IsOverlord)
                {
                    OnOverlordReached();
                }

                OnLevelUp();
            }
        }

        protected virtual void OnLevelUp()
        {
            Debug.Log($"{HeroName} leveled up to {Level}!");
        }

        protected virtual void OnOverlordReached()
        {
            Debug.Log($"{HeroName} has reached OVERLORD status!");
            // Visual effects logic would go here
        }
    }
}
