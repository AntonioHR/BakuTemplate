using System;
using PointNSheep.BakuEngine.Utils;
using TriInspector;
using UnityEngine;
using UnityEngine.Events;
using Debug = UnityEngine.Debug;

namespace PointNSheep.BakuEngine.Combat.CombatStats
{
    public class Stamina : MonoBehaviour, IResource
    {
        public enum State { Regular, Stunned, Infinite }
        public enum StunMode { FixedTime, StunUntilFull}
        public Action<bool> StunChanged;
        public Action<Stamina> MaxChanged;
        public Action<IResource> _maxChangedResource;
        public Action<Stamina> CurrentChanged;
        public Action<IResource> _currentChangedResource;

        [SerializeField] UnityEvent OnUnstunnedEvent;
        [SerializeField] UnityEvent OnStunnedEvent;
        [SerializeField] UnityEvent OnSpendEvent;
        [SerializeField] private float max = 100;
        [SerializeField] private bool startFull = true;
        public float fillPerSecond = 20;
        public float fillCooldownAfterSpend = .5f;


        [SerializeField] bool canOverSpend = true;
        [SerializeField] bool stunWhenEmpty = true;

 

        [ShowIf(nameof(stunWhenEmpty))]
        [SerializeField] StunMode stunMode = StunMode.FixedTime;

        private State state = State.Regular;

        [ShowIf(nameof(stunWhenEmpty))]
        private bool IsFixedTimeStun => stunWhenEmpty && stunMode == StunMode.FixedTime;
        [ShowIf(nameof(IsFixedTimeStun))]
        public float stunTime = 1;
        [ShowIf(nameof(IsFixedTimeStun))]
        public bool fillOnUnstun = false;

        private bool IsStunTillFull => stunMode == StunMode.StunUntilFull;
        [ShowIf(nameof(IsStunTillFull))]
        public float stunnedFillPerSecond = 15;


        private float _current;
        public float Current => IsOnInfiniteMode ? max : _current;
        public bool IsStunned => state == State.Stunned;
        public float Fill => Current / max;
        float IResource.ReloadAlpha => reloadAlpha;

        public bool IsFull=> Current >= max;

        public float StunAlpha
        {
            get
            {
                if (!IsStunned)
                    return 1;

                switch (stunMode)
                {
                    case StunMode.FixedTime:
                        return stunTimer.ElapsedSeconds / stunTime;
                    case StunMode.StunUntilFull:
                        return Current / max;
                    default:
                        throw new System.IndexOutOfRangeException();
                }
            }
        }

        event Action<bool> IResource.ReloadChanged {
            add => StunChanged+=value;
            remove => StunChanged-=value;
        }
        event Action<IResource> IResource.MaxChanged {
            add => _maxChangedResource += value;
            remove => _maxChangedResource -= value;
        }
        event Action<IResource> IResource.CurrentChanged {
            add =>  _currentChangedResource+= value;
            remove => _currentChangedResource -= value;
        }
        public float Max { get => max; }
        bool IResource.IsReloading => isReloading;

        public bool IsOnInfiniteMode => _infinityCounter > 0;


        private Timer stunTimer = Timer.CreateWithInfiniteElapsed();
        private Timer lastSpend = Timer.CreateWithInfiniteElapsed();
        private int _infinityCounter;
        private bool isReloading;
        private float reloadAlpha;

        public void RecoverToMax()
        {
            if(IsStunned)
                Unstun();
            Recover(max);
        }
        public void Recover(float amount)
        {
            _current += amount;
            _current = Mathf.Clamp(_current, 0, max);

            if(IsStunned)
            {
                switch (stunMode)
                {
                    case StunMode.FixedTime:
                        Unstun();
                        break;
                    case StunMode.StunUntilFull:
                        if(Current >= max)
                            Unstun();
                        break;
                    default:
                        break;
                }
            }
            
            FireCurrentChanged();
        }

