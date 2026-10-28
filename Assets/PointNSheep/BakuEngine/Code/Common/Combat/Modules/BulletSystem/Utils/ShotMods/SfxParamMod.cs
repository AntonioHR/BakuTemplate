using System;
using PointNSheep.BakuEngine.Combat.BulletSystem.Core;

namespace PointNSheep.BakuEngine.Combat.BulletSystem.Utils.ShotMods {
    [Serializable]
    public class SfxParamMod : IShotModifier {
        public string id;
        public int value;
        

        public void BeforePrepare(ShotContext context) {
        }
        public void AfterPrepare(ShotContext context) {
            context.defaultSfx.paramId = id;
            context.defaultSfx.paramValue = value;
        }
    }
}
