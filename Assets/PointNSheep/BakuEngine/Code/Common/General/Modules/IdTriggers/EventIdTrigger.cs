using PointNSheep.BakuEngine.Utils;
using UnityEngine;
using UnityEngine.Events;

namespace PointNSheep.BakuEngine.IdTriggers
{
    public class EventIdTrigger : IdTriggerBase
    {
        public UnityEvent EventTrigger;
        [SerializeReference]
        private ITrigger[] customTriggers;
        public override void OnFired()
        {
            EventTrigger.Invoke();
            foreach (ITrigger t in customTriggers) {
                t.Fire();
            }
        }
    }


}