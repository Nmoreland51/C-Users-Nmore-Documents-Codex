using TransformationPrototype.Input;
using TransformationPrototype.UI;
using UnityEngine;

namespace TransformationPrototype.Abilities
{
    public abstract class AbilityBase : MonoBehaviour
    {
        [Header("Ability Cost")]
        public float EnergyCost = 10f;
        public float CooldownSeconds = 0.4f;

        protected HandGestureReader Gestures { get; private set; }
        protected EnergyPool Energy { get; private set; }
        protected Transform CameraTransform { get; private set; }
        protected Transform PlayerRoot { get; private set; }

        private float _nextReadyTime;

        public virtual void Configure(
            HandGestureReader gestures,
            EnergyPool energy,
            Transform cameraTransform,
            Transform playerRoot)
        {
            Gestures = gestures;
            Energy = energy;
            CameraTransform = cameraTransform;
            PlayerRoot = playerRoot;
        }

        protected bool CanActivate()
        {
            return Time.time >= _nextReadyTime && Energy != null && Energy.CurrentEnergy >= EnergyCost;
        }

        protected bool SpendAndStartCooldown()
        {
            if (!CanActivate() || !Energy.TrySpend(EnergyCost))
            {
                return false;
            }

            _nextReadyTime = Time.time + CooldownSeconds;
            return true;
        }
    }
}
