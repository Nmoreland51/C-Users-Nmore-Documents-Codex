// Attach this to the Grey Matter ability prefab; it scans nearby tech and damageable barriers.
using TransformationPrototype.Combat;
using UnityEngine;

namespace TransformationPrototype.Abilities
{
    public class ScanPulseAbility : AbilityBase
    {
        public float Range = 2.2f;
        public float Damage = 999f;
        public string DamageTag = "Grey Matter";
        public Color PulseColor = new Color(0.55f, 1f, 0.45f);

        private readonly Collider[] _hits = new Collider[24];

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
                ? CameraTransform.position + CameraTransform.forward * 0.8f
                : transform.position;

            int count = Physics.OverlapSphereNonAlloc(center, Range, _hits, ~0, QueryTriggerInteraction.Collide);
            for (int i = 0; i < count; i++)
            {
                Damageable damageable = _hits[i].GetComponentInParent<Damageable>();
                if (damageable != null)
                {
                    damageable.TakeDamage(Damage, center, Vector3.up, DamageTag);
                }

                Renderer renderer = _hits[i].GetComponentInParent<Renderer>();
                if (renderer != null)
                {
                    renderer.sharedMaterial.color = PulseColor;
                }
            }
        }
    }
}
