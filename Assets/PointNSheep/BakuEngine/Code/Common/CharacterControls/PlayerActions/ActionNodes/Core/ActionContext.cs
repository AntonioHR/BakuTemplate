using System.Collections.Generic;
using UnityEngine;

namespace PointNSheep.BakuEngine.CharacterControls.Core
{
    public class ActionContext
    {
        public bool fromLink;
        public int actionRepeats = 0;
        public ActionTriggerEvent Event;
        public Vector2 moveDirectionInput;
        
        public PlayerComboActionsController ComboActionsController;
        public PlayerActionTreeRunner actionTreeRunner;
        public PlayerActionsStateMachine actionStateMachine;
        public GameObject gameObject => ComboActionsController.gameObject;

        public PlayerActionNodeBase activeAction => actionTreeRunner.CurrentAction;
        public Dictionary<string, object> blackboard => actionTreeRunner.blackboard;

    }

}