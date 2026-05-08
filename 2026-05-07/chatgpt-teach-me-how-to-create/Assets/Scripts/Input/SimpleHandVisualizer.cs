using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR;
using UnityEngine.XR.Hands;

namespace TransformationPrototype.Input
{
    public class SimpleHandVisualizer : MonoBehaviour
    {
        [Header("Visuals")]
        public float JointScale = 0.025f;
        public Material LeftHandMaterial;
        public Material RightHandMaterial;
        public bool HideWhenNotTracked = true;

        [Header("Joints")]
        public XRHandJointID[] JointsToVisualize =
        {
            XRHandJointID.Wrist,
            XRHandJointID.Palm,
            XRHandJointID.ThumbTip,
            XRHandJointID.IndexTip,
            XRHandJointID.MiddleTip,
            XRHandJointID.RingTip,
            XRHandJointID.LittleTip
        };

        private readonly List<XRHandSubsystem> _handSubsystems = new List<XRHandSubsystem>();
        private readonly List<GameObject> _leftJointObjects = new List<GameObject>();
        private readonly List<GameObject> _rightJointObjects = new List<GameObject>();
        private XRHandSubsystem _handSubsystem;

        private void Awake()
        {
            if (LeftHandMaterial == null)
            {
                LeftHandMaterial = CreateRuntimeMaterial(new Color(0.1f, 0.8f, 1f));
            }

            if (RightHandMaterial == null)
            {
                RightHandMaterial = CreateRuntimeMaterial(new Color(0.1f, 1f, 0.6f));
            }

            CreateJointObjects("Left Hand Joints", LeftHandMaterial, _leftJointObjects);
            CreateJointObjects("Right Hand Joints", RightHandMaterial, _rightJointObjects);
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

            if (_handSubsystem == null)
            {
                SetObjectsVisible(_leftJointObjects, !HideWhenNotTracked);
                SetObjectsVisible(_rightJointObjects, !HideWhenNotTracked);
                return;
            }

            UpdateHand(_handSubsystem.leftHand, _leftJointObjects);
            UpdateHand(_handSubsystem.rightHand, _rightJointObjects);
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

        private void CreateJointObjects(string rootName, Material material, List<GameObject> targetList)
        {
            GameObject root = new GameObject(rootName);
            root.transform.SetParent(transform);

            for (int i = 0; i < JointsToVisualize.Length; i++)
            {
                GameObject jointObject = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                jointObject.name = JointsToVisualize[i].ToString();
                jointObject.transform.SetParent(root.transform);
                jointObject.transform.localScale = Vector3.one * JointScale;
                jointObject.GetComponent<Renderer>().sharedMaterial = material;

                Collider collider = jointObject.GetComponent<Collider>();
                if (collider != null)
                {
                    Destroy(collider);
                }

                targetList.Add(jointObject);
            }
        }

        private void UpdateHand(XRHand hand, List<GameObject> jointObjects)
        {
            bool anyTracked = false;

            for (int i = 0; i < JointsToVisualize.Length && i < jointObjects.Count; i++)
            {
                XRHandJoint joint = hand.GetJoint(JointsToVisualize[i]);
                bool tracked = joint.TryGetPose(out Pose pose);
                GameObject jointObject = jointObjects[i];

                if (tracked)
                {
                    anyTracked = true;
                    jointObject.transform.SetPositionAndRotation(pose.position, pose.rotation);
                    jointObject.SetActive(true);
                }
                else if (HideWhenNotTracked)
                {
                    jointObject.SetActive(false);
                }
            }

            if (HideWhenNotTracked && !anyTracked)
            {
                SetObjectsVisible(jointObjects, false);
            }
        }

        private static void SetObjectsVisible(List<GameObject> objects, bool visible)
        {
            for (int i = 0; i < objects.Count; i++)
            {
                if (objects[i] != null)
                {
                    objects[i].SetActive(visible);
                }
            }
        }

        private static Material CreateRuntimeMaterial(Color color)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
            Material material = new Material(shader);
            material.color = color;
            return material;
        }
    }
}
