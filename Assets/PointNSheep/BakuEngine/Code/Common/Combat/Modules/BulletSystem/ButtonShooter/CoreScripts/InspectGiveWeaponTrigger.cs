
using System;
using PointNSheep.BakuEngine.FloatingMessage;
using PointNSheep.BakuEngine.ObjectInspection;
using PointNSheep.BakuEngine.Utils;
using UnityEngine;

namespace PointNSheep.BakuEngine.Combat.BulletSystem.ButtonShooter {
    [Serializable]
    public class GiveWeaponViaInspectTrigger : ITrigger {

        public Inspectable inspectable;
        public ButtonShootWeapon weapon;
        
        public void Fire() {
            var shooter = inspectable.Inspector.GetComponent<ButtonShooterStatus>();
            shooter.Weapon = weapon;
            //TODO Dependency Injection Integration
            throw new NotImplementedException();
            // FloatingMessageManager.Instance.SpawnMessage($"Changed shot to {weapon.displayName}", shooter.transform);
        }
    }

}
