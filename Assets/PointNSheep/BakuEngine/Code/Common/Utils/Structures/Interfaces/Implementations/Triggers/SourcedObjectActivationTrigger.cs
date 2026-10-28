using System;
using UnityEngine;

namespace PointNSheep.BakuEngine.Utils {

    [Serializable]
    public class SourcedObjectActivationTrigger : ITrigger {
        [SerializeReference]
        public IGameObjectSource source;
        public bool value;
        public void Fire() {
            source.Target.SetActive(value);
        }
    }
}
