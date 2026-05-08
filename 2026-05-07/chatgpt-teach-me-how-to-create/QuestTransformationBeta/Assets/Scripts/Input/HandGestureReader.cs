// Attach this to the generated PlayerRoot or future XR Origin; desktop keys simulate VR gestures for testing.
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR;
using UnityEngine.XR.Hands;

namespace TransformationPrototype.Input
{
    public class HandGestureReader : MonoBehaviour
    {
        [Header("References")]
        public Transform CameraTransform;

        [Header("Gesture Thresholds")]
        [Tooltip("Meters between thumb tip and index tip to count as a pinch.")]
        public float PinchDistance = 0.025f;
        [Tooltip("Average meters from fingertips to palm to count as a fist.")]
        public float FistDistance = 0.085f;
        [Tooltip("How much the left palm must face the camera to show the wrist menu.")]
        [Range(0f, 1f)] public float PalmFacingCameraDot = 0.35f;

        [Header("Editor Debug")]
        public bool AllowKeyboardFallback = true;

        public bool IsLeftTracked { get; private set; }
        public bool IsRightTracked { get; private set; }
        public bool IsLeftPalmFacingPlayer { get; private set; }
        public bool IsRightPinching { get; private set; }
        public bool WasPinchStarted { get; private set; }
        public bool WasPinchReleased { get; private set; }
        public bool IsFistClosed { get; private set; }
        public bool WasFistClosed { get; private set; }
        public bool IsDesktopAbilityHeld { get; private set; }
        public bool WasDesktopAbilityPressed { get; private set; }
        public bool IsDesktopMenuOpen { get; private set; }
        public bool WasDesktopMenuSelectPressed { get; private set; }
        public bool WasDesktopMenuConfirmPressed { get; private set; }

        private readonly List<XRHandSubsystem> _handSubsystems = new List<XRHandSubsystem>();
        private XRHandSubsystem _handSubsystem;
        private bool _previousPinch;
        private bool _previousFist;
        private Pose _leftWristPose;
        private Pose _leftPalmPose;
        private Pose _rightPalmPose;
        private Pose _rightIndexTipPose;

        private void Awake()
        {
            if (CameraTransform == null && Camera.main != null)
            {
                CameraTransform = Camera.main.transform;
            }
        }

        private void OnEnable()
        {
            FindHandSubsystem();
        }

        private void Update()
        {
            if (_handSubsystem == null || !_handSubsystem.running)
            {
                FindHandSubsystem();
            }

            ReadHands();
            ApplyKeyboardFallback();
            ReadDesktopAbilityFallback();

            WasPinchStarted = !_previousPinch && IsRightPinching;
            WasPinchReleased = _previousPinch && !IsRightPinching;
            WasFistClosed = !_previousFist && IsFistClosed;

            _previousPinch = IsRightPinching;
            _previousFist = IsFistClosed;
        }

        public bool TryGetLeftWristPose(out Pose pose)
        {
            pose = _leftWristPose;
            return IsLeftTracked;
        }

        public bool TryGetLeftPalmPose(out Pose pose)
        {
            pose = _leftPalmPose;
            return IsLeftTracked;
        }

        public bool TryGetRightPalmPose(out Pose pose)
        {
            pose = _rightPalmPose;
            return IsRightTracked;
        }

        public bool TryGetRightIndexTipPose(out Pose pose)
        {
            pose = _rightIndexTipPose;
            return IsRightTracked;
        }

        private void FindHandSubsystem()
        {
            _handSubsystems.Clear();
            SubsystemManager.GetSubsystems(_handSubsystems);

            for (int i = 0; i < _handSubsystems.Count; i++)
            {
                if (_handSubsystems[i] != null && _handSubsystems[i].running)
                {
                    _handSubsystem = _handSubsystems[i];
                    return;
                }
            }

            _handSubsystem = _handSubsystems.Count > 0 ? _handSubsystems[0] : null;
        }

