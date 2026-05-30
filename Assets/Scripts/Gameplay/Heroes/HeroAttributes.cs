using System;

namespace SynapseRift.Gameplay.Heroes
{
    [Serializable]
    public class HeroAttributes
    {
        public int Processing; // Spell power, Hacking speed
        public int Integrity;  // Max HP, CC resistance
        public int Sync;       // Attack speed, Crit, Move speed

        public HeroAttributes(int processing, int integrity, int sync)
        {
            Processing = processing;
            Integrity = integrity;
            Sync = sync;
        }
    }
}
