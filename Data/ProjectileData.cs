using UnityEngine;

namespace GenreFramework.ActionTD
{
    [System.Serializable]
    public class ProjectileData
    {
        public string PoolKey;
        public GameObject Prefab;
        public float Speed = 15f;    // #3/#12: 20→15 (궤적 가시성 + 필드 잔존 방지)
        public float MaxLifetime = 5f;
        public bool IsPiercing;
        public int MaxPierceCount = 1;
        public DamageData DamageData;
        public StatusEffectData StatusEffect;

        [Header("=== AoE ===")]
        [Tooltip("착탄 시 범위 폭발 반경 (m). 0이면 AoE 없음.")]
        public float SplashRadius;

        [Tooltip("AoE 폭발 VFX 풀 키. 비어있으면 VFX 없음.")]
        public string SplashVfxPoolKey;

        [Tooltip("AoE 폭발 VFX 프리팹 (PoolManager fallback용).")]
        public GameObject SplashVfxPrefab;

        [Header("=== Piercing ===")]
        [Tooltip("관통 가능 적 수 (0 = 관통 없음). IsPiercing=true 상태에서 이 값 사용.")]
        public int PiercingCount;
    }
}
