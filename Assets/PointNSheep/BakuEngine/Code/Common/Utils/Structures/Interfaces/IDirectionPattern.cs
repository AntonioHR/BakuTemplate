using UnityEngine;

namespace PointNSheep.BakuEngine.Utils {
    public interface IDirectionPattern {
        public Vector2[] GetDirections(Vector2 direction);
        public Vector2[] GetPositions(Vector2 center, Vector2 direction, float distance) {
            var dirs = GetDirections(direction);

            for (int i = 0; i < dirs.Length; i++) {
                dirs[i] = center + dirs[i] * distance;
            }
            return dirs;
        }
    }

}
