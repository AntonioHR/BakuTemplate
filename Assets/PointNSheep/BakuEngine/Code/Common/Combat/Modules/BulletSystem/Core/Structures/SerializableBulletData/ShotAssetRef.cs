using System;
using System.Collections.Generic;

namespace PointNSheep.BakuEngine.Combat.BulletSystem.Core {
    [Serializable]
    public class ShotAssetRef : IShot {
        public ShotAsset asset;

        public void PrepareShot(ShotContext context) {
            asset.PrepareShot(context);
        }
        public float EffectivenessEstimateSum => asset.EffectivenessEstimateSum;
        public float DamageEstimate => asset.DamageEstimate;
        public bool DisableDefaultFx => asset.DisableDefaultFx;
        public IEnumerable<IShotModifier> GetShotMods(ShotContext context) {
            return asset.GetShotMods(context);
        }

    }
}
