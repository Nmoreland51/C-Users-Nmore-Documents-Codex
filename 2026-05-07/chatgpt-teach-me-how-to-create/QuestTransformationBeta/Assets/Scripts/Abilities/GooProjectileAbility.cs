// Attach this to the Stinkfly ability prefab; it shoots a slowing goo projectile.
using TransformationPrototype.Combat;
using UnityEngine;

namespace TransformationPrototype.Abilities
{
    public class GooProjectileAbility : AbilityBase
    {
        public GameObject GooPrefab;
        public float ProjectileSpeed = 7.5f;
        public float Damage = 18f;
        public float SlowMultiplier = 0.35f;
        public float SlowSeconds = 3f;
        public string DamageTag = "Stinkfly";

        private void Update()
        {
            if (Gestures == null || (!Gestures.WasPinchReleased && !Gestures.WasDesktopAbilityPressed))
            {
                return;
            }

            if (SpendAndStartCooldown())
            {
                FireGoo();
            }
        }

        private void FireGoo()
        {
            Vector3 origin = CameraTransform != null
                ? CameraTransform.position + CameraTransform.forward * 0.55f
                : transform.position + transform.forward * 0.55f;
            Vector3 direction = CameraTransform != null ? CameraTransform.forward : transform.forward;

            GameObject goo = GooPrefab != null
                ? Instantiate(GooPrefab, origin, Quaternion.LookRotation(direction))
                : GameObject.CreatePrimitive(PrimitiveType.Sphere);

            goo.transform.SetPositionAndRotation(origin, Quaternion.LookRotation(direction));
            goo.transform.localScale = Vector3.one * 0.14f;

            ProjectileDamage projectile = goo.GetComponent<ProjectileDamage>();
            if (projectile == null)
            {
                projectile = goo.AddComponent<ProjectileDamage>();
            }

            projectile.Damage = Damage;
            projectile.DamageTag = DamageTag;
            projectile.SlowMultiplier = SlowMultiplier;
            projectile.SlowSeconds = SlowSeconds;

            Rigidbody body = goo.GetComponent<Rigidbody>();
            if (body == null)
            {
                body = goo.AddComponent<Rigidbody>();
                body.useGravity = false;
            }

            body.linearVelocity = direction * ProjectileSpeed;
        }
    }
}
