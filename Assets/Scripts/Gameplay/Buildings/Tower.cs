using UnityEngine;
using SynapseRift.Core;

namespace SynapseRift.Gameplay.Buildings
{
    public class Tower : MonoBehaviour
    {
        [Header("Tower Stats")]
        public float AttackRange = 10f;
        public float Damage = 50f;
        public float AttackInterval = 1.2f;
        public string EnemyTag = "Enemy";

        private float nextAttackTime;
        private HealthSystem healthSystem;

        private void Start()
        {
            healthSystem = GetComponent<HealthSystem>();
        }

        private void Update()
        {
            if (healthSystem != null && healthSystem.IsDead) return;

            if (Time.time >= nextAttackTime)
            {
                AttackTarget();
            }
        }

        private void AttackTarget()
        {
            Collider[] hitColliders = Physics.OverlapSphere(transform.position, AttackRange);
            GameObject bestTarget = null;
            float closestDistance = Mathf.Infinity;

            foreach (var hitCollider in hitColliders)
            {
                if (hitCollider.CompareTag(EnemyTag))
                {
                    IDamageable damageable = hitCollider.GetComponent<IDamageable>();
                    if (damageable != null && !damageable.IsDead)
                    {
                        float dist = Vector3.Distance(transform.position, hitCollider.transform.position);
                        if (dist < closestDistance)
                        {
                            closestDistance = dist;
                            bestTarget = hitCollider.gameObject;
                        }
                    }
                }
            }

            if (bestTarget != null)
            {
                IDamageable target = bestTarget.GetComponent<IDamageable>();
                target.TakeDamage(Damage, gameObject);
                nextAttackTime = Time.time + AttackInterval;
                Debug.Log($"Tower attacking {bestTarget.name}");
            }
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, AttackRange);
        }
    }
}
