using System;
using PointNSheep.BakuEngine.Combat.BulletSystem.Core;

namespace PointNSheep.BakuEngine.Combat.BulletSystem.Utils.ShotMods
{
    [Serializable]
    public class AddTagsMod : IShotModifier {
        public string[] tags;
        

        public void BeforePrepare(ShotContext context) {
            foreach (var tag in tags)
            {
                context.tags.Add(tag);
            }
        }
        public void AfterPrepare(ShotContext context) {
        }
    }
}