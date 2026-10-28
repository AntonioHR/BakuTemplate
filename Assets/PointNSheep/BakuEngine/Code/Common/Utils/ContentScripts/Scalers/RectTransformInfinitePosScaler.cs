using System;
using PointNSheep.BakuEngine.Utils;
using TriInspector;
using UnityEngine;

namespace PointNSheep.BakuEngine.Utils {
    [Serializable]
    public class RectTransformInfinitePosScaler : IScaler {
        public RectTransform[] targets;
        public RectTransform.Axis axis = RectTransform.Axis.Horizontal;
        public float basePos = 85;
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
                var pos = t.anchoredPosition;
                switch (axis) {

                    case RectTransform.Axis.Horizontal:
                        pos = pos.WithX(basePos + increase * increaseRate);
                        break;
                    case RectTransform.Axis.Vertical:
                        pos = pos.WithY(basePos + increase * increaseRate);
                        break;
                    default:
                        throw new ArgumentOutOfRangeException();
                }
                t.anchoredPosition = pos;
            }
        }
    }
}
