using UnityEngine;
using System.Collections.Generic;
using NetcodeFramework.PoolSystem;

namespace GenreFramework.ActionTD
{
    public class Projectile : MonoBehaviour, IPoolable
    {
        private ProjectileData _data;
        private Vector3 _direction;
        private IDamageSource _source;
        private LayerMask _targetLayer;
        private float _lifeTimer;
        private int _pierceCount;
        private Transform _homingTarget;
        private bool _isInitialized;
        private readonly HashSet<int> _hitSet = new HashSet<int>();

        public void Init(ProjectileData data, Vector3 direction,
            IDamageSource source, LayerMask targetLayer)
        {
            _data = data;
            _direction = direction;
            _source = source;
            _targetLayer = targetLayer;
            _lifeTimer = data.MaxLifetime;
            _pierceCount = 0;
            _hitSet.Clear();
            _homingTarget = null;
            _isInitialized = true;
        }

        public void SetHomingTarget(Transform target)
        {
            _homingTarget = target;
        }

        private void Update()
        {
            if (!_isInitialized) return;

            // 유도
            if (_homingTarget != null)
            {
                var toTarget = (_homingTarget.position - transform.position).normalized;
                _direction = Vector3.Lerp(_direction, toTarget, 5f * Time.deltaTime).normalized;
                transform.rotation = Quaternion.LookRotation(_direction);
            }

            // 이동
            transform.position += _direction * _data.Speed * Time.deltaTime;

            // 수명 체크
            _lifeTimer -= Time.deltaTime;
            if (_lifeTimer <= 0f)
                ReturnToPool();
        }

        private void OnTriggerEnter(Collider other)
        {
            if (!_isInitialized) return;

            // 레이어 체크
            if (((1 << other.gameObject.layer) & _targetLayer) == 0) return;

            var target = other.GetComponent<IDamageable>();
            if (target == null || !target.IsAlive) return;

            // Piercing 중복 피해 방지 (instanceID 기반)
            var instanceId = other.gameObject.GetInstanceID();
            if (_data.PiercingCount > 0 && _hitSet.Contains(instanceId)) return;
            _hitSet.Add(instanceId);

            // AoE: 착탄 시 범위 폭발 데미지
            if (_data.SplashRadius > 0f)
            {
                if (DamageManager.HasInstance && _data.DamageData != null)
                    DamageManager.instance.ApplyAreaDamage(
                        _source, transform.position, _data.SplashRadius, _data.DamageData, _targetLayer);

                // AoE 폭발 VFX
                if (PoolManager.HasInstance && !string.IsNullOrEmpty(_data.SplashVfxPoolKey))
                    PoolManager.instance.Spawn(_data.SplashVfxPoolKey, _data.SplashVfxPrefab,
                        transform.position, Quaternion.identity);

                ReturnToPool();
                return;
            }

            // 단일/Piercing 피해
            if (DamageManager.HasInstance && _data.DamageData != null)
                DamageManager.instance.ApplyDamage(_source, target, _data.DamageData);

            // 상태이상 적용
            if (_data.StatusEffect != null && StatusEffectManager.HasInstance)
                StatusEffectManager.instance.ApplyEffect(target, _data.StatusEffect, _source);

            // 관통 체크
            _pierceCount++;
            var maxPierce = _data.PiercingCount > 0 ? _data.PiercingCount : _data.MaxPierceCount;
            var isPiercing = _data.IsPiercing || _data.PiercingCount > 0;
            if (!isPiercing || _pierceCount >= maxPierce)
                ReturnToPool();
        }

        private void ReturnToPool()
        {
            _isInitialized = false;
            if (PoolManager.HasInstance)
                PoolManager.instance.Despawn(_data.PoolKey, gameObject);
        }

        public void OnSpawn()
        {
            var col = GetComponent<Collider>();
            if (col != null) col.enabled = true;
        }

        public void OnDespawn()
        {
            _isInitialized = false;
            _homingTarget = null;
            _hitSet.Clear();
            var col = GetComponent<Collider>();
            if (col != null) col.enabled = false;
        }
    }
}
