// Attach this to the Heatblast ability prefab; it shoots from the tracked hand or desktop fallback aim.
using TransformationPrototype.Combat;
using UnityEngine;

namespace TransformationPrototype.Abilities
{
    public class FireballAbility : AbilityBase
    {
        [Header("Fireball")]
        public GameObject ProjectilePrefab;
        public float SpawnOffset = 0.08f;
        public float ProjectileSpeed = 8f;
        public float Damage = 25f;
        public string DamageTag = "Heatblast";

        private void Update()
        {
            if (Gestures == null || (!Gestures.WasPinchReleased && !Gestures.WasDesktopAbilityPressed))
            {
                return;
            }

            if (!SpendAndStartCooldown())
            {
                return;
            }

            SpawnFireball();
        }

        private void SpawnFireball()
        {
            Vector3 origin;
            Vector3 direction;

            if (Gestures.TryGetRightPalmPose(out Pose palmPose) &&
                Gestures.TryGetRightIndexTipPose(out Pose indexPose))
            {
                origin = indexPose.position;
                direction = (indexPose.position - palmPose.position).normalized;
            }
            else if (CameraTransform != null)
            {
                origin = CameraTransform.position + CameraTransform.forward * 0.5f;
                direction = CameraTransform.forward;
            }
            else
            {
                origin = transform.position + transform.forward * 0.5f;
                direction = transform.forward;
            }

            if (direction.sqrMagnitude < 0.01f)
            {
                direction = CameraTransform != null ? CameraTransform.forward : transform.forward;
            }

            GameObject projectile = ProjectilePrefab != null
                ? Instantiate(ProjectilePrefab, origin + direction * SpawnOffset, Quaternion.LookRotation(direction))
                : CreateFallbackProjectile(origin + direction * SpawnOffset, direction);

            ProjectileDamage projectileDamage = projectile.GetComponent<ProjectileDamage>();
            if (projectileDamage != null)
            {
                projectileDamage.Damage = Damage;
                projectileDamage.DamageTag = DamageTag;
            }

            Rigidbody body = projectile.GetComponent<Rigidbody>();
            if (body != null)
            {
                body.linearVelocity = direction * ProjectileSpeed;
            }
        }

        private GameObject CreateFallbackProjectile(Vector3 origin, Vector3 direction)
        {
            GameObject projectile = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            projectile.name = "Runtime Fireball";
            projectile.transform.SetPositionAndRotation(origin, Quaternion.LookRotation(direction));
            projectile.transform.localScale = Vector3.one * 0.12f;

            Rigidbody body = projectile.AddComponent<Rigidbody>();
            body.useGravity = false;
            body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;

            projectile.AddComponent<ProjectileDamage>();
            return projectile;
        }
    }
}
