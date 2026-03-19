using UnityEngine;

namespace GenreFramework.ActionTD
{
    public enum Team { Player, Enemy, Neutral }
    public enum DamageType { Physical, Magnetic, Explosive }

    [System.Serializable]
    public class DamageData
    {
        public float BaseDamage;
        public float CritChance;
        public float CritMultiplier = 2f;
        public float KnockbackForce;
        public bool DistanceFalloff;
        public DamageType Type;
    }

    public struct DamageResult
    {
        public float FinalDamage;
        public bool IsCritical;
        public bool IsKill;
        public Vector3 HitPoint;
    }
}
