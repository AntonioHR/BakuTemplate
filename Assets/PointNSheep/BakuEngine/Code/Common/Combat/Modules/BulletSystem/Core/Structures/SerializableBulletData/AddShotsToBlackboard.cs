using System;
using PointNSheep.BakuEngine.Blackboards;
using PointNSheep.BakuEngine.Combat.BulletSystem.Core;
using PointNSheep.BakuEngine.Utils;

namespace PointNSheep.BakuEngine.Combat.ObjectBlackboard {
    [Serializable]
    public class AddShotsToBlackboard : IBehaviour<BlackboardComponent> {
        public GenericDictionary<string, ShotAsset> assets;
        public void Init(BlackboardComponent target) {
            foreach (var kvp in assets) {
                target.Blackboard[kvp.Key] = kvp.Value;
            }
        }
    }
}
