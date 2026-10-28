using System;
using PointNSheep.BakuEngine.UI;
using PointNSheep.BakuEngine.UI.Bars;
using UnityEngine;

namespace PointNSheep.BakuEngine.Utils {
    [Serializable]
    public class DiscreteBarScaler : IScaler {
        public DiscreteBar target;
        public float ratio = 1;
        public void Refresh(float value) {
            target.SetValue(Mathf.FloorToInt(value / ratio));
        }
    }
    
    [Serializable]
    public class DiscreteBarBuilder : IScaler {
        public DiscreteBar target;
        public float ratio = 1;
        public void Refresh(float value) {
            target.Build((int)(value * ratio), (int)(value * ratio));
        }
    }
}
