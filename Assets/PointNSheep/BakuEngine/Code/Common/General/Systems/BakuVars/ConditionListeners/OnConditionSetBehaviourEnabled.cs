using UnityEngine;

namespace PointNSheep.BakuEngine.BakuVars
{
    public class OnConditionSetBehaviourEnabled : ConditionListenerBase
    {
        public Behaviour[] targets;

        protected override void OnIsDown(bool isFirstTime = false)
        {
            SetToggle(false);
        }

        protected override void OnIsUp(bool isFirstTime = false)
        {
            SetToggle(true);
        }

        private void SetToggle(bool value)
        {
            foreach (var t in targets)
            {
                t.enabled = value;
            }
        }
    }

}