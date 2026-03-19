using UnityEngine;
using System.Collections.Generic;
using NetcodeFramework.Shared;
using NetcodeFramework.EventSystem;
#if UNITY_CINEMACHINE
using NetcodeFramework.CameraSystem;
#endif
using NetcodeFramework.AudioSystem;
using NetcodeFramework.PoolSystem;

namespace GenreFramework.ActionTD
{
    public class DamageManager : MonoSingleton<DamageManager>, IManagerInitializable
    {
        [SerializeField] private DamageSystemSettings _settings;

        private bool _isInitialized;

        public void Initialize()
        {
            if (_isInitialized) return;
            _isInitialized = true;

            if (_settings.EnableDebugLog)
                Debug.Log($"[{GetType().Name}] Initialized");
        }

        public DamageResult ApplyDamage(IDamageSource source, IDamageable target, DamageData data)
        {
            if (target == null || !target.IsAlive) return default;
            if (source?.Team == target.Team) return default;

            var finalDamage = data.BaseDamage;
            var isCritical = false;

            // 크리티컬 판정
            if (data.CritChance > 0f && Random.value <= data.CritChance)
            {
                finalDamage *= data.CritMultiplier;
                isCritical = true;
            }

            var hitPoint = target.Transform != null ? target.Transform.position : Vector3.zero;

            // 넉백 계산
            var knockback = Vector3.zero;
            if (data.KnockbackForce > 0f && source?.Transform != null && target.Transform != null)
            {
                var direction = (target.Transform.position - source.Transform.position).normalized;
                knockback = direction * data.KnockbackForce * _settings.GlobalKnockbackMultiplier;
            }

            // 데미지 적용
            target.TakeDamage(finalDamage, hitPoint, knockback);

            var result = new DamageResult
            {
                FinalDamage = finalDamage,
                IsCritical = isCritical,
                IsKill = !target.IsAlive,
                HitPoint = hitPoint
            };

            // 이벤트 발행
            if (EventBus.HasInstance)
            {
                EventBus.instance.Publish(new DamageDealtEvent
                {
                    Source = source,
                    Target = target,
                    Result = result
                });

                if (result.IsKill)
                {
                    EventBus.instance.Publish(new EntityDiedEvent
                    {
                        Entity = target,
                        Killer = source,
                        DeathPosition = hitPoint
                    });
                }
            }

            // 카메라 피드백
#if UNITY_CINEMACHINE
            if (_settings.EnableHitShake && CameraManager.HasInstance)
            {
                var intensity = result.IsKill
                    ? _settings.KillShakeIntensity
                    : _settings.HitShakeIntensity;
                CameraManager.instance.ShakeCamera(intensity, 0.15f);
            }
#endif

            // 데미지 숫자 표시
            if (_settings.ShowDamageNumbers && _settings.DamageNumberPrefab != null && PoolManager.HasInstance)
            {
                var numObj = PoolManager.instance.Spawn(
                    "DamageNumber", _settings.DamageNumberPrefab,
                    hitPoint + Vector3.up * 1.5f);
                var dmgNum = numObj?.GetComponent<DamageNumber>();
                dmgNum?.Show(finalDamage, isCritical);
            }

            if (_settings.EnableDebugLog)
                Debug.Log($"[{GetType().Name}] {source?.Transform?.name} → {target.Transform?.name}: {finalDamage:F1} dmg{(isCritical ? " CRIT" : "")}{(result.IsKill ? " KILL" : "")}");

            return result;
        }

        public List<DamageResult> ApplyAreaDamage(
            IDamageSource source, Vector3 center, float radius,
            DamageData data, LayerMask targetLayer)
        {
            var results = new List<DamageResult>();
            var colliders = Physics.OverlapSphere(center, radius, targetLayer);

            foreach (var col in colliders)
            {
                var target = col.GetComponent<IDamageable>();
                if (target == null || !target.IsAlive) continue;
                if (source?.Team == target.Team) continue;

                var modifiedData = new DamageData
                {
                    BaseDamage = data.BaseDamage,
                    CritChance = data.CritChance,
                    CritMultiplier = data.CritMultiplier,
                    KnockbackForce = data.KnockbackForce,
                    Type = data.Type
                };

                // 거리 기반 감쇠
                if (data.DistanceFalloff)
                {
                    var distance = Vector3.Distance(center, col.transform.position);
                    var falloff = 1f - (distance / radius);
                    modifiedData.BaseDamage *= Mathf.Max(0.2f, falloff);
                }

                var result = ApplyDamage(source, target, modifiedData);
                results.Add(result);
            }

            return results;
        }
    }
}
