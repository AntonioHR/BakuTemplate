using System;
using PointNSheep.BakuEngine.FloatingMessage;
using PointNSheep.BakuEngine.Utils;
using PointNSheep.BakuEngine.Wait;

namespace PointNSheep.BakuEngine.Combat.BulletSystem.ButtonShooter {
    public class GiveWeaponContextTrigger : ContextCallbackTrigger {
        public ButtonShootWeapon weapon;
        public override void Fire(CallbackContext context, Action callback) {
            var shooter = context.target.GetComponent<ButtonShooterStatus>();
            shooter.Weapon = weapon;
            
            //TODO Dependency Injection Integration
            throw new NotImplementedException();
            // FloatingMessageManager.Instance.SpawnMessage($"Changed shot to {weapon.displayName}", shooter.transform);
            
            AsyncWait.OneFrameThenDo(callback);
        }
    }
}
