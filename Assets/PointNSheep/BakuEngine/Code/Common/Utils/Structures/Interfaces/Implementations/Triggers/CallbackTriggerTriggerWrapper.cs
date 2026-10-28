using UnityEngine;

namespace PointNSheep.BakuEngine.Utils {
    public class CallbackTriggerTriggerWrapper : ITrigger {
        [SerializeReference] public ICallbackTrigger trigger;
        public void Fire() {
            trigger.Fire(() => { });
        }
    }
}
