using System;
using UnityEngine;
using Object = UnityEngine.Object;

namespace PointNSheep.BakuEngine.Utils {
    public class PlayFxContextTrigger : ContextCallbackTrigger {
        [SerializeReference] public BakuFx prefab;

        public override void Fire(CallbackContext context, Action callback) {
            var pos = context.source.transform.position;

            var instance = Object.Instantiate(prefab);
            instance.transform.position = pos;

            instance.Finished += callback;
        }
    }
}
