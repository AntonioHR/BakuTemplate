using System;
using PointNSheep.BakuEngine.Utils;
using UnityEngine;

namespace PointNSheep.BakuEngine.Blackboards {
    public class BlackboardComponent : MonoBehaviour {

        [SerializeReference]
        private IBehaviour<BlackboardComponent>[] behavours = Array.Empty<IBehaviour<BlackboardComponent>>();
        private void Awake() {
            Initialize();
        }

        public void Initialize()
        {
            if (_initialized) return;
            
            _initialized = true;
            behavours.InitBehaviours(this);
        }
        public readonly Blackboard Blackboard = new Blackboard();
        private bool _initialized;

        public object this[string id] {
            get => Blackboard[id];
            set => Blackboard[id] = value;
        }

        public T Get<T>(string id) => (T)this[id];
    }

}
