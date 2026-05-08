// Attach this to the Wildmutt ability prefab; it leaps, claws, and briefly highlights nearby targets.
using System.Collections;
using TransformationPrototype.Combat;
using UnityEngine;

namespace TransformationPrototype.Abilities
{
    public class LeapClawTrackAbility : AbilityBase
    {
        public float LeapDistance = 1f;
        public float LeapDuration = 0.16f;
        public float ClawRadius = 0.65f;
        public float TrackingRadius = 5f;
        public float TrackingSeconds = 2f;
        public float Damage = 45f;
        public string DamageTag = "Wildmutt";

        private bool _leaping;
        private readonly Collider[] _hits = new Collider[32];

        private void Update()
        {
            if (Gestures == null || _leaping || (!Gestures.WasPinchReleased && !Gestures.WasDesktopAbilityPressed))
            {
                return;
            }

            if (SpendAndStartCooldown())
            {
                StartCoroutine(LeapRoutine());
            }
        }

        private IEnumerator LeapRoutine()
        {
            _leaping = true;
            Vector3 forward = CameraTransform != null ? CameraTransform.forward : transform.forward;
            forward.y = 0f;
            forward = forward.sqrMagnitude > 0.01f ? forward.normalized : transform.forward;

            CharacterController controller = PlayerRoot != null ? PlayerRoot.GetComponent<CharacterController>() : null;
            float elapsed = 0f;
            while (elapsed < LeapDuration)
            {
                Vector3 delta = forward * (LeapDistance / LeapDuration) * Time.deltaTime;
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

            ClawAndTrack(forward);
            _leaping = false;
        }

        private void ClawAndTrack(Vector3 forward)
        {
            Vector3 center = PlayerRoot != null
                ? PlayerRoot.position + Vector3.up * 0.8f
                : transform.position;

            int count = Physics.OverlapSphereNonAlloc(center, TrackingRadius, _hits, ~0, QueryTriggerInteraction.Collide);
            for (int i = 0; i < count; i++)
            {
                Damageable damageable = _hits[i].GetComponentInParent<Damageable>();
                if (damageable == null)
                {
                    continue;
                }

                float distance = Vector3.Distance(center, damageable.transform.position);
                if (distance <= ClawRadius)
                {
                    damageable.TakeDamage(Damage, center, -forward, DamageTag);
                }

                StartCoroutine(HighlightRoutine(damageable));
            }
        }

        private IEnumerator HighlightRoutine(Damageable damageable)
        {
            Renderer[] renderers = damageable != null ? damageable.GetComponentsInChildren<Renderer>() : null;
            if (renderers == null)
            {
                yield break;
            }

            for (int i = 0; i < renderers.Length; i++)
            {
                if (renderers[i] != null)
                {
                    renderers[i].sharedMaterial.color = Color.yellow;
                }
            }

            yield return new WaitForSeconds(TrackingSeconds);
        }
    }
}
