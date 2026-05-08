// Attach this to the Ripjaws ability prefab; it lunges forward and bites at close range.
using System.Collections;
using TransformationPrototype.Combat;
using UnityEngine;

namespace TransformationPrototype.Abilities
{
    public class BiteLungeAbility : AbilityBase
    {
        public float LungeDistance = 0.75f;
        public float LungeDuration = 0.12f;
        public float BiteRadius = 0.5f;
        public float Damage = 70f;
        public string DamageTag = "Ripjaws";

        private bool _lunging;
        private readonly Collider[] _hits = new Collider[16];

        private void Update()
        {
            if (Gestures == null || _lunging || (!Gestures.WasPinchReleased && !Gestures.WasDesktopAbilityPressed))
            {
                return;
            }

            if (SpendAndStartCooldown())
            {
                StartCoroutine(LungeRoutine());
            }
        }

        private IEnumerator LungeRoutine()
        {
            _lunging = true;
            Vector3 forward = CameraTransform != null ? CameraTransform.forward : transform.forward;
            forward.y = 0f;
            forward = forward.sqrMagnitude > 0.01f ? forward.normalized : transform.forward;

            CharacterController controller = PlayerRoot != null ? PlayerRoot.GetComponent<CharacterController>() : null;
            float elapsed = 0f;
            while (elapsed < LungeDuration)
            {
                Vector3 delta = forward * (LungeDistance / LungeDuration) * Time.deltaTime;
                if (controller != null)
                {
                    controller.Move(delta);
                }
                else if (PlayerRoot != null)
                {
                    PlayerRoot.position += delta;
                }

                elapsed += Time.deltaTime;
                yield return null;
            }

            Bite(forward);
            _lunging = false;
        }

        private void Bite(Vector3 forward)
        {
            Vector3 center = PlayerRoot != null
                ? PlayerRoot.position + Vector3.up * 0.9f + forward * 0.7f
                : transform.position + forward * 0.7f;

            int count = Physics.OverlapSphereNonAlloc(center, BiteRadius, _hits, ~0, QueryTriggerInteraction.Collide);
            for (int i = 0; i < count; i++)
            {
                Damageable damageable = _hits[i].GetComponentInParent<Damageable>();
                if (damageable != null)
                {
                    damageable.TakeDamage(Damage, center, -forward, DamageTag);
                    return;
                }
            }
        }
    }
}
