using UnityEngine;
using System;

namespace SynapseRift.Core
{
    public class HealthSystem : MonoBehaviour, IDamageable
    {
        [Header("Health Stats")]
        [SerializeField] private float maxHealth = 100f;
        [SerializeField] private float currentHealth;
        [SerializeField] private float armor = 0f;

        public bool IsDead { get; private set; }
        public GameObject GameObject => gameObject;

        public event Action<float> OnHealthChanged;
        public event Action<GameObject> OnDeath;

        private void Awake()
        {
            currentHealth = maxHealth;
        }

        public void TakeDamage(float amount, GameObject attacker)
        {
            if (IsDead) return;

            // Simple armor calculation
            float damageReduction = 100f / (100f + armor);
            float finalDamage = amount * damageReduction;

            currentHealth -= finalDamage;
            OnHealthChanged?.Invoke(currentHealth);

            if (currentHealth <= 0)
            {
                Die(attacker);
            }
        }

        public void Die() => Die(null);

        private void Die(GameObject attacker)
        {
            if (IsDead) return;
            IsDead = true;
            currentHealth = 0;
            OnDeath?.Invoke(attacker);

            Debug.Log($"{gameObject.name} died. Attacker: {(attacker != null ? attacker.name : "None")}");
        }

        public void SetMaxHealth(float value)
        {
            maxHealth = value;
            currentHealth = Mathf.Min(currentHealth, maxHealth);
        }

        public void SetArmor(float value)
        {
            armor = value;
        }
    }
}
