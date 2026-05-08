// Attach this to the generated Mission Manager object; it advances Signal Breaker from trial to victory.
using TransformationPrototype.Combat;
using TransformationPrototype.Forms;
using UnityEngine;

namespace TransformationPrototype.Beta.Mission
{
    public class MissionManager : MonoBehaviour
    {
        public enum MissionStage
        {
            Calibration,
            HeatblastTrial,
            WaitingForXlr8,
            Xlr8Trial,
            WaitingForFourArms,
            FourArmsTrial,
            FinalWave,
            Victory
        }

        [Header("References")]
        public TransformationManager TransformationManager;
        public BetaHud Hud;
        public WaveSpawner HeatblastWave;
        public WaveSpawner FinalWave;
        public Damageable FourArmsBarrier;
        public GameObject[] Xlr8Gates;
        public GameObject WinPortal;

        [Header("Forms")]
        public FormData HeatblastForm;
        public FormData Xlr8Form;
        public FormData FourArmsForm;

        public MissionStage Stage { get; private set; }

        private int _xlr8GatesRemaining;

        private void Start()
        {
            SetStage(MissionStage.Calibration);
            SetActiveArray(Xlr8Gates, false);

            if (WinPortal != null)
            {
                WinPortal.SetActive(false);
            }

            if (FourArmsBarrier != null)
            {
                FourArmsBarrier.gameObject.SetActive(false);
                FourArmsBarrier.Died += HandleFourArmsBarrierDestroyed;
            }

            if (HeatblastWave != null)
            {
                HeatblastWave.SequenceCompleted += HandleHeatblastTrialComplete;
                HeatblastWave.WaveChanged += HandleWaveChanged;
            }

            if (FinalWave != null)
            {
                FinalWave.SequenceCompleted += HandleFinalWaveComplete;
                FinalWave.WaveChanged += HandleWaveChanged;
            }
        }

        private void OnDestroy()
        {
            if (FourArmsBarrier != null)
            {
                FourArmsBarrier.Died -= HandleFourArmsBarrierDestroyed;
            }

            if (HeatblastWave != null)
            {
                HeatblastWave.SequenceCompleted -= HandleHeatblastTrialComplete;
                HeatblastWave.WaveChanged -= HandleWaveChanged;
            }

            if (FinalWave != null)
            {
                FinalWave.SequenceCompleted -= HandleFinalWaveComplete;
                FinalWave.WaveChanged -= HandleWaveChanged;
            }
        }

        private void Update()
        {
            FormData current = TransformationManager != null ? TransformationManager.CurrentForm : null;

            if (Stage == MissionStage.Calibration && current == HeatblastForm)
            {
                BeginHeatblastTrial();
            }
            else if (Stage == MissionStage.WaitingForXlr8 && current == Xlr8Form)
            {
                BeginXlr8Trial();
            }
            else if (Stage == MissionStage.WaitingForFourArms && current == FourArmsForm)
            {
                BeginFourArmsTrial();
            }
        }

        public void HandleObjectiveTrigger(ObjectiveTrigger trigger)
        {
            if (trigger == null)
            {
                return;
            }

            if (Stage == MissionStage.Xlr8Trial && trigger.TriggerId == "Xlr8Gate")
            {
                _xlr8GatesRemaining = Mathf.Max(0, _xlr8GatesRemaining - 1);

                if (_xlr8GatesRemaining <= 0)
                {
                    SetStage(MissionStage.WaitingForFourArms);
                }
                else if (Hud != null)
                {
                    Hud.SetObjective($"Dash through the remaining gates: {_xlr8GatesRemaining}");
                }
            }
        }

        private void BeginHeatblastTrial()
        {
            SetStage(MissionStage.HeatblastTrial);
            if (HeatblastWave != null)
            {
                HeatblastWave.Begin();
            }
        }

        private void HandleHeatblastTrialComplete()
        {
            SetStage(MissionStage.WaitingForXlr8);
        }

        private void BeginXlr8Trial()
        {
            _xlr8GatesRemaining = Xlr8Gates != null ? Xlr8Gates.Length : 0;
            SetStage(MissionStage.Xlr8Trial);
            SetActiveArray(Xlr8Gates, true);

            if (_xlr8GatesRemaining <= 0)
            {
                SetStage(MissionStage.WaitingForFourArms);
            }
        }

        private void BeginFourArmsTrial()
        {
            SetStage(MissionStage.FourArmsTrial);

            if (FourArmsBarrier != null)
            {
                FourArmsBarrier.ResetHealth();
                FourArmsBarrier.gameObject.SetActive(true);
            }
        }

        private void HandleFourArmsBarrierDestroyed(Damageable damageable)
        {
            if (Stage != MissionStage.FourArmsTrial)
            {
                return;
            }

            SetStage(MissionStage.FinalWave);
            if (FinalWave != null)
            {
                FinalWave.Begin();
            }
        }

        private void HandleFinalWaveComplete()
        {
            SetStage(MissionStage.Victory);
        }

        private void HandleWaveChanged(int waveNumber, int waveTotal)
        {
            if (Hud != null)
            {
                Hud.SetWave(waveNumber, waveTotal);
            }
        }

        private void SetStage(MissionStage stage)
        {
            Stage = stage;

            if (Hud == null)
            {
                return;
            }

            switch (stage)
            {
                case MissionStage.Calibration:
                    Hud.SetObjective("Open the Omnitrix-style menu, select Heatblast, then transform.");
                    Hud.SetWave(0, 0);
                    break;
                case MissionStage.HeatblastTrial:
                    Hud.SetObjective("Heatblast trial: press F to shoot fireballs at the drones.");
                    break;
                case MissionStage.WaitingForXlr8:
                    Hud.SetObjective("Open the Omnitrix-style menu and select XLR8.");
                    Hud.SetWave(0, 0);
                    break;
                case MissionStage.Xlr8Trial:
                    Hud.SetObjective($"Dash through the gates: {_xlr8GatesRemaining}");
                    break;
                case MissionStage.WaitingForFourArms:
                    Hud.SetObjective("Open the Omnitrix-style menu and select Four Arms.");
                    break;
                case MissionStage.FourArmsTrial:
                    Hud.SetObjective("Four Arms trial: press F to break the shield barrier.");
                    break;
                case MissionStage.FinalWave:
                    Hud.SetObjective("Final arena: use every form to break the signal wave.");
                    break;
                case MissionStage.Victory:
                    Hud.SetObjective("Enter the portal. Beta complete.");
                    Hud.SetWave(0, 0);
                    Hud.ShowVictory();
                    if (WinPortal != null)
                    {
                        WinPortal.SetActive(true);
                    }
                    break;
            }
        }

        private static void SetActiveArray(GameObject[] objects, bool active)
        {
            if (objects == null)
            {
                return;
            }

            for (int i = 0; i < objects.Length; i++)
            {
                if (objects[i] != null)
                {
                    objects[i].SetActive(active);
                }
            }
        }
    }
}
