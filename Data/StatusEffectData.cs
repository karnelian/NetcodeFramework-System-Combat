namespace GenreFramework.ActionTD
{
    public enum StatusEffectType
    {
        Slow,
        DamageOverTime,
        AttackSpeedUp,
        DefenseUp,
        Stun,
        Overload,
        Poison
    }

    public enum StackBehavior { Refresh, Stack, Ignore }

    [System.Serializable]
    public class StatusEffectData
    {
        public StatusEffectType Type;
        public float Duration;
        public float Value;
        public float TickInterval;
        public float DamagePerTick;
        public StackBehavior StackBehavior;
        public int MaxStacks = 1;
    }

    public class ActiveStatusEffect
    {
        public StatusEffectData Data;
        public IDamageable Target;
        public IDamageSource Source;
        public float RemainingDuration;
        public float TickTimer;
        public int CurrentStacks;

        public bool IsExpired => Data.Duration > 0f && RemainingDuration <= 0f;
    }
}
