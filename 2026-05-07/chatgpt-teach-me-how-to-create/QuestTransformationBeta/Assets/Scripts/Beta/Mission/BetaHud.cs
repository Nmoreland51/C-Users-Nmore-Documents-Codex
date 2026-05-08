// Attach this to the generated HUD Canvas; it displays objective, form, energy, wave, and victory text.
using TransformationPrototype.Forms;
using TransformationPrototype.UI;
using UnityEngine;
using UnityEngine.UI;

namespace TransformationPrototype.Beta.Mission
{
    public class BetaHud : MonoBehaviour
    {
        public Text TitleText;
        public Text ObjectiveText;
        public Text FormText;
        public Text EnergyText;
        public Text WaveText;
        public Text VictoryText;
        public EnergyPool Energy;
        public TransformationManager TransformationManager;
        public int TitleFontSize = 46;
        public int BodyFontSize = 32;
        public int ObjectiveFontSize = 34;
        public int VictoryFontSize = 56;

        private string _objective = "Open the Omnitrix-style transformation menu";
        private int _waveNumber;
        private int _waveTotal;

        private void OnEnable()
        {
            if (Energy != null)
            {
                Energy.EnergyChanged += HandleEnergyChanged;
            }

            if (TransformationManager != null)
            {
                TransformationManager.FormChanged += HandleFormChanged;
            }
        }

        private void OnDisable()
        {
            if (Energy != null)
            {
                Energy.EnergyChanged -= HandleEnergyChanged;
            }

            if (TransformationManager != null)
            {
                TransformationManager.FormChanged -= HandleFormChanged;
            }
        }

        private void Start()
        {
            if (TitleText != null)
            {
                TitleText.text = "Signal Breaker";
            }

            if (VictoryText != null)
            {
                VictoryText.gameObject.SetActive(false);
            }

            ApplyReadableTextSizes();
            Refresh();
        }

        private void Update()
        {
            Refresh();
        }

        public void SetObjective(string objective)
        {
            _objective = objective;
            Refresh();
        }

        public void SetWave(int waveNumber, int waveTotal)
        {
            _waveNumber = waveNumber;
            _waveTotal = waveTotal;
            Refresh();
        }

        public void ShowVictory()
        {
            if (VictoryText != null)
            {
                VictoryText.gameObject.SetActive(true);
                VictoryText.text = "Signal broken. Beta complete.";
            }
        }

        private void HandleEnergyChanged(float current, float max)
        {
            Refresh();
        }

        private void HandleFormChanged(FormData form)
        {
            Refresh();
        }

        private void Refresh()
        {
            if (ObjectiveText != null)
            {
                ObjectiveText.text = _objective;
            }

            if (FormText != null)
            {
                string formName = TransformationManager != null && TransformationManager.CurrentForm != null
                    ? TransformationManager.CurrentForm.FormName
                    : "Human";
                FormText.text = $"Form: {formName}";
            }

            if (EnergyText != null)
            {
                float current = Energy != null ? Energy.CurrentEnergy : 0f;
                float max = Energy != null ? Energy.MaxEnergy : 0f;
                if (TransformationManager != null && !TransformationManager.IsHuman)
                {
                    EnergyText.text = $"Timer: {FormatTime(TransformationManager.RemainingTransformationSeconds)} | Energy: {Mathf.CeilToInt(current)} / {Mathf.CeilToInt(max)}";
                }
                else
                {
                    EnergyText.text = $"Timer: Ready | Energy: {Mathf.CeilToInt(current)} / {Mathf.CeilToInt(max)}";
                }
            }

            if (WaveText != null)
            {
                WaveText.text = _waveTotal > 0 ? $"Wave: {_waveNumber} / {_waveTotal}" : "Wave: -";
            }
        }

        private void ApplyReadableTextSizes()
        {
            if (TitleText != null)
            {
                TitleText.fontSize = TitleFontSize;
            }

            if (ObjectiveText != null)
            {
                ObjectiveText.fontSize = ObjectiveFontSize;
            }

            if (FormText != null)
            {
                FormText.fontSize = BodyFontSize;
            }

            if (EnergyText != null)
            {
                EnergyText.fontSize = BodyFontSize;
            }

            if (WaveText != null)
            {
                WaveText.fontSize = BodyFontSize;
            }

            if (VictoryText != null)
            {
                VictoryText.fontSize = VictoryFontSize;
            }
        }

        private static string FormatTime(float seconds)
        {
            int totalSeconds = Mathf.CeilToInt(Mathf.Max(0f, seconds));
            int minutes = totalSeconds / 60;
            int remainder = totalSeconds % 60;
            return $"{minutes}:{remainder:00}";
        }
    }
}
