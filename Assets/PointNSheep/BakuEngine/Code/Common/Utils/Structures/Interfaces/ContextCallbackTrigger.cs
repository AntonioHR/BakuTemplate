using System;
using System.Collections.Generic;
using PointNSheep.BakuEngine.BakuVars;
using PointNSheep.BakuEngine.Blackboards;
using PointNSheep.BakuEngine.Combat.ObjectBlackboard;
using UnityEngine;

namespace PointNSheep.BakuEngine.Utils {
    [Serializable]
    public abstract class ContextCallbackTrigger {
        public abstract void Fire(CallbackContext context, Action callback);

        public async Awaitable FireAsync(CallbackContext context)
        {
            var acs = new AwaitableCompletionSource();
            Fire(context, acs.SetResult);
            await acs.Awaitable;
        }
    }

    public class CallbackContext {
        public readonly GameObject source;
        public readonly GameObject target;
        private Blackboard _sourceBlackboardCache;

        public Blackboard SourceBlackboard
        {
            get
            {
                if (_sourceBlackboardCache == null)
                    _sourceBlackboardCache = source.GetComponent<BlackboardComponent>().Blackboard;

                return _sourceBlackboardCache;
            }
        }
        public CallbackContext(GameObject source, GameObject target, Blackboard sourceBlackboard = null) {
            this.source = source;
            this.target = target;
            _sourceBlackboardCache = sourceBlackboard;
        }
    }
}
