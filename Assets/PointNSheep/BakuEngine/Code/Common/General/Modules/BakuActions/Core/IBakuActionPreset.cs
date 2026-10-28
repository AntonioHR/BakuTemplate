using PointNSheep.BakuEngine.Utils;

namespace PointNSheep.BakuEngine.BakuActions {
    public interface IBakuActionPreset : ISource<IBakuActionPreset> {

        IBakuActionStepPreset[] GetStepOptions();
        IBakuActionStepPreset[] GetNextOptions(IBakuActionStepPreset stepPreset);

        IBakuActionPreset ISource<IBakuActionPreset>.GetTarget() {
            return this;
        }
    }
}