        private void ReadHands()
        {
            IsLeftTracked = false;
            IsRightTracked = false;
            IsLeftPalmFacingPlayer = false;
            IsRightPinching = false;
            IsFistClosed = false;

            if (_handSubsystem == null)
            {
                return;
            }

            XRHand leftHand = _handSubsystem.leftHand;
            XRHand rightHand = _handSubsystem.rightHand;

            IsLeftTracked =
                TryGetJointPose(leftHand, XRHandJointID.Wrist, out _leftWristPose) &&
                TryGetJointPose(leftHand, XRHandJointID.Palm, out _leftPalmPose);

            IsRightTracked =
                TryGetJointPose(rightHand, XRHandJointID.Palm, out _rightPalmPose) &&
                TryGetJointPose(rightHand, XRHandJointID.IndexTip, out _rightIndexTipPose);

            if (IsLeftTracked && CameraTransform != null)
            {
                Vector3 toCamera = (CameraTransform.position - _leftPalmPose.position).normalized;
                Vector3 palmUp = _leftPalmPose.rotation * Vector3.up;
                IsLeftPalmFacingPlayer = Vector3.Dot(palmUp, toCamera) >= PalmFacingCameraDot;
            }

            if (IsRightTracked &&
                TryGetJointPose(rightHand, XRHandJointID.ThumbTip, out Pose thumbTipPose))
            {
                IsRightPinching =
                    Vector3.Distance(thumbTipPose.position, _rightIndexTipPose.position) <= PinchDistance;
            }

            if (IsRightTracked && TryGetJointPose(rightHand, XRHandJointID.MiddleTip, out Pose middle) &&
                TryGetJointPose(rightHand, XRHandJointID.RingTip, out Pose ring) &&
                TryGetJointPose(rightHand, XRHandJointID.LittleTip, out Pose little))
            {
                float averageDistance =
                    (Vector3.Distance(_rightIndexTipPose.position, _rightPalmPose.position) +
                     Vector3.Distance(middle.position, _rightPalmPose.position) +
                     Vector3.Distance(ring.position, _rightPalmPose.position) +
                     Vector3.Distance(little.position, _rightPalmPose.position)) * 0.25f;

                IsFistClosed = averageDistance <= FistDistance;
            }
        }

        private static bool TryGetJointPose(XRHand hand, XRHandJointID jointId, out Pose pose)
        {
            XRHandJoint joint = hand.GetJoint(jointId);
            return joint.TryGetPose(out pose);
        }

        private void ApplyKeyboardFallback()
        {
            if (!AllowKeyboardFallback || Application.isPlaying == false)
            {
                return;
            }

            IsDesktopMenuOpen = UnityEngine.Input.GetKey(KeyCode.M);
            WasDesktopMenuSelectPressed = IsDesktopMenuOpen && UnityEngine.Input.GetKeyDown(KeyCode.P);
            WasDesktopMenuConfirmPressed = IsDesktopMenuOpen && UnityEngine.Input.GetKeyDown(KeyCode.F);

            bool usingDesktopAbility =
                !IsDesktopMenuOpen &&
                (UnityEngine.Input.GetKey(KeyCode.F) || UnityEngine.Input.GetKey(KeyCode.Mouse0));
            bool usingKeyboardRightHand = usingDesktopAbility;

            if (CameraTransform != null && usingKeyboardRightHand)
            {
                IsRightTracked = true;
                _rightPalmPose = new Pose(
                    CameraTransform.position + CameraTransform.forward * 0.42f + CameraTransform.right * 0.18f - CameraTransform.up * 0.22f,
                    CameraTransform.rotation);
                _rightIndexTipPose = new Pose(
                    _rightPalmPose.position + CameraTransform.forward * 0.16f,
                    CameraTransform.rotation);
            }

            if (IsDesktopMenuOpen)
            {
                IsLeftTracked = true;
                IsLeftPalmFacingPlayer = true;

                if (CameraTransform != null)
                {
                    _leftWristPose = new Pose(
                        CameraTransform.position + CameraTransform.forward * 0.75f,
                        CameraTransform.rotation);
                    _leftPalmPose = new Pose(
                        _leftWristPose.position + CameraTransform.up * 0.05f,
                        CameraTransform.rotation);
                }
            }

            if (CameraTransform != null && !IsRightTracked)
            {
                _rightPalmPose = new Pose(
                    CameraTransform.position + CameraTransform.forward * 0.4f + CameraTransform.right * 0.18f,
                    CameraTransform.rotation);
                _rightIndexTipPose = new Pose(
                    _rightPalmPose.position + CameraTransform.forward * 0.12f,
                    CameraTransform.rotation);
            }
        }

        private void ReadDesktopAbilityFallback()
        {
            bool canReadDesktopInput = AllowKeyboardFallback && Application.isPlaying;
            bool canUseAbility = canReadDesktopInput && !IsDesktopMenuOpen;
            IsDesktopAbilityHeld =
                canUseAbility &&
                (UnityEngine.Input.GetKey(KeyCode.F) || UnityEngine.Input.GetKey(KeyCode.Mouse0));
            WasDesktopAbilityPressed =
                canUseAbility &&
                (UnityEngine.Input.GetKeyDown(KeyCode.F) || UnityEngine.Input.GetKeyDown(KeyCode.Mouse0));
        }
    }
}
