using System;
using TriInspector;
using UnityEngine;

namespace PointNSheep.BakuEngine.Utils {
    public class BakuFx : MonoBehaviour {
        public Action Finished;
        public bool destroyOnFinished = true;
        [ShowIf(nameof(destroyOnFinished))]
        public float destroyDelay = 0;
        [SerializeField] private String fxTag = ""; // tirar isso

        private bool hasFinished;
        private bool destroyTriggered;

        public string Tag { get => fxTag; set => fxTag = value; }

        public void Finish() {
            if (hasFinished) {
                Debug.LogWarning("Fx has already finished. Ignoring", gameObject);
                return;
            }

            hasFinished = true;
            Finished?.Invoke();
            
            if (!destroyTriggered && destroyOnFinished) {
                destroyTriggered = true;
                Destroy(gameObject, destroyDelay);
            }
        }

        private void OnDestroy() {
            destroyTriggered = true;
            if(!hasFinished)
                Finish();
        }

    }
}
