using System;
using PointNSheep.BakuEngine.Utils;

namespace PointNSheep.BakuEngine.ObjectInspection {
    [Serializable]
    public abstract class InspectTriggerBase<T> : ITrigger {
        public Inspectable inspectable;

        public abstract void Fire(T target);
        public void Fire() {
            Fire(inspectable.Inspector.GetComponent<T>());
        }
    }
}
