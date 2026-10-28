using System;
using PointNSheep.BakuEngine.Combat.BulletSystem.Core;

namespace PointNSheep.BakuEngine.Combat.BulletSystem.Utils.ShotMods {
    [Serializable]
    public class BulletVisualsMod : IShotModifier {
        public BulletVisuals visuals  = BulletVisuals.Default;

        public void BeforePrepare(ShotContext context) {
            context.defaultVisuals = visuals;
        }
        public void AfterPrepare(ShotContext context) {
        }
    }

}
