using UnityEngine.Events;

namespace PointNSheep.BakuEngine.BakuVars
{
    public class OnConditionFireCallbacks : ConditionListenerBase
    {
        public UnityEvent Up;
        public UnityEvent Down;

        public bool ignoreDownOnFirstTime = false;

        protected override void OnIsDown(bool isFirstTime = false)
        {
            if (isFirstTime && ignoreDownOnFirstTime)
                return;

            Down?.Invoke();
        }

        protected override void OnIsUp(bool isFirstTime = false)
        {
            Up?.Invoke();
        }

    }
}