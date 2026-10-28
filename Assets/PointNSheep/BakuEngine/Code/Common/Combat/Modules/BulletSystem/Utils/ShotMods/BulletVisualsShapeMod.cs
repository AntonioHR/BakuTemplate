using System;
using PointNSheep.BakuEngine.Combat.BulletSystem.Core;
using PointNSheep.BakuEngine.Combat.CombatStats.BulletBehaviours;

namespace PointNSheep.BakuEngine.Combat.BulletSystem.Utils.ShotMods {
    [Serializable]
    public class BulletVisualsShapeMod : IShotModifier {
        public BulletShapeAsset shape;
        

        public void BeforePrepare(ShotContext context) {
            context.defaultVisuals.shape = shape;
        }
        public void AfterPrepare(ShotContext context) {
        }
    }
}
