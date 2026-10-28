using System;
using PointNSheep.BakuEngine.Utils;
using UnityEngine;

namespace PointNSheep.BakuEngine.BakuActions {
    [Serializable]
    public class RunActionCallbackTrigger : ICallbackTrigger {
        public BakuActionsRunner actionsRunner;
        [SerializeReference]
        public IBakuActionPreset preset;
        public void Fire(Action callback) {
            actionsRunner.Run(preset, (_)=>callback());
        }
    }


}
