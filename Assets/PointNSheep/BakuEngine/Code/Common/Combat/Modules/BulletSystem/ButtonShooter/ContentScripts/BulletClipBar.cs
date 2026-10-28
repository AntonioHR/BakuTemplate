using PointNSheep.BakuEngine.UI;
using PointNSheep.BakuEngine.UI.Bars;
using UnityEngine;
using UnityEngine.UI;

namespace PointNSheep.BakuEngine.Combat.BulletSystem.ButtonShooter {
    public class BulletClipBar : MonoBehaviour {
        #region Serialized Fields

        public ButtonShooterStatus status;
        public DiscreteBar bar;
        public GameObject reloadBar;
        public Image reloadBarFill;

        #endregion
        #region Event Functions

        private void Start() {
            status.WeaponChanged += OnWeaponChanged;
            status.Reloader.ReloadingChanged += OnReloadingChanged;
            OnWeaponChanged();
        }
        private void Update() {
            if (reloadBarFill.isActiveAndEnabled) {
                reloadBarFill.fillAmount = status.Reloader.ReloadAlpha;
            }
        }
        private void OnDestroy() {
            if (status != null) {
                status.WeaponChanged -= OnWeaponChanged;
                
                if(status.Reloader != null)
                    status.Reloader.ReloadingChanged -= OnReloadingChanged;
            }
        }

        #endregion
        private void OnWeaponChanged() {
            bar.Build(status.clip.ammo, status.clip.capacity);
            status.clip.AmmoChanged += RefreshBar;
            OnReloadingChanged(status.Reloader);
        }
        private void OnReloadingChanged(ClipReloader obj) {
            bar.gameObject.SetActive(!obj.IsReloading);
            reloadBar.gameObject.SetActive(obj.IsReloading);
        }
        private void RefreshBar(BulletClip clip) {
            bar.SetValue(clip.ammo);
        }
    }
}