        private void FireCurrentChanged()
        {
            CurrentChanged?.Invoke(this);
            _currentChangedResource?.Invoke(this);
        }


        public void ResetTo(float special)
        {

            _current = Mathf.Clamp(special, 0, max);

            if (IsStunned)
            {
                switch (stunMode)
                {
                    case StunMode.FixedTime:
                        Unstun();
                        break;
                    case StunMode.StunUntilFull:
                        if (Current >= max)
                            Unstun();
                        break;
                    default:
                        break;
                }
            }
        }

        public void SetMax(float value)
        {
            this.max = value;
            MaxChanged?.Invoke(this);
            _maxChangedResource?.Invoke(this);
        }

        public bool CanSpend(float cost)
        {
            switch (state)
            {
                case State.Regular:
                    return Current >= cost || canOverSpend;
                case State.Stunned:
                    return false;
                case State.Infinite:
                    return true;
                default:
                    throw new IndexOutOfRangeException();
            }
        }
        public bool TrySpend(float cost)
        {
            if (!CanSpend(cost))
                return false;
            Deplete(cost);
            OnSpendEvent.Invoke();
            return true;
        }
        public void Deplete(float amount)
        {
            if (IsOnInfiniteMode)
                return;

            _current = Mathf.Clamp(Current - amount, 0, max);

            if(Current == 0 && stunWhenEmpty)
                Stun();
            lastSpend = Timer.CreateAndStart();
            FireCurrentChanged();
        }

        private void Awake () {
            _current = startFull ? max : 0;
        }
        private void Update()
        {
            switch (state)
            {
                case State.Regular:
                    if (UpdateRegular()) {
                        _current = Mathf.Clamp(Current, 0, max);
                        FireCurrentChanged();
                    }
                    break;
                case State.Stunned:
                    UpdateStunned();
                    _current = Mathf.Clamp(Current, 0, max);
                    FireCurrentChanged();
                    break;
                case State.Infinite:
                    UpdateInfinte();
                    break;
                default:
                    throw new IndexOutOfRangeException();
            } 
        }

        #region States
        private void UpdateInfinte()
        {
        }
        private void UpdateStunned()
        {
            switch (stunMode)
            {
                case StunMode.FixedTime:
                    if (stunTimer.ElapsedSeconds > stunTime)
                    {
                        Unstun();
                        if (fillOnUnstun)
                            _current = max;
                        else
                            _current += (stunTimer.ElapsedSeconds - stunTime) * fillPerSecond;
                    }
                    break;
                case StunMode.StunUntilFull:
                    _current += stunnedFillPerSecond * Time.deltaTime;
                    if (_current >= max)
                    {
                        Unstun();
                    }
                    break;
                default:
                    break;
            }
        }

        private bool UpdateRegular()
        {
            if (lastSpend.ElapsedSeconds > fillCooldownAfterSpend && fillPerSecond > 0)
            {
                _current += Time.deltaTime * fillPerSecond;
                return true;
            } else {
                return false;
            }
        }
        #endregion

        private void Stun()
        {
            if (state != State.Stunned)
            {
                state = State.Stunned;
                StunChanged?.Invoke(true);
                OnStunnedEvent?.Invoke();
            }
            stunTimer = Timer.CreateAndStart();
        }
        private void Unstun()
        {
            Debug.Assert(state == State.Stunned);
            state = State.Regular;
            StunChanged?.Invoke(false);
            OnUnstunnedEvent?.Invoke();
        }
        public void InfinityConditionUp()
        {
            _infinityCounter++;
            _current = max;
            FireCurrentChanged();
            if(_infinityCounter == 1)
            {
                state = State.Infinite;
            }
        }
        public void InfinityConditionDown()
        {
            _infinityCounter--;
            Debug.Assert(_infinityCounter >= 0);
            if (_infinityCounter == 0)
                state = State.Regular;
        }
        

        [Serializable]
        public class ResourceRef : IResourceRef {
            public Stamina stamina;
            public IResource GetResource() {
                return stamina;
            }
        }
    }
}
