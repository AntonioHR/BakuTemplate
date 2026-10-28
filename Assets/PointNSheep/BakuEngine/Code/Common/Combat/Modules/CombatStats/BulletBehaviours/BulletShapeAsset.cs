using PointNSheep.BakuEngine.Utils;
using UnityEngine;

namespace PointNSheep.BakuEngine.Combat.CombatStats.BulletBehaviours {
    [CreateAssetMenu(menuName = Paths.ScriptableObjectAny+ "Bullet System/ Bullet Shape")]
    public class BulletShapeAsset : ScriptableObject {
        public Sprite[] variants;

        public enum ElementIds {
            Neutral = 0,
            Fire = 1,
            Blood = 2
        }
    }
}
