using System;
using PointNSheep.BakuEngine.BakuVars;
using PointNSheep.BakuEngine.Blackboards;
using PointNSheep.BakuEngine.Combat.ObjectBlackboard;
using PointNSheep.BakuEngine.IdTriggers;
using PointNSheep.BakuEngine.Utils;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;

namespace PointNSheep.BakuEngine.ObjectInspection
{
    public class ContextCallbackInspectable: Inspectable {
        [SerializeReference]
        public ContextCallbackTrigger inspectResultAction;
        public bool checkCompletedVar = true;

        private BlackboardComponent _blackboardComponent;
        //Public Properties
        public Blackboard Blackboard => _blackboardComponent.Blackboard;


        #region Overrides
        protected override void OnAwake()
        {
            _blackboardComponent = gameObject.GetOrAddComponent<BlackboardComponent>();
            Blackboard["completed"] = false;
        }
        protected override async Awaitable<bool> RunInspect()
        {
            
            Blackboard["inspect-target"] = Inspector;
            var context = new CallbackContext(gameObject, Inspector.gameObject, Blackboard);
            await inspectResultAction.FireAsync(context);
            return !checkCompletedVar || (bool)Blackboard["completed"];
        }
        protected override Awaitable RunOnComplete()
        {
            if (completionAction != null)
            {
                var target = ((ObjectInspector)Blackboard["inspect-target"]).gameObject;
                var context = new CallbackContext(gameObject, target, Blackboard);
                return completionAction.FireAsync(context);
            }
            else
            {
                return null;
            }
        }
        #endregion
    }

}