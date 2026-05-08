// Attach this to the Upgrade ability prefab; it disables nearby machines/enemies for a short time.
using TransformationPrototype.Beta.Enemies;
using TransformationPrototype.Combat;
using UnityEngine;

namespace TransformationPrototype.Abilities
{
    public class HackPulseAbility : AbilityBase
    {
        public float Range = 2f;
        public float HackSeconds = 3f;
        public float TechDamage = 999f;
        public string DamageTag = "Upgrade";

        private readonly Collider[] _hits = new Collider[20];

        private void Update()
        {
            if (Gestures == null || (!Gestures.WasPinchReleased && !Gestures.WasDesktopAbilityPressed))
            {
                return;
            }

            if (!SpendAndStartCooldown())
            {
                return;
            }

            Vector3 center = CameraTransform != null
                ? CameraTransform.position + CameraTransform.forward * 0.75f
                : transform.position;

            int count = Physics.OverlapSphereNonAlloc(center, Range, _hits, ~0, QueryTriggerInteraction.Collide);
            for (int i = 0; i < count; i++)
            {
                EnemyController enemy = _hits[i].GetComponentInParent<EnemyController>();
                if (enemy != null)
                {
                    enemy.ApplyHack(HackSeconds);
                }

                Damageable damageable = _hits[i].GetComponentInParent<Damageable>();
                if (damageable != null)
                {
                    damageable.TakeDamage(TechDamage, center, Vector3.up, DamageTag);
                }
            }
        }
    }
}
