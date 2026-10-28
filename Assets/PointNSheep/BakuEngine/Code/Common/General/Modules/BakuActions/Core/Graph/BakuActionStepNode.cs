using System;
using System.Collections.Generic;
using System.Linq;
using PointNSheep.BakuEngine.Utils;
using XNode;
using Random = UnityEngine.Random;

namespace PointNSheep.BakuEngine.BakuActions {
    public class BakuActionStepNode : Node, IBakuActionStepPreset {

        [Input]
        public Link link;
        [Output]
        public BakuActionScoreNode.Link scores;
        [Output]
        public Link nextOptions;
        
        [Output]
        public StepBehaviourNodeBase.Link behaviours;
        
        
        public float minDuration;
        private BakuActionScoreNode[] scoreNodes;
        
        public float MinDuration => minDuration;


        public BakuActionStepInstance BuildInstanceFor(BakuActionsRunner bakuActionsRunner) {
            return new BakuActionStepInstance(this);
        }
        protected override void Init() {
            scoreNodes = GetScoreNodes().ToArray();
        }


        [Serializable]
        public class Link {
        }

        public float CalculateScore(BakuActionsRunner bakuActionsRunner) {
            if (scoreNodes.Length > 0) {
                float sum = 0;
                foreach (var score in scoreNodes) {
                    float value = score.Calculate(bakuActionsRunner);
                    if (value < 0)
                        //If Any value is less than 0 it results in disabling the node
                        return -1;
                    else {
                        sum += value;
                    }
                }
                return sum;
            } else {
                return Random.value;
            }
        }
        private IEnumerable<BakuActionScoreNode> GetScoreNodes() {
            return this.GetOutputsEnumerable<BakuActionScoreNode>(nameof(scores));
        }
        public IEnumerable<StepBehaviourInstanceBase> BuildStepBehaviourInstances() {
            return this.GetOutputsEnumerable<StepBehaviourNodeBase>(nameof(behaviours)).Select(n => n.BuildInstance());
        }
        public IBakuActionStepPreset[] GetNextStepOptions() {
            return this.GetOutputsEnumerable<IBakuActionStepPreset>(nameof(nextOptions)).ToArray();
        }
    }

}
