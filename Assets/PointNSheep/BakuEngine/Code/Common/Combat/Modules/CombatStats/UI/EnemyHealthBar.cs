using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace PointNSheep.BakuEngine.Combat.CombatStats
{
    public class EnemyHealthBar : MonoBehaviour {
        public Health health;
        public Image fill;

        public bool hideOnDeath = true;
        public bool showHealthBarOnlyOnHit = true;

        [SerializeField] 
        private RectTransform _rectTransformToScale;
        [SerializeField] 
        private float _minWidthSize = 76f;
        [SerializeField]
        private float _maxWidthSize = 176f;
        [SerializeField]
        private float healthBarHideTimeLength = 5.0f;

        private float _minEnemyHealth = 8f;
        private float _maxEnemyHealth = 60f;

        private bool healthBarVisible = false;
        private Coroutine hideHealthBarCoroutine; 
        private Canvas canvas;

        private void Start() {
            canvas = GetComponentInParent<Canvas>();
            health.Changed += OnHealthChanged;
            ScaleEnemyHPBar();
            Refresh();

            if (!showHealthBarOnlyOnHit)
                ToggleShowHealthBar(true);
            else
                ToggleShowHealthBar(false);
        }

        private void OnHealthChanged(Health _, int delta) {
            Refresh();
        }

        private void ScaleEnemyHPBar() {
            if (_rectTransformToScale == null) return;

            float hpRatio = Mathf.InverseLerp(_minEnemyHealth, _maxEnemyHealth, health.Max);
            float newWidth = Mathf.Lerp(_minWidthSize, _maxWidthSize, hpRatio);

            Vector2 size = _rectTransformToScale.sizeDelta;
            size.x = newWidth;
            _rectTransformToScale.sizeDelta = size;
        }

        private void Refresh() {
            fill.fillAmount = health.CurrentAlpha;

            if (hideOnDeath) {
                gameObject.SetActive(health.IsAlive);
            }

            ToggleShowHealthBar(true);

            if (hideHealthBarCoroutine != null) {
                StopCoroutine(hideHealthBarCoroutine);
            }
            hideHealthBarCoroutine = StartCoroutine(HideHealthBar());
        }

        private void ToggleShowHealthBar(bool toggle) {
            if (canvas != null) {
                canvas.enabled = toggle;
                healthBarVisible = toggle;
            } else {
                Debug.LogError("HealthBar Canvas não foi atribuído.");
            }
        }

        private IEnumerator HideHealthBar() {
            if (healthBarVisible && showHealthBarOnlyOnHit) {
                yield return new WaitForSeconds(healthBarHideTimeLength);
                ToggleShowHealthBar(false);
            }
        }
    }
}