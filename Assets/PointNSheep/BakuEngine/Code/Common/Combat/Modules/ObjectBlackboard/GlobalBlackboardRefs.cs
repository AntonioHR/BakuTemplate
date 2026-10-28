using System;
using PointNSheep.BakuEngine.Blackboards;

using PointNSheep.BakuEngine.Utils;
using UnityEngine;

namespace PointNSheep.BakuEngine.Combat.ObjectBlackboard {
    public class GlobalBlackboardRefs : MonoBehaviour {
        public MonoBehaviour[] typedBehaviours;
        public IdEntry<GameObject>[] gameObjects;
        public IdEntry<MonoBehaviour>[] idBehaviours;
        private void Start() {
            //TODO Find a way to do Global Scene Blackboard for Baku Actions
            throw new NotImplementedException();
            // Init(MonoScene.Current.sceneBlackboard);
        }
        public void Init(BlackboardComponent target) {
            foreach (var b in typedBehaviours) {
                target.Blackboard.SetByType(b, b.GetType());
                
            }
            foreach (var b in gameObjects) {
                target.Blackboard[b.id] = b.target;

            }
            foreach (var b in idBehaviours) {
                target.Blackboard[b.id] = b.target;

            }
        }

        [Serializable]
        public class IdEntry<T> {
            public string id;
            public T target;
        }
    }


}
