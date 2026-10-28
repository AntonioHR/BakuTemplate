using System;
using UnityEngine;

namespace PointNSheep.BakuEngine.Utils {
    [Serializable]
    public class ObjectActivationTrigger : ITrigger {
        public GameObject target;
        public bool value;
        public void Fire() {
            target.SetActive(value);
        }
    }
}
