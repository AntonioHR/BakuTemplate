using System;
using System.Collections.Generic;
using PointNSheep.BakuEngine.BakuActions;
using PointNSheep.BakuEngine.Blackboards;
using PointNSheep.BakuEngine.CharacterControls.Core;
using PointNSheep.BakuEngine.Combat.BulletSystem.Core;
using PointNSheep.BakuEngine.Combat.ObjectBlackboard;
using PointNSheep.BakuEngine.IdTriggers;
using PointNSheep.BakuEngine.Input;
using PointNSheep.BakuEngine.Utils;
using TriInspector;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

namespace PointNSheep.BakuEngine.CharacterControls {
    
    [RequireComponent(typeof(BufferedInputRunner))]
    [RequireComponent(typeof(BlackboardComponent))]
    public class PlayerComboActionsController : MonoBehaviour, IComboInputReceiver {
        public event Action BecameIdle;
        #region Serialized Fields
        public InputActionReference directionInput;
        public float comboResetTime = .5f;
        public UnityEvent actionPathFinishedEvent;
        public PlayerActionSetGraph[] actionGraphs;
        [SerializeField] [SerializeReference]
        private IBehaviour<PlayerComboActionsController>[] behaviours;
        #endregion


        private readonly PlayerActionsStateMachine stateMachine = new PlayerActionsStateMachine();
        private BlackboardComponent _blackboardComponent;

        public Dictionary<string, object> blackboard => _blackboardComponent.Blackboard;
        public PlayerActionTreeRunner ActionTreeRunner { get; private set; }

        public PlayerMover _moverCache { get; private set; }
        public IdTriggerContext _idTriggerContextCache { get; private set; }
        public BufferedInputRunner _inputRunnerCache { get; private set; }

        public BakuActionsRunner BakuActionsRunner { get; private set; }
        public PlayerAim PlayerAimCache { get; private set; }
        public IAimInputSource AimInputSource => PlayerAimCache;

        [ShowInPlayMode]
        [ShowInInspector]
        public string _CurrentStateDebug => stateMachine?.CurrentState?.DebugName ?? "null";

        public bool LockingAction => stateMachine?.CurrentState?.LockingState ?? false;

        #region Event Functions

        private void Awake() {
            _moverCache = GetComponent<PlayerMover>();
            PlayerAimCache = GetComponent<PlayerAim>();
            _idTriggerContextCache = GetComponent<IdTriggerContext>();
            _inputRunnerCache = GetComponent<BufferedInputRunner>();
            _blackboardComponent = GetComponent<BlackboardComponent>();
            BakuActionsRunner = GetComponent<BakuActionsRunner>();
            behaviours.InitBehaviours(this);
        }
        private void Start() {
            ActionTreeRunner = new PlayerActionTreeRunner(this, stateMachine, actionGraphs);
            stateMachine.Begin(this);
        }
        private void Update() {
            stateMachine.CurrentState.Update();
            ActionTreeRunner.Update();
        }

        #endregion
        public void OnActionPathFinished() {
            actionPathFinishedEvent.Invoke();
        }
        public Vector2 GetMoveDirectionInput() {
            return directionInput.action.ReadValue<Vector2>();
        }
        public void TryReceiveComboInput(ComboInput input) {
            if(!enabled)
                return;
            ActionTreeRunner.OnInput(input);
        }
        public void Deactivate() {
            stateMachine.CurrentState.OnDeactivate();
        }
        public void OnIdle() {
            ActionTreeRunner.OnPlayerIdle();
            _idTriggerContextCache.FireTrigger("unit_actions-idle");
            BecameIdle?.Invoke();
        }
        public void CancelAction() {
            stateMachine.CurrentState.OnCancel();
            BakuActionsRunner.Cancel();
            ActionTreeRunner.OnCancel();
        }
        public void ForcePerform(BakuActionNode action) {
            CancelAction();
            stateMachine.CurrentState.ForcePerform(action);
        }
    }

}

