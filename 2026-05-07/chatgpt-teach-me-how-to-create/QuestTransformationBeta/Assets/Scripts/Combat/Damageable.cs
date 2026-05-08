// Attach this to enemies, projectiles targets, and mission barriers that can take damage.
using System;
using System.Collections;
using UnityEngine;

namespace TransformationPrototype.Combat
{
    public class Damageable : MonoBehaviour
    {
        public float MaxHealth = 100f;
        public Renderer[] FlashRenderers;
        public Color HitFlashColor = Color.white;
        public float HitFlashSeconds = 0.08f;

        [Header("Damage Rules")]
        public string RequiredDamageTag;
        public bool AllowUntaggedDamage = true;

        public event Action<Damageable, float> Damaged;
        public event Action<Damageable, string> DamageBlocked;
        public event Action<Damageable> Died;

        public float CurrentHealth { get; private set; }
        public bool IsAlive => CurrentHealth > 0f;

        private Color[] _originalColors;
        private Coroutine _flashRoutine;
        private Coroutine _damageOverTimeRoutine;

        private void Awake()
        {
            CurrentHealth = Mathf.Max(1f, MaxHealth);
            CacheColors();
        }

        public void TakeDamage(float amount, Vector3 hitPoint, Vector3 hitNormal)
        {
            TakeDamage(amount, hitPoint, hitNormal, string.Empty);
        }

        public void TakeDamage(float amount, Vector3 hitPoint, Vector3 hitNormal, string damageTag)
        {
            if (!IsAlive)
            {
                return;
            }

            if (!CanReceiveDamage(damageTag))
            {
                DamageBlocked?.Invoke(this, damageTag);
                Flash();
                return;
            }

            amount = Mathf.Max(0f, amount);
            CurrentHealth = Mathf.Max(0f, CurrentHealth - amount);

            Damaged?.Invoke(this, amount);
            Flash();

            if (!IsAlive)
            {
                Died?.Invoke(this);
            }
        }

        public bool CanReceiveDamage(string damageTag)
        {
            if (string.IsNullOrWhiteSpace(RequiredDamageTag))
            {
                return true;
            }

            if (string.IsNullOrWhiteSpace(damageTag))
            {
                return AllowUntaggedDamage;
            }

            return string.Equals(RequiredDamageTag, damageTag, StringComparison.OrdinalIgnoreCase);
        }

        public void ResetHealth()
        {
            CurrentHealth = Mathf.Max(1f, MaxHealth);
            gameObject.SetActive(true);
            RestoreColors();
        }

        public void ApplyDamageOverTime(float damagePerSecond, float duration, string damageTag)
        {
            if (_damageOverTimeRoutine != null)
            {
                StopCoroutine(_damageOverTimeRoutine);
            }

            _damageOverTimeRoutine = StartCoroutine(DamageOverTimeRoutine(damagePerSecond, duration, damageTag));
        }

        private void CacheColors()
        {
            if (FlashRenderers == null || FlashRenderers.Length == 0)
            {
                FlashRenderers = GetComponentsInChildren<Renderer>();
            }

            _originalColors = new Color[FlashRenderers.Length];
            for (int i = 0; i < FlashRenderers.Length; i++)
            {
                _originalColors[i] = FlashRenderers[i] != null
                    ? FlashRenderers[i].sharedMaterial.color
                    : Color.white;
            }
        }

        private void Flash()
        {
            if (_flashRoutine != null)
            {
                StopCoroutine(_flashRoutine);
            }

            _flashRoutine = StartCoroutine(FlashRoutine());
        }

        private IEnumerator FlashRoutine()
        {
            SetRendererColor(HitFlashColor);
            yield return new WaitForSeconds(HitFlashSeconds);
            RestoreColors();
        }

        private IEnumerator DamageOverTimeRoutine(float damagePerSecond, float duration, string damageTag)
        {
            float elapsed = 0f;
            while (elapsed < duration && IsAlive)
            {
                float step = Mathf.Min(0.25f, duration - elapsed);
                TakeDamage(damagePerSecond * step, transform.position, Vector3.up, damageTag);
                elapsed += step;
                yield return new WaitForSeconds(step);
            }

            _damageOverTimeRoutine = null;
        }

        private void RestoreColors()
        {
            if (FlashRenderers == null || _originalColors == null)
            {
                return;
            }

            for (int i = 0; i < FlashRenderers.Length; i++)
            {
                if (FlashRenderers[i] != null && i < _originalColors.Length)
                {
                    FlashRenderers[i].sharedMaterial.color = _originalColors[i];
                }
            }
        }

        private void SetRendererColor(Color color)
        {
            if (FlashRenderers == null)
            {
                return;
            }

            for (int i = 0; i < FlashRenderers.Length; i++)
            {
                if (FlashRenderers[i] != null)
                {
                    FlashRenderers[i].sharedMaterial.color = color;
                }
            }
        }
    }
}
