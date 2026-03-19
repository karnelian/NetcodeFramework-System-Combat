using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using NetcodeFramework.Shared;
using NetcodeFramework.EventSystem;

namespace GenreFramework.ActionTD
{
    public class StatusEffectManager : MonoSingleton<StatusEffectManager>, IManagerInitializable
    {
        private readonly Dictionary<IDamageable, List<ActiveStatusEffect>> _activeEffects = new();
        private readonly List<ActiveStatusEffect> _toRemove = new();

        private bool _isInitialized;

        public void Initialize()
        {
            if (_isInitialized) return;
            _isInitialized = true;
            Debug.Log($"[{GetType().Name}] Initialized");
        }

        public void ApplyEffect(IDamageable target, StatusEffectData data, IDamageSource source = null)
        {
            if (target == null || !target.IsAlive) return;

            if (!_activeEffects.TryGetValue(target, out var effects))
            {
                effects = new List<ActiveStatusEffect>();
                _activeEffects[target] = effects;
            }

            var existing = effects.FirstOrDefault(e => e.Data.Type == data.Type);

            if (existing != null)
            {
                switch (data.StackBehavior)
                {
                    case StackBehavior.Refresh:
                        existing.RemainingDuration = data.Duration;
                        existing.Data = data;
                        return;
                    case StackBehavior.Stack:
                        if (existing.CurrentStacks < data.MaxStacks)
                        {
                            existing.CurrentStacks++;
                            existing.RemainingDuration = data.Duration;
                        }
                        return;
                    case StackBehavior.Ignore:
                        return;
                }
            }

            var activeEffect = new ActiveStatusEffect
            {
                Data = data,
                Target = target,
                Source = source,
                RemainingDuration = data.Duration,
                TickTimer = data.TickInterval,
                CurrentStacks = 1
            };

            effects.Add(activeEffect);

            // IStatusEffectable 알림
            var effectable = target.Transform?.GetComponent<IStatusEffectable>();
            effectable?.OnEffectApplied(data);

            if (EventBus.HasInstance)
            {
                EventBus.instance.Publish(new StatusEffectAppliedEvent
                {
                    Target = target,
                    Effect = data
                });
            }
        }

        public void RemoveEffect(IDamageable target, StatusEffectType type)
        {
            if (!_activeEffects.TryGetValue(target, out var effects)) return;

            var effect = effects.FirstOrDefault(e => e.Data.Type == type);
            if (effect == null) return;

            effects.Remove(effect);

            var effectable = target.Transform?.GetComponent<IStatusEffectable>();
            effectable?.OnEffectRemoved(type);

            if (EventBus.HasInstance)
            {
                EventBus.instance.Publish(new StatusEffectExpiredEvent
                {
                    Target = target,
                    Type = type
                });
            }
        }

        public bool HasEffect(IDamageable target, StatusEffectType type)
        {
            if (!_activeEffects.TryGetValue(target, out var effects)) return false;
            return effects.Any(e => e.Data.Type == type);
        }

        public List<ActiveStatusEffect> GetActiveEffects(IDamageable target)
        {
            if (!_activeEffects.TryGetValue(target, out var effects))
                return new List<ActiveStatusEffect>();
            return new List<ActiveStatusEffect>(effects);
        }

        private void Update()
        {
            _toRemove.Clear();

            foreach (var pair in _activeEffects)
            {
                var target = pair.Key;
                var effects = pair.Value;

                for (var i = effects.Count - 1; i >= 0; i--)
                {
                    var effect = effects[i];

                    // 대상 사망 체크
                    if (!target.IsAlive)
                    {
                        effects.RemoveAt(i);
                        continue;
                    }

                    // 지속시간 업데이트 (Duration < 0이면 무한)
                    if (effect.Data.Duration > 0f)
                    {
                        effect.RemainingDuration -= Time.deltaTime;
                        if (effect.IsExpired)
                        {
                            _toRemove.Add(effect);
                            effects.RemoveAt(i);
                            continue;
                        }
                    }

                    // DoT 틱 처리
                    if (effect.Data.DamagePerTick > 0f && effect.Data.TickInterval > 0f)
                    {
                        effect.TickTimer -= Time.deltaTime;
                        if (effect.TickTimer <= 0f)
                        {
                            effect.TickTimer = effect.Data.TickInterval;
                            target.TakeDamage(
                                effect.Data.DamagePerTick * effect.CurrentStacks,
                                target.Transform.position,
                                Vector3.zero);
                        }
                    }
                }
            }

            // 만료 이벤트 발행
            foreach (var effect in _toRemove)
            {
                var effectable = effect.Target.Transform?.GetComponent<IStatusEffectable>();
                effectable?.OnEffectRemoved(effect.Data.Type);

                if (EventBus.HasInstance)
                {
                    EventBus.instance.Publish(new StatusEffectExpiredEvent
                    {
                        Target = effect.Target,
                        Type = effect.Data.Type
                    });
                }
            }
        }

        public void ClearAllEffects()
        {
            _activeEffects.Clear();
        }

        public void ClearEffectsFor(IDamageable target)
        {
            _activeEffects.Remove(target);
        }
    }
}
