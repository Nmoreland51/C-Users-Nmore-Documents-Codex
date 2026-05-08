// Attach this to trigger colliders used by mission objectives such as Velocity gates.
using UnityEngine;

namespace TransformationPrototype.Beta.Mission
{
    [RequireComponent(typeof(Collider))]
    public class ObjectiveTrigger : MonoBehaviour
    {
        public string TriggerId = "Objective";
        public MissionManager MissionManager;
        public bool DeactivateAfterUse = true;

        private bool _used;

        private void Reset()
        {
            Collider trigger = GetComponent<Collider>();
            trigger.isTrigger = true;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (_used || MissionManager == null)
            {
                return;
            }

            if (other.GetComponentInParent<CharacterController>() == null)
            {
                return;
            }

            _used = true;
            MissionManager.HandleObjectiveTrigger(this);

            if (DeactivateAfterUse)
            {
                gameObject.SetActive(false);
            }
        }
    }
}
