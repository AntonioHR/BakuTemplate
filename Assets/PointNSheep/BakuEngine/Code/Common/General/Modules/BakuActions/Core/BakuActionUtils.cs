using System.Collections.Generic;
using System.Linq;
using PointNSheep.BakuEngine.Utils;

namespace PointNSheep.BakuEngine.BakuActions {
    public static class BakuActionUtils {
        
        public static IBakuActionStepPreset SelectByScore(this IBakuActionStepPreset[] options, BakuActionsRunner runner) {
            
            IEnumerable<(IBakuActionStepPreset preset, float score)> nodeScores = options.Select(n => (n, n.CalculateScore(runner)));
            return nodeScores.Where(t=>t.score > 0).WithMaxValue(t => t.score).preset;
        }
    }


}
