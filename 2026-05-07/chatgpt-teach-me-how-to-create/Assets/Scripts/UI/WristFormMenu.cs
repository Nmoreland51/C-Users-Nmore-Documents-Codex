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
        public Color SelectedColor = new Color(0.1f, 1f, 0.85f);
        public Color UnselectedColor = new Color(0.05f, 0.2f, 0.25f);

        [Header("Placement")]
        public Vector3 WristOffset = new Vector3(0f, 0.08f, 0.03f);
        public float MenuScale = 0.18f;

        public int SelectedIndex { get; private set; }
        public bool IsOpen { get; private set; }

        private bool _wasOpen;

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

            IsOpen = Gestures.IsLeftPalmFacingPlayer && Gestures.TryGetLeftWristPose(out Pose wristPose);
            SetMenuVisible(IsOpen);

            if (!IsOpen)
            {
                _wasOpen = false;
                return;
            }

            PlaceMenu(wristPose);

            if (!_wasOpen)
            {
                SelectCurrentForm();
                _wasOpen = true;
            }

            if (Gestures.WasPinchStarted)
            {
                SelectedIndex = (SelectedIndex + 1) % Forms.Length;
                RefreshVisuals();
            }

            if (Gestures.WasFistClosed)
            {
                TransformationManager.TransformTo(Forms[SelectedIndex]);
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
                Vector3 toCamera = rootTransform.position - CameraTransform.position;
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

        private void SetMenuVisible(bool visible)
        {
            if (MenuRoot != null && MenuRoot.activeSelf != visible)
            {
                MenuRoot.SetActive(visible);
            }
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
        }
    }
}
