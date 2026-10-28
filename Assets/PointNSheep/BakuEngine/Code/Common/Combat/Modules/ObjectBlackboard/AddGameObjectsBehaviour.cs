using System;
using PointNSheep.BakuEngine.Blackboards;
using PointNSheep.BakuEngine.Utils;
using UnityEngine;

namespace PointNSheep.BakuEngine.Combat.ObjectBlackboard {
    [Serializable]
    public class AddGameObjectsBehaviour : IBehaviour<BlackboardComponent> {
        public Entry[] entries;
        public void Init(BlackboardComponent target) {
            foreach (var e in entries) {
                target.Blackboard.Add(e.id, e.value);    
            }
        }

        [Serializable]
        public class Entry {
            public string id;
            public GameObject value;
        }
    }
}
