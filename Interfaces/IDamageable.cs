using UnityEngine;

namespace GenreFramework.ActionTD
{
    public interface IDamageable
    {
        float CurrentHealth { get; }
        float MaxHealth { get; }
        bool IsAlive { get; }
        Team Team { get; }
        Transform Transform { get; }
        void TakeDamage(float damage, Vector3 hitPoint, Vector3 knockback);
        void Die();
    }
}
