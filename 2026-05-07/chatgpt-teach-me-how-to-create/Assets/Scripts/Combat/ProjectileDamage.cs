using UnityEngine;

namespace TransformationPrototype.Combat
{
    [RequireComponent(typeof(Collider))]
    public class ProjectileDamage : MonoBehaviour
    {
        public float Damage = 25f;
        public float LifetimeSeconds = 4f;
        public GameObject ImpactVfxPrefab;
        public bool DestroyOnAnyCollision = true;

        private bool _hasHit;

        private void Start()
        {
            Destroy(gameObject, LifetimeSeconds);
        }

        private void OnCollisionEnter(Collision collision)
        {
            ContactPoint contact = collision.contactCount > 0
                ? collision.GetContact(0)
                : new ContactPoint();

            HandleHit(
                collision.collider,
                contact.point == Vector3.zero ? transform.position : contact.point,
                contact.normal == Vector3.zero ? -transform.forward : contact.normal);
        }

        private void OnTriggerEnter(Collider other)
        {
            HandleHit(other, transform.position, -transform.forward);
        }

        private void HandleHit(Collider other, Vector3 point, Vector3 normal)
        {
            if (_hasHit)
            {
                return;
            }

            Damageable damageable = other.GetComponentInParent<Damageable>();
            if (damageable != null)
            {
                damageable.TakeDamage(Damage, point, normal);
            }

            if (ImpactVfxPrefab != null)
            {
                Instantiate(ImpactVfxPrefab, point, Quaternion.LookRotation(normal));
            }

            if (DestroyOnAnyCollision || damageable != null)
            {
                _hasHit = true;
                Destroy(gameObject);
            }
        }
    }
}
