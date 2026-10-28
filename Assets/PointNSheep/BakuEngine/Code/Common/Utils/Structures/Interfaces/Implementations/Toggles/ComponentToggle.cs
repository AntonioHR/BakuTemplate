using System;
using UnityEngine;

namespace PointNSheep.BakuEngine.Utils {
    [Serializable]
    public class ComponentToggle : IToggle {
        public bool invert;
        public Behaviour[] targets;
        public Renderer[] rendererTargets;
        public void SetOn(bool value) {
            foreach (var t in targets) {
                t.enabled = value ^ invert;
            }
            foreach (var t in rendererTargets) {
                t.enabled = value ^ invert;
            }
        }
    }
}
