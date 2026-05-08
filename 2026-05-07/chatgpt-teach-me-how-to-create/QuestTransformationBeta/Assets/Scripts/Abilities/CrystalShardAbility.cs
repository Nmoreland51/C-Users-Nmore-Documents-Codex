// Attach this to the Diamondhead ability prefab; it fires piercing shard projectiles.
using TransformationPrototype.Combat;
using UnityEngine;

namespace TransformationPrototype.Abilities
{
    public class CrystalShardAbility : AbilityBase
    {
        public GameObject ShardPrefab;
        public float ProjectileSpeed = 11f;
        public float Damage = 28f;
        public int PierceCount = 2;
        public string DamageTag = "Diamondhead";

        private void Update()
        {
            if (Gestures == null || (!Gestures.WasPinchReleased && !Gestures.WasDesktopAbilityPressed))
            {
                return;
            }

            if (SpendAndStartCooldown())
            {
                FireShard();
            }
        }

        private void FireShard()
        {
            Vector3 origin = CameraTransform != null
                ? CameraTransform.position + CameraTransform.forward * 0.55f
                : transform.position + transform.forward * 0.55f;
            Vector3 direction = CameraTransform != null ? CameraTransform.forward : transform.forward;

            GameObject shard = ShardPrefab != null
                ? Instantiate(ShardPrefab, origin, Quaternion.LookRotation(direction))
                : GameObject.CreatePrimitive(PrimitiveType.Capsule);

            shard.transform.SetPositionAndRotation(origin, Quaternion.LookRotation(direction));
            shard.transform.localScale = new Vector3(0.06f, 0.18f, 0.06f);

            ProjectileDamage projectile = shard.GetComponent<ProjectileDamage>();
            if (projectile == null)
            {
                projectile = shard.AddComponent<ProjectileDamage>();
            }

            projectile.Damage = Damage;
            projectile.DamageTag = DamageTag;
            projectile.PierceCount = PierceCount;
            projectile.DestroyOnAnyCollision = false;

            Rigidbody body = shard.GetComponent<Rigidbody>();
            if (body == null)
            {
                body = shard.AddComponent<Rigidbody>();
                body.useGravity = false;
            }

            body.linearVelocity = direction * ProjectileSpeed;
        }
    }
}
