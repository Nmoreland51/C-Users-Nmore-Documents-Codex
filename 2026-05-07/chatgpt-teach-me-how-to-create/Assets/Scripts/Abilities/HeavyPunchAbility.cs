using TransformationPrototype.Combat;
using UnityEngine;

namespace TransformationPrototype.Abilities
{
    public class HeavyPunchAbility : AbilityBase
    {
        [Header("Punch")]
        public float PunchRadius = 0.18f;
        public float Damage = 35f;
        public LayerMask DamageLayers = ~0;

        private readonly Collider[] _hits = new Collider[12];

        private void Update()
        {
            if (Gestures == null || !Gestures.WasFistClosed)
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

                damageable.TakeDamage(Damage, center, Vector3.up);
                break;
            }
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, PunchRadius);
        }
    }
}
