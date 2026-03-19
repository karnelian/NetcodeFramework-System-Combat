namespace GenreFramework.ActionTD
{
    public interface IStatusEffectable
    {
        void OnEffectApplied(StatusEffectData data);
        void OnEffectRemoved(StatusEffectType type);
        float GetStatModifier(StatusEffectType type);
    }
}
