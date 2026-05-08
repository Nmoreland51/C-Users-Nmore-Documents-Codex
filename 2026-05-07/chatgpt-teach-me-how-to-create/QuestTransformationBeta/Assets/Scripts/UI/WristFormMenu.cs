// Attach this to the generated PlayerRoot or a UI manager; desktop keys simulate the future wrist transformation menu.
using TransformationPrototype.Forms;
using TransformationPrototype.Input;
using UnityEngine;

namespace TransformationPrototype.UI
{
    public class WristFormMenu : MonoBehaviour
    {
        [Header("References")]
        public HandGestureReader Gestures;
        public TransformationManager TransformationManager;
        public GameObject MenuRoot;
        public Transform CameraTransform;

        [Header("Menu Content")]
        public FormData[] Forms;
        public Renderer[] OptionRenderers;
        public TextMesh[] OptionLabels;
        public TextMesh SelectedNameLabel;
        public Color SelectedColor = new Color(0.1f, 1f, 0.85f);
        public Color UnselectedColor = new Color(0.05f, 0.2f, 0.25f);

        [Header("Selected Name Feedback")]
        public float ConfirmFeedbackSeconds = 0.85f;
        [Range(0f, 1f)] public float LabelBaseAlpha = 0.92f;
        [Range(0f, 0.35f)] public float LabelFlickerAlpha = 0.08f;
        public float LabelFlickerSpeed = 18f;
        public float SelectedLabelCharacterSize = 0.55f;
        public Vector3 SelectedLabelLocalScale = Vector3.one * 0.24f;
        public Vector3 SelectedLabelLocalPosition = new Vector3(0f, -1.38f, 0f);

        [Header("Placement")]
        public Vector3 WristOffset = new Vector3(0f, 0.08f, 0.03f);
        public float MenuScale = 0.26f;

        public int SelectedIndex { get; private set; }
        public bool IsOpen { get; private set; }

        private bool _wasOpen;
        private float _feedbackUntilTime;
        private Pose _lastMenuPose;
        private bool _hasLastMenuPose;

        private void Awake()
        {
            if (CameraTransform == null && Camera.main != null)
            {
                CameraTransform = Camera.main.transform;
            }

            if (MenuRoot == null)
            {
                MenuRoot = gameObject;
            }

            EnsureSelectedNameLabel();
        }

        private void Start()
        {
            SetMenuVisible(false);
            RefreshVisuals();
        }

        private void Update()
        {
            if (Gestures == null || TransformationManager == null || Forms == null || Forms.Length == 0)
            {
                SetMenuVisible(false);
                return;
            }

            Pose wristPose = default;
            bool hasWristPose = Gestures.TryGetLeftWristPose(out wristPose);
            IsOpen = Gestures.IsDesktopMenuOpen || (Gestures.IsLeftPalmFacingPlayer && hasWristPose);
            bool showingFeedback = Time.time < _feedbackUntilTime;
            SetMenuVisible(IsOpen || showingFeedback);
            SetWheelContentVisible(IsOpen);

            if (!IsOpen && !showingFeedback)
            {
                _wasOpen = false;
                SetSelectedNameVisible(false, 0f);
                return;
            }

            if (hasWristPose)
            {
                _lastMenuPose = wristPose;
                _hasLastMenuPose = true;
                PlaceMenu(wristPose);
            }
            else if (_hasLastMenuPose)
            {
                PlaceMenu(_lastMenuPose);
            }
            else
            {
                PlaceMenuInFrontOfCamera();
            }

            RefreshSelectedNameAlpha(showingFeedback);

            if (!_wasOpen)
            {
                SelectCurrentForm();
                _wasOpen = true;
            }

            if (Gestures.WasDesktopMenuSelectPressed || Gestures.WasPinchStarted)
            {
                SelectedIndex = (SelectedIndex + 1) % Forms.Length;
                RefreshVisuals();
            }

            if (Gestures.WasDesktopMenuConfirmPressed || Gestures.WasFistClosed)
            {
                TransformationManager.TransformTo(Forms[SelectedIndex]);
                _feedbackUntilTime = Time.time + ConfirmFeedbackSeconds;
                RefreshVisuals();
            }
        }

        private void SelectCurrentForm()
        {
            FormData current = TransformationManager.CurrentForm;
            for (int i = 0; i < Forms.Length; i++)
            {
                if (Forms[i] == current)
                {
                    SelectedIndex = i;
                    RefreshVisuals();
                    return;
                }
            }

            SelectedIndex = 0;
            RefreshVisuals();
        }

        private void PlaceMenu(Pose wristPose)
        {
            Transform rootTransform = MenuRoot.transform;
            rootTransform.position = wristPose.position + wristPose.rotation * WristOffset;

            if (CameraTransform != null)
            {
                Vector3 toCamera = CameraTransform.position - rootTransform.position;
                if (toCamera.sqrMagnitude > 0.001f)
                {
                    rootTransform.rotation = Quaternion.LookRotation(toCamera.normalized, Vector3.up);
                }
            }
            else
            {
                rootTransform.rotation = wristPose.rotation;
            }

            rootTransform.localScale = Vector3.one * MenuScale;
        }

