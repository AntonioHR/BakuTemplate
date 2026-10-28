using System;
using UnityEngine;

namespace PointNSheep.BakuEngine.Utils {
    [Serializable]
    public class ArcPattern : IDirectionPattern {
        public float angleOffset;
        public int points = 3;
        public float arc = 45;
        public Vector2[] GetDirections(Vector2 direction) {
            return MathExtensions.CreateSpreadPattern(direction, arc, points, angleOffset);
        }
    }
}
