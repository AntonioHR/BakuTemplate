using System;
using PointNSheep.BakuEngine.Utils;
using TriInspector;
using UnityEngine;

namespace PointNSheep.BakuEngine.Utils {
    [Serializable]
    public class RectTransformInfiniteScaler : IScaler {
        public RectTransform[] targets;
        public RectTransform.Axis axis = RectTransform.Axis.Horizontal;
        public float baseSize = 85;
        public float baseValue = 3;
        public float increaseRate = 17;
        public bool discrete = false;
        [ShowIf(nameof(discrete))]
        public float discreteJumpSize = 1;
        public void Refresh(float value) {
            Debug.Assert(value >= baseValue);
            var increase = value - baseValue;
            if (discrete) {
                increase = Mathf.FloorToInt(increase / discreteJumpSize);
            }
            foreach (var t in targets) {
                t.SetSizeWithCurrentAnchors(axis, baseSize + increaseRate * increase);
            }
        }
    }
}