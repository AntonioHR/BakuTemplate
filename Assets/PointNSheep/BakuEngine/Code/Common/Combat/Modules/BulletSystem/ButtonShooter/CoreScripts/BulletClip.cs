using System;

namespace PointNSheep.BakuEngine.Combat.BulletSystem.ButtonShooter {
    [Serializable]
    public class BulletClip {
        public event Action<BulletClip> AmmoChanged;
        public event Action<BulletClip> Reloaded;
        public int capacity;
        public int ammo;
        public float reloadTime = .5f;

        public bool IsFull => ammo == capacity;
        public bool IsEmpty => ammo == 0;
        public bool CanSpend => !IsEmpty;
        public float AmmoAlpha => (float)ammo / capacity;

        public void SpendOne() {
            ammo--;
            AmmoChanged?.Invoke(this);
        }
        public void SpendAll() {
            this.ammo = 0;
            AmmoChanged?.Invoke(this);
        }
        public void Reload() {
            ammo = capacity;
            AmmoChanged?.Invoke(this);
            Reloaded?.Invoke(this);
        }

        public static BulletClip CreateFull(int capacity, float reloadTime) {
            return new BulletClip()
            {
                capacity = capacity,
                ammo = capacity,
                reloadTime =  reloadTime
            };
        }
        public static BulletClip CreateEmpty(int capacity, float reloadTime) {
            return new BulletClip()
            {
                capacity = capacity,
                ammo = 0
            };
        }
    }

}
