// Attach this to enemy projectile prefabs; it drains player energy when it hits.
using TransformationPrototype.Beta.Desktop;
using UnityEngine;

namespace TransformationPrototype.Beta.Enemies
{
    [RequireComponent(typeof(Collider))]
    public class EnemyProjectile : MonoBehaviour
    {
        public float Speed = 3f;
        public float LifetimeSeconds = 5f;
        public float EnergyDamage = 10f;

        private Vector3 _direction = Vector3.forward;

        private void Start()
        {
            Destroy(gameObject, LifetimeSeconds);
        }

        private void Update()
        {
            transform.position += _direction * Speed * Time.deltaTime;
        }

        public void Launch(Vector3 direction)
        {
            _direction = direction.sqrMagnitude > 0.001f ? direction.normalized : Vector3.forward;
            transform.rotation = Quaternion.LookRotation(_direction);
        }

        private void OnTriggerEnter(Collider other)
        {
            PlayerDamageReceiver receiver = other.GetComponentInParent<PlayerDamageReceiver>();
            if (receiver != null)
            {
                receiver.TakeHit(EnergyDamage);
                Destroy(gameObject);
                return;
            }

            if (!other.isTrigger)
            {
                Destroy(gameObject);
            }
        }
    }
}
