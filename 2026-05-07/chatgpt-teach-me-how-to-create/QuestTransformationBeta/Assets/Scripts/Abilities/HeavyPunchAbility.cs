// Attach this to the Four Arms ability prefab; it damages nearby shield/barrier targets.
using TransformationPrototype.Combat;
using UnityEngine;

namespace TransformationPrototype.Abilities
{
    public class HeavyPunchAbility : AbilityBase
    {
        [Header("Punch")]
        public float PunchRadius = 0.18f;
        public float Damage = 35f;
        public string DamageTag = "Four Arms";
        public LayerMask DamageLayers = ~0;
        public float KnockbackDistance = 0.8f;

        private readonly Collider[] _hits = new Collider[12];

        private void Update()
        {
            if (Gestures == null || (!Gestures.WasFistClosed && !Gestures.WasDesktopAbilityPressed))
            {
                return;
            }

            if (!SpendAndStartCooldown())
            {
                return;
            }

            Vector3 center = transform.position;
            if (Gestures.TryGetRightIndexTipPose(out Pose indexPose))
            {
                center = indexPose.position;
            }
            else if (Gestures.TryGetRightPalmPose(out Pose palmPose))
            {
                center = palmPose.position;
            }

            int count = Physics.OverlapSphereNonAlloc(
                center,
                PunchRadius,
                _hits,
                DamageLayers,
                QueryTriggerInteraction.Collide);

            for (int i = 0; i < count; i++)
            {
                Damageable damageable = _hits[i].GetComponentInParent<Damageable>();
                if (damageable == null)
                {
                    continue;
                }

                Vector3 knockback = (_hits[i].transform.position - center);
                knockback.y = 0f;
                knockback = knockback.sqrMagnitude > 0.01f ? knockback.normalized : transform.forward;

                damageable.TakeDamage(Damage, center, Vector3.up, DamageTag);
                if (KnockbackDistance > 0f)
                {
                    damageable.transform.position += knockback * KnockbackDistance;
                }
            }
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, PunchRadius);
        }
    }
}
