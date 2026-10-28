using System;
using UnityEngine;
using UnityEngine.InputSystem;
using PointNSheep.BakuEngine.UI;
using PointNSheep.BakuEngine.Utils;
using PointNSheep.BakuEngine.Input;
using PointNSheep.BakuEngine.Combat.BulletSystem.Core;
using PointNSheep.BakuEngine.ComponentToggles;
using PointNSheep.BakuEngine.Debugging;
using PointNSheep.BakuEngine.TimeManipulation;
using PointNSheep.BakuEngine.UI.CursorArea;
using Zenject;

namespace PointNSheep.BakuEngine.CharacterControls
{
    public class PlayerAim : MonoBehaviour, IShootDirectionSource, IAimInputSource
    {
        //Inspector Fields
        public PlayerAimCalculatorSelector.Parameters styleSelectorParameters;
        public Transform mouseAimCenterOverride;
        //Private Variables - References
        private IAngleControllable[] _angleControllableObjects;
        private CursorAreaPopup _cursorArea;
        private AimTarget _aimTarget;
        //Private Variables - State
        private Vector2 _aimVectorCurrent;
        private Vector2 _aimWorldPos;
        //Private Variables - Injected
        [Inject]
        private PauseService _pauseService;
        [Inject]
        private IControlSchemeSource _controlSchemeSource;
        [Inject]
        private PlayerAimCursorSystem _cursorSystem;
        [Inject] 
        private PlayerAimCapabilities _capabilities;

        private bool _started;
        private PlayerAimCursor _cursor;
        private CapabilityDisabler _capabilityDisabler;
        private PlayerAimCalculatorSelector _aimCalculatorSelector;


        public bool DirectionLocked { get; set; }
        public bool PointerLocked { get; set; }
        public Vector2 Direction => _aimVectorCurrent.normalized;
        public Vector2 AimVector => _aimVectorCurrent;

        public void SetDirection(Vector2 vector2)
        {
            _aimVectorCurrent = vector2;
            if(_started)
                ApplyAngleToBehaviours();
        }
        public void Refresh()
        {
            if(_started)
                RunUpdate();
        }

        //This intialization must be on start because of camera setup
        #region Lifecycle
        private void Start()
        {
            _aimTarget = AimTarget.Instance;
            _angleControllableObjects = GetComponentsInChildren<IAngleControllable>(includeInactive:true);
            _aimCalculatorSelector = new PlayerAimCalculatorSelector(_controlSchemeSource, mouseAimCenterOverride ?? transform,
                styleSelectorParameters);
            _started = true;
            _capabilityDisabler = new CapabilityDisabler(_capabilities);
            SetupCursor();
            void SetupCursor()
            {
                _cursorArea = PopupUtils.SpawnSimplePopup<CursorAreaPopup>();
                _cursor = _cursorSystem.Cursor;
            }
        }

        private void OnEnable()
        {
            _capabilityDisabler?.OnEnable();
        }
        private void OnDisable()
        {
            _capabilityDisabler?.OnDisable();
        }
        private void OnDestroy()
        {
            if (_cursorArea != null)
                _cursorArea.Close();
            _aimCalculatorSelector?.Dispose();
            _capabilityDisabler?.Dispose();
        }
        #endregion
        #region Unity Update Messages
        private void Update()
        {
            RunUpdate();
        }
        private void LateUpdate()
        {
            RunUpdate();
        }
        private void FixedUpdate()
        {
            RunUpdate(applyBehaviours:true);
        }
        #endregion
        private void RunUpdate(bool applyBehaviours = true)
        {
            if(_pauseService.IsPaused)
                return;

            _aimCalculatorSelector.Tick();
            
            if(!DirectionLocked)
                UpdateAimDirection();
            if(!PointerLocked)
                UpdateAimPointer();
            else
                _cursor.SetInputValid(false);
            
            ApplyAimPointer();
            if(applyBehaviours)
                ApplyAngleToBehaviours();
        }
        #region Helper Functions
        private void UpdateAimDirection()
        {
            var reading = ActiveCalculator.ReadAimDirectionVector();
            if(reading.ValueFailedChecks)
                return;
            _aimVectorCurrent = reading.Value;
        }
        private void UpdateAimPointer()
        {
            if(ActiveCalculator == null)
                return;
            
            var worldPos = ActiveCalculator.ReadAimPointerWorldPosition();
            
            _cursor.SetInputValid(!worldPos.ValueFailedChecks);
            _cursor.SetInputDisplayable(worldPos.ValueDisplayable);
            
            _aimWorldPos = worldPos.Value;
            
        }
        private void ApplyAimPointer()
        {
            _aimTarget.transform.position = _aimWorldPos;
        }
        private void ApplyAngleToBehaviours()
        {
            float angle = _aimVectorCurrent.ToAngle();
            foreach (var controllable in _angleControllableObjects)
            {
                if (!controllable.Locked)
                    controllable.SetAngle(angle);
            }

        }

        private AimCalculator ActiveCalculator => _aimCalculatorSelector.AimCalculator.Value;
        #endregion
        #region IAimDirectionSource Implementation
        Vector2 IShootDirectionSource.GetDirection(BulletShooter context)
        {
            var reading = ActiveCalculator.ReadAimDirectionVector();
            if (reading.ValueMissing)
                return _aimVectorCurrent;
            else
            {
                return reading.Value;
            }
        }

        #endregion

        public class CapabilityDisabler : IDisposable
        {
            private readonly PlayerAimCapabilities _capabilities;
            private GateHandle _handle;

            public CapabilityDisabler(PlayerAimCapabilities capabilities)
            {
                _capabilities = capabilities;
            }

            public void OnEnable()
            {
                _handle?.Dispose();
                _handle = null;
            }

            public void OnDisable()
            {
                Debug.Assert(_handle == null);
                _handle = _capabilities.ShowAimCursor.AcquireBlock();
            }

            public void Dispose()
            {
                _handle?.Dispose();
                _handle = null;
            }
        }
    }
}