        private void PlaceMenuInFrontOfCamera()
        {
            if (MenuRoot == null || CameraTransform == null)
            {
                return;
            }

            Transform rootTransform = MenuRoot.transform;
            rootTransform.position = CameraTransform.position + CameraTransform.forward * 0.75f;
            Vector3 toCamera = CameraTransform.position - rootTransform.position;
            rootTransform.rotation = toCamera.sqrMagnitude > 0.001f
                ? Quaternion.LookRotation(toCamera.normalized, Vector3.up)
                : CameraTransform.rotation;
            rootTransform.localScale = Vector3.one * MenuScale;
        }

        private void SetMenuVisible(bool visible)
        {
            if (MenuRoot != null && MenuRoot.activeSelf != visible)
            {
                MenuRoot.SetActive(visible);
            }
        }

        private void EnsureSelectedNameLabel()
        {
            if (SelectedNameLabel != null || MenuRoot == null)
            {
                ApplySelectedLabelLayout();
                return;
            }

            GameObject labelObject = new GameObject("Selected Alien Label");
            labelObject.transform.SetParent(MenuRoot.transform);
            labelObject.transform.localPosition = SelectedLabelLocalPosition;
            labelObject.transform.localRotation = Quaternion.identity;
            labelObject.transform.localScale = SelectedLabelLocalScale;

            SelectedNameLabel = labelObject.AddComponent<TextMesh>();
            SelectedNameLabel.anchor = TextAnchor.MiddleCenter;
            SelectedNameLabel.alignment = TextAlignment.Center;
            SelectedNameLabel.characterSize = SelectedLabelCharacterSize;
            SelectedNameLabel.fontStyle = FontStyle.Bold;
            SelectedNameLabel.color = new Color(0.1f, 1f, 0.45f, LabelBaseAlpha);
            SelectedNameLabel.text = "Select Alien";
            ApplySelectedLabelLayout();
        }

        private void ApplySelectedLabelLayout()
        {
            if (SelectedNameLabel == null)
            {
                return;
            }

            SelectedNameLabel.transform.localPosition = SelectedLabelLocalPosition;
            SelectedNameLabel.transform.localScale = SelectedLabelLocalScale;
            SelectedNameLabel.characterSize = SelectedLabelCharacterSize;
            SelectedNameLabel.fontStyle = FontStyle.Bold;
        }

        private void SetWheelContentVisible(bool visible)
        {
            if (OptionRenderers != null)
            {
                for (int i = 0; i < OptionRenderers.Length; i++)
                {
                    if (OptionRenderers[i] != null)
                    {
                        OptionRenderers[i].enabled = visible;
                    }
                }
            }

            if (OptionLabels != null)
            {
                for (int i = 0; i < OptionLabels.Length; i++)
                {
                    if (OptionLabels[i] != null)
                    {
                        OptionLabels[i].gameObject.SetActive(visible);
                    }
                }
            }
        }

        private void SetSelectedNameVisible(bool visible, float alpha)
        {
            if (SelectedNameLabel == null)
            {
                return;
            }

            SelectedNameLabel.gameObject.SetActive(visible);
            Color color = SelectedColor;
            color.a = alpha;
            SelectedNameLabel.color = color;
        }

        private void RefreshSelectedNameAlpha(bool showingFeedback)
        {
            if (SelectedNameLabel == null)
            {
                return;
            }

            float flicker = Mathf.Sin(Time.time * LabelFlickerSpeed) * LabelFlickerAlpha;
            float alpha = Mathf.Clamp01(LabelBaseAlpha + flicker);
            if (!IsOpen && showingFeedback && ConfirmFeedbackSeconds > 0f)
            {
                float remaining = Mathf.Max(0f, _feedbackUntilTime - Time.time);
                alpha *= Mathf.Clamp01(remaining / ConfirmFeedbackSeconds);
            }

            SetSelectedNameVisible(IsOpen || showingFeedback, alpha);
        }

        private void RefreshVisuals()
        {
            if (OptionRenderers != null)
            {
                for (int i = 0; i < OptionRenderers.Length; i++)
                {
                    if (OptionRenderers[i] == null)
                    {
                        continue;
                    }

                    bool selected = i == SelectedIndex;
                    OptionRenderers[i].sharedMaterial.color = selected ? SelectedColor : UnselectedColor;
                }
            }

            if (OptionLabels != null)
            {
                for (int i = 0; i < OptionLabels.Length; i++)
                {
                    if (OptionLabels[i] == null)
                    {
                        continue;
                    }

                    string label = Forms != null && i < Forms.Length && Forms[i] != null
                        ? Forms[i].FormName
                        : "Empty";

                    OptionLabels[i].text = i == SelectedIndex ? $"> {label}" : label;
                    OptionLabels[i].color = i == SelectedIndex ? SelectedColor : Color.white;
                }
            }

            if (SelectedNameLabel != null)
            {
                SelectedNameLabel.text = Forms != null && SelectedIndex < Forms.Length && Forms[SelectedIndex] != null
                    ? Forms[SelectedIndex].FormName
                    : "Select Alien";
                RefreshSelectedNameAlpha(Time.time < _feedbackUntilTime);
            }
        }
    }
}
