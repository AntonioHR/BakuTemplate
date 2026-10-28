using FMODUnity;
using UnityEngine;

namespace PointNSheep.BakuEngine.IdTriggers {
    [RequireComponent(typeof(StudioEventEmitter))]
    public class FmodEventIdTrigger : IdTriggerBase
    {
        private StudioEventEmitter eventEmitter;
        protected override void Awake() {
            eventEmitter = GetComponent<StudioEventEmitter>();
            base.Awake();
        }
        public override void OnFired() {
            eventEmitter.Play();
        }
    }
}
