// Attach this to the generated PlayerRoot for desktop-only WASD and mouse testing.
using UnityEngine;
using TransformationPrototype.Forms;

namespace TransformationPrototype.Beta.Desktop
{
    [RequireComponent(typeof(CharacterController))]
    public class DesktopPlayModeController : MonoBehaviour
    {
        [Header("Desktop Testing")]
        public bool DisableOnMobileBuilds = true;
        public Transform CameraTransform;
        public float MoveSpeed = 2.8f;
        public float MouseSensitivity = 1.8f;
        public float Gravity = -9.81f;
        public float EyeHeight = 1.6f;
        public bool ForceFirstPersonCamera = true;
        public bool LockCursorInPlayMode = true;
        public float MaxAllowedPlayerHeight = 3f;
        public float GroundRecoveryHeight = 0.15f;
        public TransformationManager TransformationManager;

        private CharacterController _controller;
        private float _pitch;
        private float _verticalVelocity;

        private void Awake()
        {
            _controller = GetComponent<CharacterController>();

            if (CameraTransform == null && Camera.main != null)
            {
                CameraTransform = Camera.main.transform;
            }

            ApplyFirstPersonCamera();
        }

        private void OnEnable()
        {
            if (LockCursorInPlayMode && Application.isPlaying)
            {
                LockCursor();
            }
        }

        private void OnDisable()
        {
            if (LockCursorInPlayMode)
            {
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
            }
        }

        private void Update()
        {
            if (DisableOnMobileBuilds && Application.isMobilePlatform && !Application.isEditor)
            {
                return;
            }

            HandleCursorUnlock();
            Look();
            Move();
        }

        private void ApplyFirstPersonCamera()
        {
            if (!ForceFirstPersonCamera || CameraTransform == null || CameraTransform.parent != transform)
            {
                return;
            }

            CameraTransform.localPosition = new Vector3(0f, EyeHeight, 0f);
            Vector3 euler = CameraTransform.localEulerAngles;
            _pitch = NormalizePitch(euler.x);
            CameraTransform.localRotation = Quaternion.Euler(_pitch, 0f, 0f);
        }

        private static float NormalizePitch(float angle)
        {
            return angle > 180f ? angle - 360f : angle;
        }

        private void HandleCursorUnlock()
        {
            if (!LockCursorInPlayMode || !Application.isPlaying)
            {
                return;
            }

            if (UnityEngine.Input.GetKeyDown(KeyCode.Escape))
            {
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
            }
        }

        private static void LockCursor()
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        private void Look()
        {
            if (CameraTransform == null)
            {
                return;
            }

            if (LockCursorInPlayMode && Application.isPlaying && Cursor.lockState != CursorLockMode.Locked)
            {
                return;
            }

            float mouseX = UnityEngine.Input.GetAxis("Mouse X") * MouseSensitivity;
            float mouseY = UnityEngine.Input.GetAxis("Mouse Y") * MouseSensitivity;

            transform.Rotate(Vector3.up * mouseX);
            _pitch = Mathf.Clamp(_pitch - mouseY, -75f, 75f);
            CameraTransform.localRotation = Quaternion.Euler(_pitch, 0f, 0f);
        }

        private void Move()
        {
            float horizontal = UnityEngine.Input.GetAxisRaw("Horizontal");
            float vertical = UnityEngine.Input.GetAxisRaw("Vertical");

            Vector3 forward = transform.forward;
            Vector3 right = transform.right;
            forward.y = 0f;
            right.y = 0f;
            forward.Normalize();
            right.Normalize();

            float formSpeed = TransformationManager != null
                ? TransformationManager.CurrentMoveSpeedMultiplier
                : 1f;
            Vector3 desired = (forward * vertical + right * horizontal).normalized * MoveSpeed * formSpeed;

            if (_controller.isGrounded && _verticalVelocity < 0f)
            {
                _verticalVelocity = -1f;
            }

            _verticalVelocity += Gravity * Time.deltaTime;
            desired.y = _verticalVelocity;

            _controller.Move(desired * Time.deltaTime);
            RecoverFromUnwantedAirborneState();
        }

        private void RecoverFromUnwantedAirborneState()
        {
            if (transform.position.y <= MaxAllowedPlayerHeight)
            {
                return;
            }

            if (Physics.Raycast(transform.position + Vector3.up * 0.25f, Vector3.down, out RaycastHit hit, 20f, ~0, QueryTriggerInteraction.Ignore))
            {
                _controller.enabled = false;
                transform.position = new Vector3(transform.position.x, hit.point.y + GroundRecoveryHeight, transform.position.z);
                _controller.enabled = true;
                _verticalVelocity = -1f;
            }
        }
    }
}
