// Attach this to the generated PlayerRoot or your XR Origin; it drives energy costs, drain, and HUD bindings.
using System;
using UnityEngine;
using UnityEngine.UI;

namespace TransformationPrototype.UI
{
    public class EnergyPool : MonoBehaviour
    {
        [Header("Energy")]
        public float MaxEnergy = 100f;
        public float StartingEnergy = 100f;
        public float RechargePerSecond = 18f;
        public bool RechargeEnabled = true;

        [Header("Optional UI Bindings")]
        public Slider EnergySlider;
        public Image EnergyFillImage;
        public Text EnergyText;
        public Transform WorldBarFill;
        public Color FullColor = new Color(0.1f, 0.9f, 0.85f);
        public Color EmptyColor = new Color(1f, 0.25f, 0.1f);

        public event Action<float, float> EnergyChanged;

        public float CurrentEnergy { get; private set; }
        public float Normalized => MaxEnergy <= 0f ? 0f : Mathf.Clamp01(CurrentEnergy / MaxEnergy);
        public bool IsEmpty => CurrentEnergy <= 0.001f;

        private Vector3 _initialWorldBarScale = Vector3.one;

        private void Awake()
        {
            MaxEnergy = Mathf.Max(1f, MaxEnergy);
            CurrentEnergy = Mathf.Clamp(StartingEnergy, 0f, MaxEnergy);

            if (WorldBarFill != null)
            {
                _initialWorldBarScale = WorldBarFill.localScale;
            }

            RefreshUi();
        }

        private void Update()
        {
            if (RechargeEnabled && CurrentEnergy < MaxEnergy)
            {
                Restore(RechargePerSecond * Time.deltaTime);
            }
        }

        public bool TrySpend(float amount)
        {
            amount = Mathf.Max(0f, amount);
            if (CurrentEnergy < amount)
            {
                return false;
            }

            SetEnergy(CurrentEnergy - amount);
            return true;
        }

        public void Drain(float amount)
        {
            SetEnergy(CurrentEnergy - Mathf.Max(0f, amount));
        }

        public void Restore(float amount)
        {
            SetEnergy(CurrentEnergy + Mathf.Max(0f, amount));
        }

        public void Refill()
        {
            SetEnergy(MaxEnergy);
        }

        private void SetEnergy(float value)
        {
            float next = Mathf.Clamp(value, 0f, MaxEnergy);
            if (Mathf.Approximately(next, CurrentEnergy))
            {
                return;
            }

            CurrentEnergy = next;
            RefreshUi();
            EnergyChanged?.Invoke(CurrentEnergy, MaxEnergy);
        }

        private void RefreshUi()
        {
            float normalized = Normalized;
            Color color = Color.Lerp(EmptyColor, FullColor, normalized);

            if (EnergySlider != null)
            {
                EnergySlider.minValue = 0f;
                EnergySlider.maxValue = MaxEnergy;
                EnergySlider.value = CurrentEnergy;
            }

            if (EnergyFillImage != null)
            {
                EnergyFillImage.fillAmount = normalized;
                EnergyFillImage.color = color;
            }

            if (EnergyText != null)
            {
                EnergyText.text = $"{Mathf.CeilToInt(CurrentEnergy)} / {Mathf.CeilToInt(MaxEnergy)}";
            }

            if (WorldBarFill != null)
            {
                WorldBarFill.localScale = new Vector3(
                    _initialWorldBarScale.x * normalized,
                    _initialWorldBarScale.y,
                    _initialWorldBarScale.z);

                Renderer renderer = WorldBarFill.GetComponent<Renderer>();
                if (renderer != null)
                {
                    renderer.sharedMaterial.color = color;
                }
            }
        }
    }
}
