using System;
using PointNSheep.BakuEngine.Combat.CombatStats;
using PointNSheep.BakuEngine.Utils;

namespace PointNSheep.BakuEngine.Combat.BulletSystem.ButtonShooter {
    public class ClipReloader : IResource {
        public float ReloadAlpha => reloadTimer.CountdownAlpha ?? 1;
        public bool Loaded => reloading.Value;
        public event Action<ClipReloader> ReloadingChanged;
        private Action<bool> _resourceReloadingChanged;
        private Action<IResource> _resourceMaxChanged;
        private Action<IResource> _resourceCurrentChanged;
        public event Action<ClipReloader> clipChanged;
        public bool IsReloading => this.reloading.Value;
        
        private Timer reloadTimer;
        private Observable<bool> reloading;
        private BulletClip clip;
        private Action reloadCallback;

        public ClipReloader(bool loaded, BulletClip clip) {
            this.clip = clip;
            this.reloading = new Observable<bool>(loaded, OnLoadedChanged);
            this.reloadTimer = Timer.CreateStopped();
        }
        private void OnLoadedChanged(bool previousvalue, bool newvalue) {
            if (!newvalue) {
                clip.Reload();
            }

            ReloadingChanged?.Invoke(this);
            _resourceReloadingChanged?.Invoke(newvalue);
            if (!newvalue) {
                var temp = reloadCallback;
                reloadCallback = null;
                temp?.Invoke();
            }
        }
        public void CheckReload() {
            if(!IsReloading && clip.IsEmpty)
                BeginReload();
        }
        public void BeginReload(float? timeOverride = null, Action callback = null) {
            reloadCallback = callback;
            reloadTimer.StartCountdown(timeOverride ?? clip.reloadTime);
            reloading.Value = true;
        }
        public void Update() {
            reloading.Value = !reloadTimer.CountdownOver;
        }
        public void SetToClip(BulletClip clip, bool loaded = false) {
            this.clip = clip;
            this.reloadTimer.ClearAndStop();
            if(loaded)
                clip.Reload();
            clipChanged?.Invoke(this);
            _resourceMaxChanged?.Invoke(this);
        }


        #region IResource Implementation
        
        float IResource.Fill => clip.ammo / (float)clip.capacity;
        event Action<bool> IResource.ReloadChanged {
            add => _resourceReloadingChanged += value;
            remove => _resourceReloadingChanged -= value;
        }
        event Action<IResource> IResource.MaxChanged {
            add => _resourceMaxChanged += value;
            remove => _resourceMaxChanged -= value;
        }
        event Action<IResource> IResource.CurrentChanged {
            add => _resourceCurrentChanged += value;
            remove => _resourceCurrentChanged -= value;
        }
        float IResource.Max => clip.capacity;
        float IResource.Current => clip.ammo;
        bool IResource.IsOnInfiniteMode => false;

        #endregion

    }
}
