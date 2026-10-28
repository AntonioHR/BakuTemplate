using UnityEngine;

namespace PointNSheep.BakuEngine.Utils {
    public struct IntervalTimer
    {
        private float nextTime;

        public readonly float intervalBase;
        private readonly bool useUnscaledTime;

        private float currentTime => useUnscaledTime? Time.realtimeSinceStartup : Time.time;

        private IntervalTimer(float intervalBase, bool useUnscaledTime) {
            this.intervalBase = intervalBase;
            this.useUnscaledTime = useUnscaledTime;
            this.nextTime = 0;
        }

        public bool Check(float? nextIntervalOverride = null) {
            if (Available) {
                OnTriggered(nextIntervalOverride);
                return true;
            } else
                return false;
        }

        public bool Available => currentTime >= nextTime;
        public void OnTriggered(float? timeOverride = null, bool includeRemainder = false) {
            if (includeRemainder) {
                nextTime += timeOverride ?? intervalBase;
            } else
                nextTime = currentTime + (timeOverride ?? intervalBase);
        }
        public void ResetToAvailable() => nextTime = currentTime;

        public void ResetToDelay(float delay)
        {
            nextTime = currentTime + delay;
        }

        public static IntervalTimer CreateAvailable(float intervalBase, bool useUnscaledTime = false) {
            var result = new IntervalTimer(intervalBase, useUnscaledTime);
            result.ResetToAvailable();
            return result;
        }
    }
}
