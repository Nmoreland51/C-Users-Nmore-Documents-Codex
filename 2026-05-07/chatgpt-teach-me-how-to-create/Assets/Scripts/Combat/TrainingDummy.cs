using System.Collections;
using UnityEngine;

namespace TransformationPrototype.Combat
{
    [RequireComponent(typeof(Damageable))]
    public class TrainingDummy : MonoBehaviour
    {
        public float ResetDelaySeconds = 2f;
        public Vector3 DefeatedScale = new Vector3(1f, 0.2f, 1f);

        private Damageable _damageable;
        private Vector3 _startingScale;
        private Coroutine _resetRoutine;

        private void Awake()
        {
            _damageable = GetComponent<Damageable>();
            _startingScale = transform.localScale;
        }

        private void OnEnable()
        {
            _damageable.Died += HandleDied;
        }

        private void OnDisable()
        {
            _damageable.Died -= HandleDied;
        }

        private void HandleDied(Damageable damageable)
        {
            transform.localScale = DefeatedScale;

            if (_resetRoutine != null)
            {
                StopCoroutine(_resetRoutine);
            }

            _resetRoutine = StartCoroutine(ResetAfterDelay());
        }

        private IEnumerator ResetAfterDelay()
        {
            yield return new WaitForSeconds(ResetDelaySeconds);
            transform.localScale = _startingScale;
            _damageable.ResetHealth();
        }
    }
}
