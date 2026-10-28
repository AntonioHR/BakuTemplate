using System;
using FMODUnity;
using TriInspector;
using UnityEngine;
using UnityEngine.Events;

namespace PointNSheep.BakuEngine.Utils {
    [Serializable]
    public class UnityEventTrigger : ITrigger {
        public UnityEvent result;
        public void Fire() {
            result.Invoke();
        }
    }
    
    
    [Serializable]
    public class FmodEventTrigger : ITrigger {
        public EventReference result;
        public bool playAttached;
        [ShowIf(nameof(playAttached))]
        public Transform position;
        public void Fire() {
            if (position == null) {
                FMODUnity.RuntimeManager.PlayOneShot(result);
            } else {
                FMODUnity.RuntimeManager.PlayOneShotAttached(result, position.gameObject);
            }
        }
    }
}
