using PointNSheep.BakuEngine.Combat.BulletSystem.Core;
using PointNSheep.BakuEngine.Utils;
using TriInspector;
using UnityEngine;

namespace PointNSheep.BakuEngine.Combat.BulletSystem.Utils {
    public class ShootTrigger : BakuTriggerBase {
        
        [TriInspector.InfoBox("Shooter found from self or parent if null", TriMessageType.Info, nameof(_HasNullShooter))]
        public BulletShooter shooter;
        [SerializeReference]
        public IShot shot;
        [SerializeReference]
        public IShootDirectionSource shootDirectionSource;
        protected override void OnAwake() {
            if (shooter == null)
                shooter = GetComponentInParent<BulletShooter>();
        }
        protected override void OnTriggered() {
            shooter.Shoot(shot, shootDirectionSource.GetDirection(shooter));
        }

        private bool _HasNullShooter => shooter == null;
    }


}
