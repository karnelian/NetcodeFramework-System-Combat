using UnityEngine;
using TMPro;
using NetcodeFramework.PoolSystem;

namespace GenreFramework.ActionTD
{
    public class DamageNumber : MonoBehaviour, IPoolable
    {
        [SerializeField] private TMP_Text _text;
        [SerializeField] private float _floatSpeed = 1.5f;
        [SerializeField] private float _lifetime = 0.8f;
        [SerializeField] private Color _normalColor = Color.white;
        [SerializeField] private Color _critColor = Color.yellow;

        private float _timer;
        private Vector3 _startScale;

        private void Awake()
        {
            _startScale = transform.localScale;
        }

        public void Show(float damage, bool isCritical)
        {
            if (_text != null)
            {
                _text.text = damage.ToString("F0");
                _text.color = isCritical ? _critColor : _normalColor;
                _text.fontSize = isCritical ? 8f : 6f;
            }

            transform.localScale = _startScale;
            _timer = _lifetime;
        }

        private void Update()
        {
            if (_timer <= 0f) return;

            _timer -= Time.deltaTime;
            transform.position += Vector3.up * _floatSpeed * Time.deltaTime;

            // Fade out
            var ratio = _timer / _lifetime;
            transform.localScale = _startScale * ratio;

            if (_timer <= 0f)
            {
                if (PoolManager.HasInstance)
                    PoolManager.instance.Despawn("DamageNumber", gameObject);
                else
                    Destroy(gameObject);
            }
        }

        public void OnSpawn() { }
        public void OnDespawn() => _timer = 0f;
    }
}
