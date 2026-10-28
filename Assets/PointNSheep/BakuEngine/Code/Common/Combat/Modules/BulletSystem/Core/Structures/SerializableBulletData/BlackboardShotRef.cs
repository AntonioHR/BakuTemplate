using System.Collections.Generic;
using UnityEngine;

namespace PointNSheep.BakuEngine.Combat.BulletSystem.Core {
    public class BlackboardShotRef : IShot {
        [SerializeField] private string id;
        public void PrepareShot(ShotContext context) {
            var shot = (IShot)context.shooter.Blackboard[id];
            shot.PrepareShot(context);
        }
        public float EffectivenessEstimateSum => 0;
        public float DamageEstimate => 0;
        public bool DisableDefaultFx => true;
        public IEnumerable<IShotModifier> GetShotMods(ShotContext context){
            var shot = (IShot)context.shooter.Blackboard[id];
            return shot.GetShotMods(context);
        }
    }
}
