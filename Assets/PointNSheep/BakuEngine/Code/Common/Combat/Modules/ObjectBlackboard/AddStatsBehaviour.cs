using System;
using PointNSheep.BakuEngine.Blackboards;
using PointNSheep.BakuEngine.Combat.Hittables;
using PointNSheep.BakuEngine.Utils;
using PointNSheep.Common.Utils;

namespace PointNSheep.BakuEngine.Combat.ObjectBlackboard {
    [Serializable]
    public class AddStatsBehaviour : IBehaviour<BlackboardComponent> {
        public Entry[] entries;
        public void Init(BlackboardComponent target) {
            foreach (var e in entries) {
                target.Blackboard.Add(e.id, new StatVariable(e.baseValue));    
            }
        }

        [Serializable]
        public class Entry {
            public string id;
            public float baseValue;
        }
    }

}
