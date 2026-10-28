using System;
using PointNSheep.BakuEngine.Utils;

namespace PointNSheep.BakuEngine.BakuActions {
    [Serializable]
    public class FromAssetActionPreset : ISource<IBakuActionPreset> {
        public BakuActionPresetAsset asset;
        public IBakuActionPreset GetTarget() {
            return asset.preset;
        }
    }
}
