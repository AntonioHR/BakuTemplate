using UnityEngine;

namespace PointNSheep.BakuEngine.Utils {
    public interface IPositionPattern {
        public Vector2[] GetPositions(Vector2 center, Vector2 direction);
    }
}
