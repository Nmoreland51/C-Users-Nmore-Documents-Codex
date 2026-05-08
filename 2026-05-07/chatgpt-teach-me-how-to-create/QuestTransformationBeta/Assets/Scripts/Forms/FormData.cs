// Create these as form assets; assign them to TransformationManager and WristFormMenu.
using UnityEngine;

namespace TransformationPrototype.Forms
{
    [CreateAssetMenu(
        fileName = "NewFormData",
        menuName = "Transformation Prototype/Form Data",
        order = 0)]
    public class FormData : ScriptableObject
    {
        [Header("Identity")]
        public string FormName = "New Form";
        public Color FormColor = Color.white;

        [Header("Stats")]
        [Min(1f)] public float MaxHealth = 100f;
        [Min(0.1f)] public float MoveSpeedMultiplier = 1f;
        [Min(0f)] public float EnergyDrainPerSecond = 0f;

        [Header("Runtime Prefabs")]
        public GameObject BodyVisualPrefab;
        public GameObject HandVfxPrefab;
        public GameObject AbilityPrefab;

        [Header("Audio")]
        public AudioClip TransformSound;
    }
}
