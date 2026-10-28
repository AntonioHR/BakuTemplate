using System;
using PointNSheep.BakuEngine.CharacterControls.Core;
using UnityEngine;

namespace PointNSheep.BakuEngine.CharacterControls {


    [Serializable]
    public class ResultNodeActionStateGenerator : IStateGenerator {
        [SerializeReference]
        public PlayerActionStateResultBase asset;
        public PlayerActionsStateMachine.StateBase GenerateState(ActionContext context) {
            return asset.GenerateState(context);
        }
    }
}
