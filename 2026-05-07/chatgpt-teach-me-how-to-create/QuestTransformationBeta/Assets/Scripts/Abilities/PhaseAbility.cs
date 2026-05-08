// Attach this to the Ghostfreak ability prefab; it reduces incoming damage while phased.
using System.Collections;
using TransformationPrototype.Beta.Desktop;
using UnityEngine;

namespace TransformationPrototype.Abilities
{
    public class PhaseAbility : AbilityBase
    {
        public float PhaseSeconds = 3f;
        [Range(0f, 1f)] public float DamageMultiplierWhilePhased = 0.15f;
        public Color PhaseTint = new Color(0.75f, 0.55f, 1f, 0.55f);

        private bool _phased;
        private PlayerDamageReceiver _damageReceiver;

        public override void Configure(
            TransformationPrototype.Input.HandGestureReader gestures,
            TransformationPrototype.UI.EnergyPool energy,
            Transform cameraTransform,
            Transform playerRoot)
        {
            base.Configure(gestures, energy, cameraTransform, playerRoot);
            _damageReceiver = playerRoot != null ? playerRoot.GetComponent<PlayerDamageReceiver>() : null;
        }

        private void Update()
        {
            if (Gestures == null || _phased || (!Gestures.WasPinchReleased && !Gestures.WasDesktopAbilityPressed))
            {
                return;
            }

            if (SpendAndStartCooldown())
            {
                StartCoroutine(PhaseRoutine());
            }
        }

        private IEnumerator PhaseRoutine()
        {
            _phased = true;
            float previousMultiplier = _damageReceiver != null ? _damageReceiver.DamageMultiplier : 1f;
            if (_damageReceiver != null)
            {
                _damageReceiver.DamageMultiplier = DamageMultiplierWhilePhased;
            }

            TintPlayer(PhaseTint);
            yield return new WaitForSeconds(PhaseSeconds);
            TintPlayer(Color.white);

            if (_damageReceiver != null)
            {
                _damageReceiver.DamageMultiplier = previousMultiplier;
            }

            _phased = false;
        }

        private void TintPlayer(Color color)
        {
            if (PlayerRoot == null)
            {
                return;
            }

            Renderer[] renderers = PlayerRoot.GetComponentsInChildren<Renderer>();
            for (int i = 0; i < renderers.Length; i++)
            {
                if (renderers[i] != null)
                {
                    renderers[i].sharedMaterial.color = color;
                }
            }
        }
    }
}
