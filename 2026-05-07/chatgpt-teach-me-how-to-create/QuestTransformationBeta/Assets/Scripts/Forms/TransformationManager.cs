// Attach this to the generated PlayerRoot or your XR Origin; it owns the active form and ability.
using System;
using TransformationPrototype.Abilities;
using TransformationPrototype.Input;
using TransformationPrototype.UI;
using UnityEngine;

namespace TransformationPrototype.Forms
{
    public class TransformationManager : MonoBehaviour
    {
        [Header("Forms")]
        public FormData HumanForm;
        public FormData[] AvailableForms;
        public float TransformCooldownSeconds = 1f;
        public float TransformationDurationSeconds = 90f;

        [Header("References")]
        public HandGestureReader Gestures;
        public EnergyPool Energy;
        public Transform CameraTransform;
        public Transform PlayerRoot;
        public Transform AbilitySocket;
        public Transform VisualAnchor;
        public Transform LeftHandVfxAnchor;
        public Transform RightHandVfxAnchor;
        public Renderer[] TintRenderers;
        public AudioSource AudioSource;
        public bool HideLocalBodyVisualInFirstPerson = true;

        public event Action<FormData> FormChanged;

        public FormData CurrentForm { get; private set; }
        public float CurrentMaxHealth { get; private set; } = 100f;
        public float CurrentMoveSpeedMultiplier { get; private set; } = 1f;
        public float RemainingTransformationSeconds { get; private set; }
        public float NormalizedTransformationTime =>
            TransformationDurationSeconds <= 0f
                ? 0f
                : Mathf.Clamp01(RemainingTransformationSeconds / TransformationDurationSeconds);
        public bool IsHuman => CurrentForm == null || CurrentForm == HumanForm;

        private float _nextTransformTime;
        private AbilityBase _activeAbility;
        private GameObject _activeVisual;
        private GameObject _leftHandVfx;
        private GameObject _rightHandVfx;

        private void Awake()
        {
            if (Gestures == null)
            {
                Gestures = GetComponent<HandGestureReader>();
            }

            if (Energy == null)
            {
                Energy = GetComponent<EnergyPool>();
            }

            if (CameraTransform == null && Camera.main != null)
            {
                CameraTransform = Camera.main.transform;
            }

            if (PlayerRoot == null)
            {
                PlayerRoot = transform;
            }

            if (AbilitySocket == null)
            {
                AbilitySocket = transform;
            }

            if (VisualAnchor == null)
            {
                VisualAnchor = transform;
            }
        }

        private void Start()
        {
            ApplyForm(HumanForm, true);
        }

        private void Update()
        {
            if (Energy == null)
            {
                return;
            }

            Energy.RechargeEnabled = IsHuman;

            if (!IsHuman && TransformationDurationSeconds > 0f)
            {
                RemainingTransformationSeconds = Mathf.Max(0f, RemainingTransformationSeconds - Time.deltaTime);
                if (RemainingTransformationSeconds <= 0f)
                {
                    ReturnToHuman();
                }
            }
        }

        public bool TransformTo(FormData newForm)
        {
            if (newForm == null || Time.time < _nextTransformTime)
            {
                return false;
            }

            if (newForm == CurrentForm)
            {
                return true;
            }

            ApplyForm(newForm, false);
            return true;
        }

        public void ReturnToHuman()
        {
            ApplyForm(HumanForm, false);
        }

        private void ApplyForm(FormData nextForm, bool immediate)
        {
            CurrentForm = nextForm;
            _nextTransformTime = immediate ? 0f : Time.time + TransformCooldownSeconds;
            RemainingTransformationSeconds = nextForm != null && nextForm != HumanForm
                ? TransformationDurationSeconds
                : 0f;

            DestroyActiveAbility();
            DestroyActiveVisual();
            DestroyHandVfx();

            if (nextForm != null)
            {
                CurrentMaxHealth = nextForm.MaxHealth;
                CurrentMoveSpeedMultiplier = nextForm.MoveSpeedMultiplier;
                ApplyTint(nextForm.FormColor);
                SpawnVisual(nextForm.BodyVisualPrefab);
                SpawnHandVfx(nextForm.HandVfxPrefab);
                SpawnAbility(nextForm.AbilityPrefab);

                if (AudioSource != null && nextForm.TransformSound != null)
                {
                    AudioSource.PlayOneShot(nextForm.TransformSound);
                }
            }

            FormChanged?.Invoke(CurrentForm);
        }

        private void SpawnAbility(GameObject abilityPrefab)
        {
            if (abilityPrefab == null)
            {
                return;
            }

            GameObject abilityObject = Instantiate(
                abilityPrefab,
                AbilitySocket.position,
                AbilitySocket.rotation,
                AbilitySocket);

            _activeAbility = abilityObject.GetComponent<AbilityBase>();
            if (_activeAbility != null)
            {
                _activeAbility.Configure(Gestures, Energy, CameraTransform, PlayerRoot);
            }
        }

        private void DestroyActiveAbility()
        {
            if (_activeAbility != null)
            {
                Destroy(_activeAbility.gameObject);
                _activeAbility = null;
            }
        }

        private void SpawnVisual(GameObject visualPrefab)
        {
            if (visualPrefab == null || VisualAnchor == null)
            {
                return;
            }

            _activeVisual = Instantiate(visualPrefab, VisualAnchor);
            _activeVisual.transform.localPosition = Vector3.zero;
            _activeVisual.transform.localRotation = Quaternion.identity;
            SetLocalBodyVisualVisible(!ShouldHideLocalBodyVisual());
        }

        private bool ShouldHideLocalBodyVisual()
        {
            return HideLocalBodyVisualInFirstPerson &&
                   CameraTransform != null &&
                   PlayerRoot != null &&
                   CameraTransform.IsChildOf(PlayerRoot);
        }

        private void SetLocalBodyVisualVisible(bool visible)
        {
            if (_activeVisual == null)
            {
                return;
            }

            Renderer[] renderers = _activeVisual.GetComponentsInChildren<Renderer>(true);
            for (int i = 0; i < renderers.Length; i++)
            {
                if (renderers[i] != null)
                {
                    renderers[i].enabled = visible;
                }
            }
        }

        private void DestroyActiveVisual()
        {
            if (_activeVisual != null)
            {
                Destroy(_activeVisual);
                _activeVisual = null;
            }
        }

        private void SpawnHandVfx(GameObject vfxPrefab)
        {
            if (vfxPrefab == null)
            {
                return;
            }

            if (LeftHandVfxAnchor != null)
            {
                _leftHandVfx = Instantiate(vfxPrefab, LeftHandVfxAnchor);
            }

            if (RightHandVfxAnchor != null)
            {
                _rightHandVfx = Instantiate(vfxPrefab, RightHandVfxAnchor);
            }
        }

        private void DestroyHandVfx()
        {
            if (_leftHandVfx != null)
            {
                Destroy(_leftHandVfx);
            }

            if (_rightHandVfx != null)
            {
                Destroy(_rightHandVfx);
            }

            _leftHandVfx = null;
            _rightHandVfx = null;
        }

        private void ApplyTint(Color color)
        {
            if (TintRenderers == null)
            {
                return;
            }

            for (int i = 0; i < TintRenderers.Length; i++)
            {
                if (TintRenderers[i] != null)
                {
                    TintRenderers[i].sharedMaterial.color = color;
                }
            }
        }
    }
}
