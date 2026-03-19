using UnityEngine;
using NetcodeFramework.Shared;
using NetcodeFramework.PoolSystem;

namespace GenreFramework.ActionTD
{
    public class ProjectileManager : MonoSingleton<ProjectileManager>, IManagerInitializable
    {
        private bool _isInitialized;

        public void Initialize()
        {
            if (_isInitialized) return;
            _isInitialized = true;
            Debug.Log($"[{GetType().Name}] Initialized");
        }

        public Projectile Fire(ProjectileData data, Vector3 origin, Vector3 direction,
            IDamageSource source, LayerMask targetLayer)
        {
            if (!PoolManager.HasInstance || data == null) return null;

            var rotation = Quaternion.LookRotation(direction);
            var go = PoolManager.instance.Spawn(data.PoolKey, data.Prefab, origin, rotation);
            if (go == null) return null;

            var projectile = go.GetComponent<Projectile>();
            projectile?.Init(data, direction.normalized, source, targetLayer);

            return projectile;
        }

        public Projectile FireHoming(ProjectileData data, Vector3 origin,
            Transform target, IDamageSource source, LayerMask targetLayer)
        {
            if (target == null) return null;

            var direction = (target.position - origin).normalized;
            var projectile = Fire(data, origin, direction, source, targetLayer);

            if (projectile != null)
                projectile.SetHomingTarget(target);

            return projectile;
        }
    }
}
