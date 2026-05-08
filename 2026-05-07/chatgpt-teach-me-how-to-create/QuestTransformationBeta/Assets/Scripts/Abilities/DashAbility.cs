// Attach this to the XLR8 ability prefab; it moves the single player root forward.
using System.Collections;
using UnityEngine;

namespace TransformationPrototype.Abilities
{
    public class DashAbility : AbilityBase
    {
        [Header("Dash")]
        public float DashDistance = 1.25f;
        public float DashDuration = 0.18f;
        public bool UsePinchRelease = true;

        private bool _isDashing;

        private void Update()
        {
            if (Gestures == null || _isDashing)
            {
                return;
            }

            bool vrActivated = UsePinchRelease ? Gestures.WasPinchReleased : Gestures.WasFistClosed;
            bool activated = vrActivated || Gestures.WasDesktopAbilityPressed;
            if (activated && SpendAndStartCooldown())
            {
                StartCoroutine(DashRoutine());
            }
        }

        private IEnumerator DashRoutine()
        {
            _isDashing = true;

            Vector3 forward = CameraTransform != null ? CameraTransform.forward : transform.forward;
            forward.y = 0f;
            forward = forward.sqrMagnitude > 0.01f ? forward.normalized : transform.forward;

            CharacterController controller = PlayerRoot != null
                ? PlayerRoot.GetComponent<CharacterController>()
                : null;

            float elapsed = 0f;
            while (elapsed < DashDuration)
            {
                float step = (DashDistance / DashDuration) * Time.deltaTime;
                Vector3 delta = forward * step;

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

            _isDashing = false;
        }
    }
}
