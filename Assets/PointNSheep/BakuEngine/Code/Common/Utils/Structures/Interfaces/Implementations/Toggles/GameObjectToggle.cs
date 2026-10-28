using System;
using UnityEngine;

namespace PointNSheep.BakuEngine.Utils {
    [Serializable]
    public class GameObjectToggle : IToggle {
        public bool invert;
        public GameObject[] targets;
        public GameObject[] targetsInverted;
        public void SetOn(bool value) {
            foreach (var t in targets) {
                if(t != null)
                    t.SetActive(value ^ invert);
            }
            foreach (var t in targetsInverted) {
                if(t != null)
                    t.SetActive(!value ^ invert);
            }
        }
    }

}
