using UnityEngine;

namespace PointNSheep.BakuEngine.Utils {
    public static class TopDown {
        
        
        public enum SpriteDirection { Side = 0, North = 1, South = 2}
        
        private static float DirAngleThreshold = Mathf.Sin(Mathf.Deg2Rad * 45);
        public static SpriteDirection? CalculateSpriteDir(Vector2 direction, out float flip) {
            if (Mathf.Approximately(direction.sqrMagnitude, 0)) {
                flip = 0;
                return null;
            }
            return _CalculateSpriteDir(direction, direction.ToAngle(), out flip);
        }
        public static SpriteDirection CalculateSpriteDir(float angleDeg, out float flip) {
            return _CalculateSpriteDir(Quaternion.AngleAxis(angleDeg, Vector3.forward) * Vector2.right, angleDeg, out flip);
        }
        private static SpriteDirection _CalculateSpriteDir(Vector2 direction, float angle, out float flip) {

            float absSin = Mathf.Abs(Mathf.Sin(angle * Mathf.Deg2Rad));
            if (absSin > DirAngleThreshold && ! Mathf.Approximately(absSin, DirAngleThreshold)) {
                //This means the direction is vertical
                flip = 1;
                return direction.y > 0 ? SpriteDirection.North : SpriteDirection.South;
            } else {
                flip = direction.x;
                return SpriteDirection.Side;
            }
        }
    }
}
