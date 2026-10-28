using System;
using PointNSheep.BakuEngine.BakuVars;
using PointNSheep.BakuEngine.IdTriggers;
using PointNSheep.BakuEngine.Utils;
using TriInspector;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;

namespace PointNSheep.BakuEngine.Combat.CombatStats
{
    public delegate void HealthChangeHandler(Health health, int delta);
    public delegate void HealthMessageHandler(Health health);
    [DeclareFoldoutGroup("events", Title = "Events")]
    public class Health : MonoBehaviour, IResource
    {
        public enum CriticalMode { Percent, FlatValue }
        public event HealthMessageHandler Died;
        public event HealthChangeHandler Changed;
        public event Action<Health> MaxChanged;

        [Group("events")] public UnityEvent OnDead;
        [Group("events")] public UnityEvent OnCriticalHealth;
        [Group("events")] public UnityEvent OnTookDamage;
        [Group("events")] public UnityEvent OnTookDamageNonlethal;
        [Group("events")] public UnityEvent OnHealed;
        [Group("events")] public BoolEvent InvulnerableChanged;
        [Group("events")] public BoolEvent TimedInvulnerableChanged;


        public bool startInvulnerable;
        [FormerlySerializedAs("Max")]
        [SerializeField]
        private float max = 3;

        public CriticalMode criticalMode;
        [ShowIf(nameof(criticalMode), CriticalMode.FlatValue)]
        public float criticalValue = 1;
        [Range(0, 1)]
        [ShowIf(nameof(criticalMode), CriticalMode.Percent)]
        public float criticalPortionThreshold = .3f;
        private Timer _invulnerableTimer = null;
        private int _invulnerableFlags;
        private IdTriggerContext _idTriggerContext;
        //current internal state
        private Observable<bool> _isInvulnerable;
        private Observable<bool> _isHealthCritical;
        private Observable<bool> _isTimedInvulnerable;
        public IntegerVariable currentHealthVariable;
        public FlagVariable isCriticalVariable;
        
        
        [SerializeReference]
        public IBehaviour<Health>[] healthBehaviours;
        [SerializeReference]
        public IToggle[] criticalHealthToggles;


        public bool IsFull => Current == max;
        [ShowInInspector]
        [ReadOnly]
        public float Current { get; private set; }

        public float CurrentAlpha => Current / (float)Max;
        public bool IsAlive { get; private set; }
        public bool IsInvulnerable 
        {
            get
            {
                return _isInvulnerable.Value;
            }
        }

        public bool IsCritical => criticalMode switch
        {
            CriticalMode.Percent => CurrentAlpha <= criticalPortionThreshold,
            CriticalMode.FlatValue => Current <= criticalValue,
            _ => throw new ArgumentOutOfRangeException()
        };
        public float Max
        {
            get
            {
                return max;
            }
            set
            {
                max = value;
                MaxChanged?.Invoke(this);
            }
        }

        #region IResource Implementation

        public event Action<bool> ReloadChanged;

        float IResource.Max => Max;
        bool IResource.IsReloading => false;
        bool IResource.IsOnInfiniteMode => IsInvulnerable;
        float IResource.Fill => CurrentAlpha;
        float IResource.ReloadAlpha => 1;

        event Action<IResource> IResource.MaxChanged
        {
            add => MaxChanged += value;
            remove => MaxChanged -= value;
        }
        
        event Action<IResource> IResource.CurrentChanged
        {
            add => Changed += (r, _)=> value(r);
            remove => Changed -= (r, _)=> value(r);
        }

        [Serializable]
        public class ResourceRef : IResourceRef {
            public Health health;
            public IResource GetResource() {
                return health;
            }
        }

        #endregion

        private void Awake()
        {
            this.IsAlive = true;
            this.Current = max;
            _idTriggerContext = GetComponent<IdTriggerContext>();
            if (currentHealthVariable != null)
                currentHealthVariable.Value = Mathf.FloorToInt(Current);

            _isInvulnerable = new Observable<bool>(false, FireInvulnerableChangedEvent);
            _isTimedInvulnerable = new Observable<bool>(false, FireTimedInvulnerableChangedEvent);
            healthBehaviours.InitBehaviours(this);
            if (startInvulnerable)
            {
                AddInvulnerable();
            }
        }


