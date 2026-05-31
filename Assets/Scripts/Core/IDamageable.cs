using UnityEngine;

namespace SynapseRift.Core
{
    public interface IDamageable
    {
        void TakeDamage(float amount, GameObject attacker);
        void Die();
        bool IsDead { get; }
        GameObject GameObject { get; }
    }
}
