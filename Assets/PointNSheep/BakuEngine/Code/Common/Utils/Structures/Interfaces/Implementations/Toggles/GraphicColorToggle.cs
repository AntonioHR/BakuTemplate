using System;
using UnityEngine;
using UnityEngine.UI;

namespace PointNSheep.BakuEngine.Utils {
    [Serializable]
    public class GraphicColorToggle : IToggle {
        public Graphic[] targets;
        public Color upColor = Color.white;
        public Color downColor = Color.white;
        public void SetOn(bool value) {
            foreach (var t in targets) {
                t.color = value ? upColor : downColor;
            }
        }
    }
}
