using System.Collections.Generic;

namespace PointNSheep.BakuEngine.BakuActions {
    public interface IBakuActionStepPreset {

        float CalculateScore(BakuActionsRunner runner);
        BakuActionStepInstance BuildInstanceFor(BakuActionsRunner bakuActionsRunner);
        IEnumerable<StepBehaviourInstanceBase> BuildStepBehaviourInstances();
        float MinDuration { get; }
    }
}
