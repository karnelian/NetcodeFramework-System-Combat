using UnityEngine;

namespace GenreFramework.ActionTD
{
    public interface IDamageSource
    {
        float BaseDamage { get; }
        Team Team { get; }
        Transform Transform { get; }
    }
}
