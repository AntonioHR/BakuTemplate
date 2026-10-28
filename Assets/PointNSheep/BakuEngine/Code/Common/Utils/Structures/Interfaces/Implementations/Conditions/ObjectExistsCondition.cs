using System;
using UnityEngine;

namespace PointNSheep.BakuEngine.Utils.Implementations.Conditions {
    [Serializable]
    public class ObjectExistsCondition : IConditionCheck {

        public bool exists = true;
        public GameObject target;
        public bool Perform() {
            return (target != null) == exists;
        }
    }
}
