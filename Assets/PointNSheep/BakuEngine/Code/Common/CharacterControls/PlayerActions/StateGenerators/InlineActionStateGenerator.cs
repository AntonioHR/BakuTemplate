using System;
using PointNSheep.BakuEngine.BakuActions;
using PointNSheep.BakuEngine.CharacterControls.Core;
using UnityEngine;

namespace PointNSheep.BakuEngine.CharacterControls {
    [Serializable]
    public class InlineActionStateGenerator : IStateGenerator {
        [SerializeReference]
        public IBakuActionPreset preset;
        public PlayerActionsStateMachine.StateBase GenerateState(ActionContext context) {
            return new PerformingBakuActionState(preset, context.actionRepeats);
        }
    }
}
