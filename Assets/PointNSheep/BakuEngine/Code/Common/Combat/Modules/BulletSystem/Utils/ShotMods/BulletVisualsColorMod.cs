using System;
using PointNSheep.BakuEngine.Combat.BulletSystem.Core;

namespace PointNSheep.BakuEngine.Combat.BulletSystem.Utils.ShotMods {
    [Serializable]
    public class BulletVisualsColorMod : IShotModifier {
        public BulletVisuals visuals = BulletVisuals.Default;
        public bool overrideMain;
        public bool overrideSecondary;
        

        public void BeforePrepare(ShotContext context) {
            if (overrideMain)
                context.defaultVisuals.mainColor = visuals.mainColor;
            
            if (overrideSecondary)
                context.defaultVisuals.mainColor = visuals.secondaryColor;
        }
        public void AfterPrepare(ShotContext context) {
        }
    }


}
