using System;
using UnityEngine;

namespace PointNSheep.BakuEngine.Utils {
    [Serializable]
    public class DirectionalPositionPattern : IPositionPattern {
        public float distance = 1;
        [SerializeReference]
        public IDirectionPattern directionPattern;

        public Vector2[] GetPositions(Vector2 center, Vector2 direction) {
            return directionPattern.GetPositions(center, direction, distance);
        }
    }
}
