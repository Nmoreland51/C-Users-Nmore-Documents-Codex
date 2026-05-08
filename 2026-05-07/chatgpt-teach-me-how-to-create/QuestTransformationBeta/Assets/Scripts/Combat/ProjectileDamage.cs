// Attach this to player projectile prefabs; it applies tagged damage on collision or trigger hit.
using UnityEngine;

namespace TransformationPrototype.Combat
{
    [RequireComponent(typeof(Collider))]
    public class ProjectileDamage : MonoBehaviour
    {
        public float Damage = 25f;
        public string DamageTag = "Heatblast";
        public float LifetimeSeconds = 4f;
        public GameObject ImpactVfxPrefab;
        public bool DestroyOnAnyCollision = true;
        public float SplashRadius;
        public float BurnDamagePerSecond;
        public float BurnSeconds;
        public float SlowMultiplier = 1f;
        public float SlowSeconds;
        public int PierceCount;

        private bool _hasHit;
        private int _hits;

        private void Start()
        {
            Destroy(gameObject, LifetimeSeconds);
        }

        private void OnCollisionEnter(Collision collision)
        {
            ContactPoint contact = collision.contactCount > 0
                ? collision.GetContact(0)
                : new ContactPoint();

            HandleHit(
                collision.collider,
                contact.point == Vector3.zero ? transform.position : contact.point,
                contact.normal == Vector3.zero ? -transform.forward : contact.normal);
        }

        private void OnTriggerEnter(Collider other)
        {
            HandleHit(other, transform.position, -transform.forward);
        }

        private void HandleHit(Collider other, Vector3 point, Vector3 normal)
        {
            if (_hasHit)
            {
                return;
            }

            Damageable damageable = other.GetComponentInParent<Damageable>();
            if (damageable != null)
            {
                damageable.TakeDamage(Damage, point, normal, DamageTag);
                ApplyStatus(damageable);
            }

            if (SplashRadius > 0f)
            {
                ApplySplash(point, normal, damageable);
            }

            if (ImpactVfxPrefab != null)
            {
                Instantiate(ImpactVfxPrefab, point, Quaternion.LookRotation(normal));
            }

            _hits++;
            bool shouldDestroy = DestroyOnAnyCollision || damageable != null;
            if (PierceCount > 0 && damageable != null && _hits <= PierceCount)
            {
                shouldDestroy = false;
            }

            if (shouldDestroy)
            {
                _hasHit = true;
                Destroy(gameObject);
            }
        }

        private void ApplySplash(Vector3 point, Vector3 normal, Damageable directTarget)
        {
            Collider[] hits = Physics.OverlapSphere(point, SplashRadius, ~0, QueryTriggerInteraction.Collide);
            for (int i = 0; i < hits.Length; i++)
            {
                Damageable splashTarget = hits[i].GetComponentInParent<Damageable>();
                if (splashTarget == null || splashTarget == directTarget)
                {
                    continue;
                }

                splashTarget.TakeDamage(Damage, point, normal, DamageTag);
                ApplyStatus(splashTarget);
            }
        }

        private void ApplyStatus(Damageable damageable)
        {
            if (BurnDamagePerSecond > 0f && BurnSeconds > 0f)
            {
                damageable.ApplyDamageOverTime(BurnDamagePerSecond, BurnSeconds, DamageTag);
            }

            if (SlowSeconds > 0f && SlowMultiplier < 0.99f)
            {
                TransformationPrototype.Beta.Enemies.EnemyController enemy =
                    damageable.GetComponent<TransformationPrototype.Beta.Enemies.EnemyController>();
                if (enemy != null)
                {
                    enemy.ApplySlow(SlowMultiplier, SlowSeconds);
                }
            }
        }
    }
}
