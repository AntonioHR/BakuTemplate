using System;
using PointNSheep.BakuEngine.Blackboards;
using PointNSheep.BakuEngine.Utils;
using UnityEngine;

namespace PointNSheep.BakuEngine.Combat.ObjectBlackboard {
    
    [Serializable]
    public class AddBehavioursToBlackboard : IBehaviour<BlackboardComponent> {
        public MonoBehaviour[] behaviours;
        public IdEntry[] idBehaviours;
        public void Init(BlackboardComponent target) {
            foreach (var b in behaviours) {
                target.Blackboard.SetByType(b, b.GetType());
                
            }
            foreach (var b in idBehaviours) {
                target.Blackboard[b.id] = b.behaviour;

            }
        }

        [Serializable]
        public class IdEntry {
            public string id;
            public MonoBehaviour behaviour;
        }
    }


}
