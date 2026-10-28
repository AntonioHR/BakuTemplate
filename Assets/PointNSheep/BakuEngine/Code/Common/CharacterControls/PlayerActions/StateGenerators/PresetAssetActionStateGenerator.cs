using System;
using PointNSheep.BakuEngine.BakuActions;
using PointNSheep.BakuEngine.CharacterControls.Core;
using UnityEngine;

namespace PointNSheep.BakuEngine.CharacterControls {
    [Serializable]
    public class PresetAssetActionStateGenerator : IStateGenerator {
        [SerializeReference]
        public BakuActionPresetAsset asset;
        public PlayerActionsStateMachine.StateBase GenerateState(ActionContext context) {
            return new PerformingBakuActionState(asset.preset, context.actionRepeats);
        }
    }
}
