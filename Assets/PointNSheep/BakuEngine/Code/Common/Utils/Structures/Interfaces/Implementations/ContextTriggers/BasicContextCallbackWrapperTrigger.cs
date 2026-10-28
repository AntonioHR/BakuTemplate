using System;
using UnityEngine;

namespace PointNSheep.BakuEngine.Utils {
    public class BasicContextCallbackWrapperTrigger : ContextCallbackTrigger {
        [SerializeReference] public ICallbackTrigger trigger;

        public override void Fire(CallbackContext context, Action callback) {
            trigger.Fire(callback);
        }
    }


}
