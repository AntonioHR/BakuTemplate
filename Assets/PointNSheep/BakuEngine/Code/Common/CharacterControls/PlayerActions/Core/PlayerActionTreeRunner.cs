using System.Collections.Generic;
using System.Linq;
using PointNSheep.BakuEngine.Input;
using PointNSheep.BakuEngine.Utils;
using UnityEngine.InputSystem;
using Debug = UnityEngine.Debug;

namespace PointNSheep.BakuEngine.CharacterControls.Core
{
    public class PlayerActionTreeRunner
    {
        private PlayerActionSetGraph[] actionGraphs;


        private PlayerActionNodeBase[] startingOptions;
        private Timer actionFinishedTimer;
        private ActionContext context;

        public Dictionary<string, object> blackboard => _comboActionsController.blackboard;
        
        public float ComboValue { get; set; }


        private List<PlayerActionNodeBase> activePath;
        private List<PlayerActionNodeBase> lastpath;

        private int specialsIndex;
        private readonly PlayerComboActionsController _comboActionsController;
        private readonly PlayerActionsStateMachine actionStateMachine;

        public bool isPerformingAction => CurrentAction != null && actionFinishedTimer.ElapsedSeconds > 0;

        public PlayerActionTreeRunner(PlayerComboActionsController comboActionsController, PlayerActionsStateMachine stateMachine, PlayerActionSetGraph[] actions) {
            this._comboActionsController = comboActionsController;
            this.actionStateMachine = stateMachine;
            this.actionGraphs = actions;
            activePath = new List<PlayerActionNodeBase>();
            startingOptions = actionGraphs
                    .SelectMany(a => a.info.Options)
                    .OrderByDescending(g => g.Priority)
                    .ToArray();
            actionFinishedTimer = Timer.CreateStopped();
        }

        public PlayerActionNodeBase CurrentAction { get; private set; }
        
        
        public void OnPlayerIdle()
        {
            if (actionFinishedTimer.ElapsedSeconds == 0)
            {
                actionFinishedTimer.Restart();
                OnActionFinshed();
            }
        }
        // public void ForcePerform(PlayerActionNodeBase action) {
        //     Debug.Assert(CurrentAction == null);
        //     OnActionTriggered(action);
        // }
        
        public void Update() {
            CheckReset();
        }
        public bool CheckReset()
        {
            if (actionFinishedTimer.ElapsedSeconds > _comboActionsController.comboResetTime)
            {
                Debug.Log("Combo Reset");
                Reset();
                return true;
            }
            return false;
        }

        public void Reset()
        {
            actionFinishedTimer.ClearAndStop();
            ComboValue = 0;
            OnPathFinished();
            SetAction(null);
        }

        private void OnPathFinished()
        {
            lastpath = new List<PlayerActionNodeBase>(activePath);
            activePath.Clear();
            _comboActionsController.OnActionPathFinished();
        }
        
        #region Inputs
        private void OnActionFinshed()
        {
            context = BuildContext(null,
                new ActionFinishedEvent());
            TryFindAndRunAction();
        }
        public void OnInput(ComboInput input)
        {
            context = BuildContext(input,
                new InputTriggerEvent()
                {
                    input = input
                });
            TryFindAndRunAction();
        }
        public void OnChargeRelease(string input, float charge)
        {
            context = BuildContext(null,
                new ReleaseChargeEvent()
                {
                    input = input,
                    charge = charge
                });
            TryFindAndRunAction();
        }
        public void OnDirectInput(InputAction.CallbackContext obj)
        {
            context = BuildContext(null,
                new DirectInputEvent()
                {
                    context = obj
                });
            TryFindAndRunAction();
        }
        private ActionContext BuildContext(ComboInput input, ActionTriggerEvent ev)
        {
            return new ActionContext()
            {
                moveDirectionInput = input?.direction ?? this._comboActionsController.GetMoveDirectionInput(),
                actionTreeRunner = this,
                Event = ev,
                ComboActionsController = _comboActionsController,
                actionStateMachine = actionStateMachine
            };
        }
        #endregion

        #region Action Activation
        private void TryFindAndRunAction()
        {
            (PlayerActionNodeBase action, bool isCancel) = TryFindAction();

            if (action != null)
            {
                if (isCancel)
                {
                    OnPathFinished();
                }
                OnActionTriggered(action);
            }
        }
        private (PlayerActionNodeBase action, bool isCancel) TryFindAction()
        {
            if (CurrentAction != null)
            {
                foreach (var action in CurrentAction.NextOptions)
                {
                    if (action.Check(context))
                        return (action, false);
                }
            }

            foreach (var action in startingOptions)
            {
                if(action.Check(context) && actionStateMachine.CurrentState.IsActionAllowed(action, context))
                {
                    if (CurrentAction != null)
                        Debug.Log($"Canceled into {action.GetPrettyName()}", CurrentAction);
                    return (action, activePath.Count > 0);
                }
            }
            return (null, false);
        }

        private void OnActionTriggered(PlayerActionNodeBase action)
        {
            
            action.OnTriggered(context);
            if(!action.IsInstant(context))
                SetAction(action);
            action.Run(context);
        }

        private void SetAction(PlayerActionNodeBase action)
        {
            if (CurrentAction != null)
                CurrentAction._ActiveCount--;

            CurrentAction = action;

            if (action != null)
            {
                activePath.Add(action);
                actionFinishedTimer.ClearAndStop();
            }

            if (CurrentAction != null)
                CurrentAction._ActiveCount++;
        }
        #endregion

        

        public void OnLinkNodeRun(PlayerLinkNodeBase linkNode)
        {
            context.fromLink = true;
            OnActionTriggered(linkNode.GetLinkTarget(context));
        }
        public void OnConcreteNodeRun(ConcreteActionNodeBase node)
        {
            node.GetResult().Run(context);
        }
        public bool IsActionEnabled(ConcreteActionNodeBase target)
        {
            return actionGraphs.Contains(target.graph);
        }

        public void OnCancel()
        {
            Reset();
        }
    }
}