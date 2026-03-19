using UnityEngine;

namespace GenreFramework.ActionTD
{
    [CreateAssetMenu(fileName = "DamageSystemSettings",
        menuName = "NetcodeFramework/ActionTD/DamageSystemSettings")]
    public class DamageSystemSettings : ScriptableObject
    {
        [Header("=== Camera Feedback ===")]
        [Tooltip("피격 시 카메라 흔들림 활성화")]
        [SerializeField] private bool enableHitShake = true;

        [Tooltip("일반 피격 흔들림 강도")]
        [SerializeField] private float hitShakeIntensity = 0.2f;

        [Tooltip("킬 시 흔들림 강도")]
        [SerializeField] private float killShakeIntensity = 0.4f;

        [Header("=== Damage Numbers ===")]
        [Tooltip("데미지 숫자 표시 여부")]
        [SerializeField] private bool showDamageNumbers = true;

        [Tooltip("데미지 숫자 프리팹")]
        [SerializeField] private GameObject damageNumberPrefab;

        [Header("=== Knockback ===")]
        [Tooltip("글로벌 넉백 배율")]
        [SerializeField] private float globalKnockbackMultiplier = 1f;

        [Header("=== Debug ===")]
        [SerializeField] private bool enableDebugLog = false;

        public bool EnableHitShake => enableHitShake;
        public float HitShakeIntensity => hitShakeIntensity;
        public float KillShakeIntensity => killShakeIntensity;
        public bool ShowDamageNumbers => showDamageNumbers;
        public GameObject DamageNumberPrefab => damageNumberPrefab;
        public float GlobalKnockbackMultiplier => globalKnockbackMultiplier;
        public bool EnableDebugLog => enableDebugLog;
    }
}
