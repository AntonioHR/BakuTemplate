using PointNSheep.BakuEngine.Utils;
using UnityEngine;
using UnityEngine.Events;

namespace PointNSheep.BakuEngine.IdTriggers {
    public class IdTriggerTriggerProvider : IdTriggerBase , ITriggerProvider
    {
        public UnityEvent EventTrigger;
        public override void OnFired()
        {
            Debug.Log($"Fired Trigger Provider Trigger ({gameObject.name})", gameObject);
            EventTrigger.Invoke();
        }
        public UnityEvent Trigger => EventTrigger;
    }
}
