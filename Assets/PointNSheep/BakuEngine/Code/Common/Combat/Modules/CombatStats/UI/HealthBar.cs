using UnityEngine;
using UnityEngine.UI;

namespace PointNSheep.BakuEngine.Combat.CombatStats
{
    public class HealthBar : MonoBehaviour
    {
        public Health health;
        public Image fill;

        public bool hideOnDeath = true;

        private void Start()
        {
            health.Changed += OnHealthChanged;
            Refresh();
        }
        private void OnHealthChanged(Health _, int delta)
        {
            Refresh();
        }

        private void Refresh()
        {
            fill.fillAmount = health.CurrentAlpha;
        }
    }
}
