using System;
using PointNSheep.BakuEngine.Blackboards;
using PointNSheep.BakuEngine.Combat.ObjectBlackboard;
using TriInspector;
using UnityEngine;

namespace PointNSheep.BakuEngine.CharacterControls {
    public class SharedBlackboardDataLoader : MonoBehaviour {
        [SerializeReference]
        public GenericRef[] refs;
        [Required]
        public BlackboardComponent controller;

        private void Start() {
            foreach (var genericRef in refs) {
                string id = genericRef.id;
                if (string.IsNullOrEmpty(id))
                    id = genericRef.GetType().Name;
                controller.Blackboard.Add(genericRef.id, genericRef.Value);
            }
        }

        [Serializable]
        public abstract class GenericRef {
            public string id;
            public abstract object Value { get; }
        }

        public abstract class GenericRef<T> : GenericRef{
            public T value;

            public override object Value => value;
        }

        public class TransformRef : GenericRef<Transform> {
        }
        public class ComponentRef : GenericRef<Component> {
            
        }
        public class GameObjectRef : GenericRef<GameObject> {
            
        }
    }
}
