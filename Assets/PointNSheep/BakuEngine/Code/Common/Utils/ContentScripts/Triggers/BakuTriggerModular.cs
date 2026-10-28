using UnityEngine;

namespace PointNSheep.BakuEngine.Utils {
    public class BakuTriggerModular : BakuTriggerBase
    {
        [SerializeReference]
        public ITrigger[] triggers;

        protected override void OnTriggered()
        {
            foreach (var trigger in triggers) {
                trigger.Fire();
            }
        }
    }
}