        private void Update()
        {
            if(_invulnerableTimer != null && _invulnerableTimer.CountdownOver)
            {
                _invulnerableTimer = null;
                OnInvulnerableConditionsUpdated();
            }
        }
        
        public void TakeLethalDamage()
        {
            //+1 for avoiding rounding errors
            TakeDamage(Current + 1);
        }

        public bool TakeDamage(float hitDamage)
        {
            if (!IsAlive)
                return false;

            if (_isInvulnerable.Value)
                return false;

            Debug.AssertFormat(hitDamage > 0, "Invalid Damage amount of {0}", hitDamage);

            float prev = Current;

            Current = Mathf.Clamp(Current - hitDamage, 0, max);
            OnChange(Current - prev);
            OnTookDamage?.Invoke();

            if (Current == 0)
            {
                Die();
                return true;
            }
            else
            {
                OnTookDamageNonlethal?.Invoke();
                if (IsCritical) OnCriticalHealth?.Invoke();
                return false;
            }

        }

        private void OnChange(float delta)
        {
            if (currentHealthVariable != null)
                currentHealthVariable.Value = Mathf.FloorToInt(Current);

            Changed?.Invoke(this, Mathf.FloorToInt(Current - delta));

            bool isCritical = IsCritical;
            if (_isHealthCritical.SetValue(isCritical))
            {
                criticalHealthToggles.SetAllTo(isCritical);
                
                if (isCriticalVariable != null)
                {
                    if (isCritical)
                        isCriticalVariable.Raise();
                    else
                        isCriticalVariable.Reset();
                }
            }
            
        }

        public void ResetTo(int value)
        {
            Debug.Assert(value >= 0 , "Can't reset to 0");
            var prev = Current;
            Current = Mathf.Clamp(value, 0, max);
            OnChange(Current - prev);
        }


        private void Die()
        {
            IsAlive = false;
            Died?.Invoke(this);
            OnDead?.Invoke();
            if(_idTriggerContext != null)
                _idTriggerContext.FireTrigger("health-dead");
        }

        public void SetToMax()
        {
            var prev = Current;
            Current = max;
            OnChange(Current - prev);
        }

        public void Heal(float healAmount)
        {
            if (!IsAlive)
                return;

            Debug.AssertFormat(healAmount > 0, "Invalid Heal amount of {0}", healAmount);

            float prev = Current;

            Current = Mathf.Clamp(Current + healAmount, 0, max);
            OnChange(Current - prev);
            OnHealed?.Invoke();
        }
        
        public void AddInvulnerable()
        {
            _invulnerableFlags++;
            OnInvulnerableConditionsUpdated();
        }
        public void RemoveInvulnerable()
        {
            _invulnerableFlags--;
            OnInvulnerableConditionsUpdated();
        }
        public void ResetInvulnerable()
        {
            _invulnerableFlags = 0;
            _invulnerableTimer = null;
            OnInvulnerableConditionsUpdated();
        }
        
        public void SetInvulnerableTimer(float hitInvulnerableTime)
        {
            if(_invulnerableTimer == null || _invulnerableTimer.CountdownRemaining < hitInvulnerableTime)
            {
                _invulnerableTimer = Timer.CreateWithCountdown(hitInvulnerableTime);
                OnInvulnerableConditionsUpdated();
            }
        }

        public void OnInvulnerableConditionsUpdated()
        {
            _isInvulnerable.Value = _invulnerableFlags > 0 || _invulnerableTimer != null;
            
            _isTimedInvulnerable.Value = _invulnerableTimer != null;
        }

        private void FireInvulnerableChangedEvent(bool previousValue, bool newValue)
        {
            InvulnerableChanged.Invoke(newValue);
        }
        
        private void FireTimedInvulnerableChangedEvent(bool previousValue, bool newValue)
        {
            TimedInvulnerableChanged.Invoke(newValue);
        }

    }
}