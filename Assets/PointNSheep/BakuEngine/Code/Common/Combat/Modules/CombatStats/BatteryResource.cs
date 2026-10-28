using System;
using System.Diagnostics.CodeAnalysis;
using PointNSheep.BakuEngine.Utils;
using TriInspector;
using UnityEngine;
using UnityEngine.Events;
using Debug = UnityEngine.Debug;

namespace PointNSheep.BakuEngine.Combat.CombatStats
{
    [SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    public class BatteryResource : MonoBehaviour, IResource
    {
        private enum State { Inactive, ActiveRegular, ActiveInfinite }

        private enum ActivationMode { FixedTime, ActiveUntilEmpty, StayActiveForever }
        
        #region Events
        public Action<bool> ActiveChanged = delegate { };
        public Action<BatteryResource> MaxChanged = delegate { };
        private Action<IResource> _maxChangedResource;
        public Action<BatteryResource> CurrentChanged = delegate { };
        private Action<IResource> _currentChangedResource;
        #endregion

        #region Inspector Fields
        [SerializeField] private UnityEvent onUnstunnedEvent;
        [SerializeField] private UnityEvent onStunnedEvent;
        [SerializeField] private UnityEvent onSpendEvent;
        [SerializeField] private float max = 100;
        [SerializeField] private bool startFull = true;
        [SerializeField] float fallPerSecond = 20;
        [SerializeField] float fallCooldownOnGain = .5f;
        [SerializeField] ActivationMode activationMode = ActivationMode.FixedTime;
        private bool IsFixedTimeActivation => activationMode == ActivationMode.FixedTime;
        [ShowIf(nameof(IsFixedTimeActivation))]
        public float activationTime = 1;
        [ShowIf(nameof(IsFixedTimeActivation))]
        public bool resetTimerOnFill = false;
        [ShowIf(nameof(IsFixedTimeActivation))]
        public float deactivateResetValue;
        private bool IsActiveTillEmpty => activationMode == ActivationMode.ActiveUntilEmpty;
        [ShowIf(nameof(IsActiveTillEmpty))]
        public float activeFallPerSecond = 20;
        [ShowIf(nameof(IsActiveTillEmpty))]
        public float deactivationThreshold = 25;
        #endregion


        private State _state = State.Inactive;
        private float _current;
        private Count _infinityCounter;
        private Observable<bool> _isActiveVar;
        private readonly Timer _activationTimer = Timer.CreateWithInfiniteElapsed();
        private readonly Timer _lastBoost = Timer.CreateWithInfiniteElapsed();
        
        #region Properties
        public float Current => IsOnInfiniteMode ? max : _current;
        public float Fill => Current / max;
        public bool IsFull=> Current >= max;
        public float ActivationAlpha
        {
            get
            {
                if (!IsActive)
                    return 1;

                switch (activationMode)
                {
                    case ActivationMode.FixedTime:
                        return _activationTimer.ElapsedSeconds / activationTime;
                    case ActivationMode.ActiveUntilEmpty:
                        return Current / max;
                    default:
                        throw new IndexOutOfRangeException();
                }
            }
        }
        public bool IsActive => _state == State.ActiveRegular || _state == State.ActiveInfinite;
        public float Max => max;
        public bool IsOnInfiniteMode => _infinityCounter.HasAny;
        #endregion
        
        #region public API
        public void FillToMax()
        {
            Recover(max);
        }
        public void Recover(float amount)
        {
            _current += amount;
            _current = Mathf.Clamp(_current, 0, max);
            if (Mathf.Approximately(_current, max))
                _isActiveVar.Value = true;
            _lastBoost.Restart();

            if(IsActive)
            {
                switch (activationMode)
                {
                    case ActivationMode.FixedTime:
                        if(resetTimerOnFill)
                            _activationTimer.Restart();
                        break;
                    case ActivationMode.ActiveUntilEmpty:
                        break;
                }
            }
            
            FireCurrentChanged();
        }
        public void ResetTo(float value, bool active)
        {
            _current = Mathf.Clamp(value, 0, max);
            _isActiveVar.Value = (active && value > 0) || Mathf.Approximately(value, max);
            FireCurrentChanged();
        }
        public void Deplete(float amount)
        {
            if (IsOnInfiniteMode)
                return;

            _current = Mathf.Clamp(Current - amount, 0, max);
            FireCurrentChanged();
        }
        public void SetMax(float value)
        {
            this.max = value;
            MaxChanged?.Invoke(this);
            _maxChangedResource?.Invoke(this);
            if (_current > max)
            {
                ResetTo(max, true);
            }
        }
        #endregion
        #region Unity Messages
        private void Awake () {
            _current = startFull ? max : 0;
            _isActiveVar.AddListener(OnActiveChanged);
            _isActiveVar.Value = startFull;
        }
        private void Update()
        {
            switch (_state)
            {
                case State.Inactive:
                    if (UpdateRegular()) {
                        _current = Mathf.Clamp(Current, 0, max);
                        FireCurrentChanged();
                    }
                    break;
                case State.ActiveRegular:
                    UpdateActive();
                    _current = Mathf.Clamp(Current, 0, max);
                    FireCurrentChanged();
                    break;
                case State.ActiveInfinite:
                    UpdateInfinite();
                    break;
                default:
                    throw new IndexOutOfRangeException();
            } 
        }
        #endregion
        
        #region State Updates
        private void UpdateInfinite()
        {
        }
        private void UpdateActive()
        {
            switch (activationMode)
            {
                case ActivationMode.FixedTime:
                    if (_activationTimer.ElapsedSeconds > activationTime)
                    {
                        _isActiveVar.Value = false;
                        ResetTo(deactivateResetValue, false);
                    }
                    break;
                case ActivationMode.ActiveUntilEmpty:
                    Deplete(activeFallPerSecond * Time.deltaTime);
                    if (Mathf.Approximately(_current, deactivationThreshold) || _current < deactivationThreshold)
                    {
                        _isActiveVar.Value = false;
                    }
                    break;
            }
        }
        private bool UpdateRegular()
        {
            if (_lastBoost.ElapsedSeconds > fallCooldownOnGain && fallPerSecond > 0)
            {
                Deplete(Time.deltaTime * fallPerSecond);
                return true;
            }

            return false;
        }
        #endregion

        #region Helpers
        private void FireCurrentChanged()
        {
            CurrentChanged?.Invoke(this);
            _currentChangedResource?.Invoke(this);
        }
        private void OnActiveChanged(bool _, bool newValue)
        {
            if (newValue)
            {
                OnActivate();
            } else {
                OnDeactivate();
            }
            void OnActivate()
            {
                if (activationMode == ActivationMode.StayActiveForever)
                {
                    _infinityCounter.CountUp();
                }
                _state = _infinityCounter.HasAny ? State.ActiveInfinite : State.ActiveRegular;
                ActiveChanged?.Invoke(true);
                onStunnedEvent?.Invoke();
                _activationTimer.Restart();
            }
            void OnDeactivate()
            {
                Debug.Assert(!_infinityCounter.HasAny);
                _state = State.Inactive;
                ActiveChanged?.Invoke(false);
                onUnstunnedEvent?.Invoke();
            }
        }
        public void InfinityConditionUp()
        {
            if (_infinityCounter.CountUp())
            {
                FillToMax();
                _state = State.ActiveInfinite;
            }
        }
        public void InfinityConditionDown()
        {
            if (_infinityCounter.CountDown())
            {
                _state = State.ActiveRegular;
                _activationTimer.Restart();
            }
        }
        #endregion
        
        #region IResource Implementation
        float IResource.ReloadAlpha => ActivationAlpha;
        event Action<bool> IResource.ReloadChanged {
            add => ActiveChanged+=value;
            remove => ActiveChanged-=value;
        }
        event Action<IResource> IResource.MaxChanged {
            add => _maxChangedResource += value;
            remove => _maxChangedResource -= value;
        }
        event Action<IResource> IResource.CurrentChanged {
            add =>  _currentChangedResource+= value;
            remove => _currentChangedResource -= value;
        }
        bool IResource.IsReloading => _isActiveVar.Value;

        [Serializable]
        public class ResourceRef : IResourceRef {
            public BatteryResource target;
            public IResource GetResource() {
                return target;
            }
        }
        #endregion

        [Serializable]
        public class StateCheck : IConditionCheck {
            public BatteryResource battery;
            public bool isFull;
            public bool Perform() {
                return battery != null && battery.IsFull == isFull;
            }
        }
    }
}
