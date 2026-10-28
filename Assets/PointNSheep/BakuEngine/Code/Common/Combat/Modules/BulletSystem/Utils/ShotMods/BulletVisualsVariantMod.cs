using System;
using PointNSheep.BakuEngine.Combat.BulletSystem.Core;

namespace PointNSheep.BakuEngine.Combat.BulletSystem.Utils.ShotMods {
    [Serializable]
    public class BulletVisualsVariantMod : IShotModifier {
        public int variant;
        

        public void BeforePrepare(ShotContext context) {
            context.defaultVisuals.spriteShapeVariant = variant;
        }
        public void AfterPrepare(ShotContext context) {
        }
    }


}
