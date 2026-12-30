using System;
using PointNSheep.BakuEngine.CharacterControls.Core;
using PointNSheep.BakuEngine.Utils;
using UnityEngine;
using UnityEngine.InputSystem;
using Zenject;

namespace PointNSheep.BakuEngine.CharacterControls {

    public class PlayerMover : MonoBehaviour, IMovingChar {
        #region Serialized Fields

        public InputActionReference directionInput;
        public float speed = 30.0f;
        public Vector2 debugMovement;
        #endregion

        public event Action FirstMovePerformed;
        public Rigidbody2D rb { get; private set; }
        public bool FreeMoveEnabled { get; private set; }
        public bool HasMovedByInput { get; private set; }

        private PlayerMoverStateMachine stateMachine = new PlayerMoverStateMachine();
        private Vector2 lookDirection;
        private PlayerMoverStateMachineContext _stateMachineContext;

        #region Event Functions
        
        [Inject]
        private void Init() {
            FreeMoveEnabled = true;
            rb = GetComponent<Rigidbody2D>();
            BuildStateMachine();
        }

        private void Start()
        {
            directionInput.action.Enable();
        }

        private void BuildStateMachine()
        {
            _stateMachineContext = new PlayerMoverStateMachineContext(this);
            _stateMachineContext.IsMovingByInput.AddListener(OnHasMovedChanged);
            stateMachine.Begin(_stateMachineContext);
        }

        private void OnHasMovedChanged(bool value)
        {
            if (value == true && !HasMovedByInput)
            {
                HasMovedByInput = true;
                FirstMovePerformed?.Invoke();
            }
        }

        private void FixedUpdate() {
            stateMachine.CurrentState.FixedUpdate();
        }
        private void OnDisable() {
            SetFreeMoveEnabled(false);
        }
        private void OnEnable() {
            if (stateMachine.CurrentState != null) {
                SetFreeMoveEnabled(true);
            }
        }

        #endregion
        #region IMovingChar Members

        Rigidbody2D IMovingChar.Rigidbody => rb;
        public Vector2 LookVector => lookDirection;
        public Vector2 Velocity => stateMachine.CurrentState.Velocity;
        Vector2 IMovingChar.GetWindVector() {
            return Vector2.zero;
        }

        #endregion
        
        #region Physics Dash
        public async Awaitable PerformDashAsync(Vector2 dir, float dashSpeed, float distance, DashStateBase.LookBehaviour lookBehaviour = DashStateBase.LookBehaviour.LookForward)
        {
            AwaitableCompletionSource acs = new AwaitableCompletionSource();
            PerformDash(dir, dashSpeed, distance, acs.SetResult, lookBehaviour);
            await acs.Awaitable;
        }
        public void PerformDash(Vector2 dir, float dashSpeed, float distance, Action callback, DashStateBase.LookBehaviour lookBehaviour = DashStateBase.LookBehaviour.LookForward, bool stopAtEnd = true) {
            stateMachine.CurrentState.PerformDash(dir, dashSpeed, distance, callback: callback, lookBehaviour:lookBehaviour, stopAtEnd:stopAtEnd);
        }
        public async Awaitable PerformDashToAsync(Vector2 pos, float dashSpeed, DashStateBase.LookBehaviour lookBehaviour = DashStateBase.LookBehaviour.LookForward, bool stopAtEnd = true)
        {
            AwaitableCompletionSource acs = new AwaitableCompletionSource();
            PerformDashTo(pos, dashSpeed, acs.SetResult, lookBehaviour);
            await acs.Awaitable;
        }
        public void PerformDashTo(Vector2 pos, float dashSpeed, Action callback, DashStateBase.LookBehaviour lookBehaviour = DashStateBase.LookBehaviour.LookForward, bool stopAtEnd = true)
        {
            var dir = pos - (Vector2)transform.position;
            var distance = dir.magnitude;
            dir.Normalize();
            stateMachine.CurrentState.PerformDash(dir, dashSpeed, distance, callback: callback, lookBehaviour:lookBehaviour, stopAtEnd:stopAtEnd);
        }
        #endregion

        #region Lerp Move


        public void PerformLerpMoveTo(Vector2 pos, float? speedOverride, Action callback, DashStateBase.LookBehaviour lookBehaviour)
        {
            var dir = pos - (Vector2)transform.position;
            var distance = dir.magnitude;
            dir.Normalize();
            stateMachine.CurrentState.PerformLerpMovement(dir, speedOverride, distance, callback, lookBehaviour);
        }
        

        #endregion
        public void SetFreeMoveEnabled(bool value) {
            if (FreeMoveEnabled != value) {
                this.FreeMoveEnabled = value;
                stateMachine.CurrentState.FreeMoveEnabledChanged();
            }
        }
        public void SetLookDirection(Vector2 lookDirection) {
            this.lookDirection = lookDirection;
        }
        public void CancelDash() {
            stateMachine.CurrentState.CancelDash();
        }
        public void PlaceAt(Vector3 position)
        {
            transform.position = position;
        }

        public class FreeMoveToggle : IToggle {
            public PlayerMover target;

            public void SetOn(bool value) {
                target.SetFreeMoveEnabled(value);
            }
        }

        public Vector2 ReadMoveInput() {

            if(debugMovement.magnitude > 0.01f)
                return debugMovement.normalized;
            // return Keyboard.current[Key.A].isPressed ? Vector2.left : Keyboard.current[Key.D].isPressed ? Vector2.right : Vector2.zero;
            return directionInput.action.ReadValue<Vector2>();
        }
    }
}
