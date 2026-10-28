using System;
using PointNSheep.BakuEngine.Blackboards;
using PointNSheep.BakuEngine.Combat.ObjectBlackboard;
using PointNSheep.BakuEngine.Utils;
using TriInspector;
using UnityEngine;

namespace PointNSheep.BakuEngine.CharacterControls
{
    [Serializable]
    public class BlackboardDataSetupTrigger : ITrigger {
        [Required]
        public BlackboardComponent controller;
        [SerializeReference]
        public GenericRef[] refs;

        public void Fire()
        {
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