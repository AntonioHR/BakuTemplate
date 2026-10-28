using System;
using PointNSheep.BakuEngine.FloatingMessage;
using PointNSheep.BakuEngine.Interactables;

namespace PointNSheep.BakuEngine.Combat.BulletSystem.ButtonShooter {
    public class ButtonShooterWeaponPickup : ObjectTrigger<ButtonShooterStatus> {

        public ButtonShootWeapon weapon;
        
        protected override void OnTriggered(ButtonShooterStatus shooter) {
            shooter.Weapon = weapon;
            
            //TODO Dependency Injection Integration
            throw new NotImplementedException();
            // FloatingMessageManager.Instance.SpawnMessage($"Picked up {weapon.name}", shooter.transform);
        }
    }


}
