using UnityEngine.Events;

namespace PointNSheep.BakuEngine.Utils
{
    public class BakuTriggerGeneric : BakuTriggerBase
    {
        public UnityEvent onTriggeredEvent;

        protected override void OnTriggered()
        {
            onTriggeredEvent.Invoke();
        }
    }

}