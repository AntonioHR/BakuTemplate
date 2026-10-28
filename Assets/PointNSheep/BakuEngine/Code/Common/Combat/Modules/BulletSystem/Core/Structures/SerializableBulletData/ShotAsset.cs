using System.Collections;
using System.Collections.Generic;
using PointNSheep.BakuEngine.Utils;
using UnityEngine;

namespace PointNSheep.BakuEngine.Combat.BulletSystem.Core {
    [CreateAssetMenu(menuName = Paths.ScriptableObjectAny+"Bullet System/Shot Asset")]
    public class ShotAsset : ScriptableObject, IShot {
        [SerializeReference]
        [SerializeField] private IShot shot;
        public void PrepareShot(ShotContext context) {
            shot.PrepareShot(context);
        }
        public float EffectivenessEstimateSum => shot.EffectivenessEstimateSum;
        public float DamageEstimate => shot.DamageEstimate;
        public bool DisableDefaultFx => shot.DisableDefaultFx;
        public IEnumerable<IShotModifier> GetShotMods(ShotContext context) {
            return shot.GetShotMods(context);
        }
    }


}
