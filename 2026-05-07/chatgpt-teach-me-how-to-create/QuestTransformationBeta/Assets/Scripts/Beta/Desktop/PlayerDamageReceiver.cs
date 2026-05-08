using TransformationPrototype.Beta.Enemies;
using TransformationPrototype.UI;
using UnityEngine;

namespace TransformationPrototype.Beta.Desktop
{
    public class PlayerDamageReceiver : MonoBehaviour
    {
        public EnergyPool Energy;
        public float EnergyLossPerHit = 12f;
        public float InvulnerabilitySeconds = 0.4f;
        [Range(0f, 1f)] public float DamageMultiplier = 1f;

        private float _nextHitTime;

        private void Awake()
        {
            if (Energy == null)
            {
                Energy = GetComponent<EnergyPool>();
            }
        }

        public void TakeHit(float energyLoss)
        {
            if (Time.time < _nextHitTime)
            {
                return;
            }

            _nextHitTime = Time.time + InvulnerabilitySeconds;

            if (Energy != null)
            {
                Energy.Drain(Mathf.Max(0f, energyLoss * DamageMultiplier));
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            EnemyProjectile projectile = other.GetComponentInParent<EnemyProjectile>();
            if (projectile != null)
            {
                TakeHit(projectile.EnergyDamage);
            }
        }
    }
}
