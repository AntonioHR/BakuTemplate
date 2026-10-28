using System;

namespace PointNSheep.Common.Utils {
    
    [Serializable]
    public abstract class StatMod {
        public int priority;
        public abstract float ApplyTo(float v);
    }
    

    [Serializable]
    public class AdditiveStatMod : StatMod {
        public float value;

        public override float ApplyTo(float v) {
            return v + value;
        }
    }
    [Serializable]
    public class MultiplicativeStatMod : StatMod {
        public float value;

        public override float ApplyTo(float v) {
            return v * value;
        }
    }
    [Serializable]
    public class OverridingStatMod : StatMod {
        public float value;

        public override float ApplyTo(float v) {
            return value;
        }
    }
}
